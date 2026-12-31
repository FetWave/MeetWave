using MeetWave.Pages.Admin;
using MeetWave.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Radzen;
using Radzen.Blazor;

namespace MeetWave.Pages.Groups
{
    public partial class List : ComponentBase
    {
#nullable disable
        [Inject]
        public MessagesService MessagesService { get; set; }
        [Inject]
        public IConfiguration Configuration { get; set; }
        [Inject]
        public AuthHelperService Auth { get; set; }
        [Inject]
        private NavigationManager Navigation { get; set; }
        [Inject]
        private GroupsService Groups { get; set; }
        [Inject]
        private DialogService Dialog { get; set; }
#nullable enable

        protected override async Task OnInitializedAsync()
        {
            if (Guid.TryParse(await Auth.GetUserId(), out var userId))
            {
                UserId = userId;
            }
            else
            {
                Navigation.NavigateTo("/");
            }
            GroupNames = (await Groups.GetTop10Groups()).Select(g => g.Name);
        }

        private Guid? UserId { get; set; }

        public string groupName { get; set; }

        public async Task MakeGroup()
            => await Groups.CreateGroup(UserId.Value, groupName);

        private IEnumerable<string> GroupNames { get; set; }
    }
}
