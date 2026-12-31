using MeetWave.Pages.Admin;
using MeetWave.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Radzen.Blazor;

namespace MeetWave.Pages.Groups
{
    public partial class NewGroup : ComponentBase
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
#nullable enable

        protected override async Task OnInitializedAsync()
        {
        }

        private Guid? UserId { get; set; }
    }
}
