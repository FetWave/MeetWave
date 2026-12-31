using Microsoft.Azure.Functions.Worker;
using MeetWave.Data;
using MeetWave.Data.DTOs.Email;
using MeetWave.Services;
using MeetWave.Data.DTOs;
using Radzen.Documents.Spreadsheet;
using System.CodeDom;
using MeetWave.Data.DTOs.Messages;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace MeetWave.Functions
{
    public class ScheduledEventProcessor(ILoggerFactory loggerFactory, SMTPEmailSender emailService, MessagesService messageService, MeetWaveContext context)
    {
        private readonly ILogger _logger = loggerFactory.CreateLogger<ScheduledEventProcessor>();

        [Function(nameof(ScheduledEventProcessor))]
        public async Task Run([TimerTrigger("*/5 * * * *")] TimerInfo myTimer)
        {
            try
            {
                var now = DateTime.UtcNow;
                var emailsToSend = context.EmailQueue
                    .Where(e => e.SendAtDateTime <= now
                        && !(e.Success ?? false)
                        && e.AttemptCount <= 5);
                await SendEmails(emailsToSend);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "failed to send emails");
            }
            try
            {
                var now = DateTime.UtcNow;
                var messagesToSend = context.MessageQueue
                    .Where(e => e.SendAtDateTime <= now
                        && !(e.Success ?? false)
                        && e.AttemptCount <= 5);
                await SendEmails(messagesToSend);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "failed to send messages");
            }
        }

        private async Task SendEmails(IQueryable<BaseMessage> messages)
        {
            foreach (var e in messages)
            {
                try
                {
                    var recipients = new HashSet<string>();
                    var csvText = e switch
                    {
                        ScheduledEmail => ((ScheduledEmail)e).RecipientsCSV,
                        ScheduledMessage => ((ScheduledMessage)e).RecipientsGuidCSV,
                        _ => throw new NotImplementedException("Invalid message type")
                    };

                    if (!string.IsNullOrEmpty(csvText))
                        recipients.UnionWith(csvText.Split(','));
                    if (e.Domain == Domain.Event)
                    {
                        if (e.Event?.RSVPs?.Count > 0 && e.EventRecipientFilter != null)
                        {
                            recipients.UnionWith((e.EventRecipientFilter!.Value switch
                            {
                                EventRecipientFilter.All => e.Event
                                    .RSVPs?
                                    .Select(r => r.User.Email)
                                    .Where(e => e is not null)
                                    .Select(e => e!),
                                EventRecipientFilter.Attended => e.Event
                                    .RSVPs?
                                    .Where(r => r.CheckInTS is not null)
                                    .Select(r => r.User.Email)
                                    .Where(e => e is not null)
                                    .Select(e => e!),
                                EventRecipientFilter.Paid => e.Event
                                    .RSVPs?
                                    .RightJoin(context.Orders.Where(o => o.Event == e.Event && o.Receipt != null), r => r.UserId, o => o.UserId, (r, o) => o.User.Email)
                                    .Select(e => e!),
                                _ => throw new NotImplementedException($"Not implemented for filter type {e.EventRecipientFilter}")
                            }) ?? []);
                        }
                    }
                    if (recipients.Count != 0 && !string.IsNullOrWhiteSpace(e.Body) && !string.IsNullOrWhiteSpace(e.Subject))
                    {
                        if (e is ScheduledEmail)
                        {
                            await emailService.EmailListAsync(recipients, e.Subject, e.Body);
                        }
                        else if (e is ScheduledMessage m)
                        {
                            var guids = recipients
                                .Select(r => Guid.TryParse(r, out var g) ? g : (Guid?)null)
                                .Where(g => g.HasValue)
                                .Select(g => g!.Value);
                            await SendMessages(m, guids);
                        }
                        else
                            throw new NotImplementedException("Invalid message type");
                    }
                    e.Success = true;
                }
                catch(Exception ex)
                {
                    _logger.LogError(ex, "failed to send email {EmailId}", e.Id);
                    e.Success = false;
                }
                finally
                {
                    e.AttemptCount++;
                    await context.SaveChangesAsync();
                }
            }
        }
        private async Task SendMessages(ScheduledMessage m, IEnumerable<Guid> r)
        {
            foreach (var g in r)
            {
                try
                {
                    await messageService.SendMessage(m.SenderId, m.Body, recipientId: g.ToString(), subject: m.Subject);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Could not send message");
                }
            }
        }
    }
}
