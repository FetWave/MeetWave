using Microsoft.Azure.Functions.Worker;
using MeetWave.Data;
using MeetWave.Data.DTOs.Email;
using MeetWave.Services;

namespace MeetWave.Functions
{
    public class ScheduledEventProcessor(ILoggerFactory loggerFactory, SMTPEmailSender email, MeetWaveContext context)
    {
        private readonly ILogger _logger = loggerFactory.CreateLogger<ScheduledEventProcessor>();

        [Function(nameof(ScheduledEventProcessor))]
        public async Task Run([TimerTrigger("*/5 * * * *")] TimerInfo myTimer)
        {
            await SendEmails();
        }

        private async Task SendEmails()
        {
            var now = DateTime.UtcNow;
            var emailsToSend = context.EmailQueue
                .Where(e => e.SendAtDateTime <= now
                    && !(e.Success ?? false)
                    && e.AttemptCount <= 5);

            foreach (var e in emailsToSend)
            {
                try
                {
                    var recipients = new HashSet<string>();
                    if (!string.IsNullOrEmpty(e.RecipientsCSV))
                        recipients.UnionWith(e.RecipientsCSV.Split(','));
                    if (e.EmailDomain == EmailDomain.Event)
                    {
                        if (e.Event?.RSVPs?.Count > 0 && e.EventRecipientFilter != null)
                        {
                            recipients.UnionWith((e.EventRecipientFilter!.Value switch
                            {
                                EventEmailRecipientFilter.All => e.Event
                                    .RSVPs?
                                    .Select(r => r.User.Email)
                                    .Where(e => e is not null)
                                    .Select(e => e!),
                                EventEmailRecipientFilter.Attended => e.Event
                                    .RSVPs?
                                    .Where(r => r.CheckInTS is not null)
                                    .Select(r => r.User.Email)
                                    .Where(e => e is not null)
                                    .Select(e => e!),
                                EventEmailRecipientFilter.Paid => e.Event
                                    .RSVPs?
                                    .RightJoin(context.Orders, r => r.UserId, o => o.UserId, (r, o) => o.User.Email)
                                    .Where(e => e is not null)
                                    .Select(e => e!),
                                _ => throw new NotImplementedException($"Not implemented for filter type {e.EventRecipientFilter}")
                            }) ?? []);
                        }
                    }
                    if (recipients.Count != 0 && !string.IsNullOrWhiteSpace(e.Body) && !string.IsNullOrWhiteSpace(e.Subject))
                    {
                        await email.EmailListAsync(recipients, e.Subject, e.Body);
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
    }
}
