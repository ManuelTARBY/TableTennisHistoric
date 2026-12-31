using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using TableTennisHistoric.Models;
using TableTennisHistoric.Services.Interfaces;

namespace TableTennisHistoric.Pages.Players
{
    public class AffiliateModel : PageModel
    {
        private readonly IPlayerService _playerService;

        public AffiliateModel(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        [BindProperty(SupportsGet = true)]
        public int? SelectedPlayerId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SelectedSeasonId { get; set; }

        [BindProperty]
        public int SelectedClubId { get; set; }

        [BindProperty]
        public decimal StartPoints { get; set; } = 500m;

        [BindProperty]
        public decimal MiddlePoints { get; set; } = 500m;

        [BindProperty]
        public PlayerSeason.PlayerCategory? SelectedCategory { get; set; }

        public SelectList Players { get; set; } = null!;
        public SelectList Clubs { get; set; } = null!;
        public SelectList Seasons { get; set; } = null!;

        [TempData]
        public string? SuccessMessage { get; set; }

        public int MissingPlayerSeasonsCount { get; set; }

        public async Task OnGetAsync()
        {
            await LoadSelectListsAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!SelectedPlayerId.HasValue || SelectedPlayerId == 0 ||
                SelectedClubId == 0 || SelectedClubId == 0 ||
                !SelectedSeasonId.HasValue || SelectedSeasonId == 0)
            {
                ModelState.AddModelError(string.Empty, "Tous les champs sont obligatoires.");
                await LoadSelectListsAsync();
                return Page();
            }

            var (success, error) = await _playerService.CreatePlayerSeasonAsync(new PlayerSeason
            {
                PlayerId = SelectedPlayerId.Value,
                SeasonId = SelectedSeasonId.Value,
                ClubId = SelectedClubId,
                Category = SelectedCategory!.Value,
                Points_start = StartPoints,
                Points_middle = MiddlePoints
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await LoadSelectListsAsync();
                return Page();
            }

            SuccessMessage = "L'affiliation a été créée avec succès.";

            var remainingMissing = await _playerService.GetMissingPlayerSeasonsAsync();
            if (remainingMissing.Any())
            {
                return RedirectToPage("/Players/MissingPlayerSeasons");
            }

            return RedirectToPage();
        }

        private async Task LoadSelectListsAsync()
        {
            var lists = await _playerService.GetCreatePlayerSelectListsAsync();
            Players = lists.Players;
            Clubs = lists.Clubs;
            Seasons = lists.Seasons;

            var missing = await _playerService.GetMissingPlayerSeasonsAsync();
            MissingPlayerSeasonsCount = missing.Count;
        }
    }
}