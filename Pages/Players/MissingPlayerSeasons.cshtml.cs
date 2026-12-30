using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTennisHistoric.DTO;
using TableTennisHistoric.Services.Interfaces;

namespace TableTennisHistoric.Pages.Players
{
    public class MissingPlayerSeasonsModel : PageModel
    {
        private readonly IPlayerService _playerService;
        [TempData]
        public string? SuccessMessage { get; set; }

        public MissingPlayerSeasonsModel(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        public List<MissingPlayerSeasonDTO> MissingPlayerSeasons { get; set; } = new();


        public async Task OnGetAsync()
        {
            MissingPlayerSeasons = await _playerService.GetMissingPlayerSeasonsAsync();
        }
    }
}