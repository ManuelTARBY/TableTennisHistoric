using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using TableTennisHistoric.Models;
using TableTennisHistoric.Services.Interfaces;

namespace TableTennisHistoric.Pages.Championship
{
    public class CreateModel : PageModel
    {
        private readonly IChampionshipService _championshipService;

        public CreateModel(IChampionshipService championshipService)
        {
            _championshipService = championshipService;
        }

        [BindProperty] public int SelectedChampionshipId { get; set; }
        [BindProperty] public int TeamCount { get; set; }
        [BindProperty] public List<TeamLineModel> TeamLines { get; set; } = new();
        [BindProperty] public int NbOfTeam { get; set; }
        [BindProperty] public int CSSeasonId { get; set; }
        [BindProperty] public int CSPhase { get; set; }
        [BindProperty] public int CSRank { get; set; }
        [BindProperty] public int CSLevel { get; set; }
        [BindProperty] public int CSGroup { get; set; }
        [BindProperty] public DateOnly? CSBeginning { get; set; }
        [BindProperty] public DateOnly? CSEnding { get; set; }

        public List<Models.Championship> Championships { get; set; } = new();
        public List<Club> Clubs { get; set; } = new();
        public SelectList SeasonSelectList { get; set; }
        public Dictionary<int, string> RankLabels => Models.Championship.RankLabels;

        // Messages persistants après un RedirectToPage()
        [TempData] public string? ChampionshipSuccessMessage { get; set; }
        [TempData] public string? ChampionshipErrorMessage { get; set; }

        [TempData] public string? TeamsSuccessMessage { get; set; }
        [TempData] public string? TeamsErrorMessage { get; set; }

        public class TeamLineModel
        {
            public int Number { get; set; }
            public int TeamId { get; set; }
            public int ClubId { get; set; }
            public int ChampionshipId { get; set; }
        }

        public async Task OnGetAsync()
        {
            await LoadBaseDataAsync();
        }

        public async Task<IActionResult> OnPostSelectTeamCountAsync()
        {
            await LoadBaseDataAsync();

            if (SelectedChampionshipId <= 0)
            {
                TeamsErrorMessage = "Veuillez sélectionner un championnat.";
                return Page();
            }

            if (TeamCount <= 0)
            {
                TeamsErrorMessage = "Veuillez saisir un nombre d'équipes valide.";
                return Page();
            }

            TeamLines = Enumerable.Range(1, TeamCount)
                .Select(i => new TeamLineModel { Number = i })
                .ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostSaveTeams()
        {
            if (!ModelState.IsValid)
            {
                TeamsErrorMessage = "Les données envoyées pour les équipes sont invalides.";
                TeamsSuccessMessage = null;
                await LoadBaseDataAsync();
                return Page();
            }

            var teamLines = TeamLines.Select(tlm => new ChampionshipTeam
            {
                ChampionshipId = SelectedChampionshipId,
                TeamId = tlm.TeamId,
                Number = tlm.Number
            }).ToList();

            var (success, error) = await _championshipService.SaveTeamsAndGenerateMatchesAsync(SelectedChampionshipId, teamLines);

            if (!success)
            {
                TeamsErrorMessage = string.IsNullOrWhiteSpace(error)
                    ? "Une erreur est survenue lors de l'enregistrement des équipes."
                    : error;
                TeamsSuccessMessage = null;

                await LoadBaseDataAsync();
                return Page();
            }

            TeamsSuccessMessage = "Les équipes ont été enregistrées et les matchs générés avec succès.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCreateChampionship()
        {
            if (CSSeasonId <= 0 || CSPhase <= 0 || CSRank <= 0 || CSLevel <= 0 || CSGroup <= 0)
            {
                ChampionshipErrorMessage = "Veuillez renseigner la saison, la phase, le rang, le niveau et la poule pour pouvoir créer un championnat.";
                await LoadBaseDataAsync();
                return Page();
            }

            if (!ModelState.IsValid)
            {
                ChampionshipErrorMessage = "Veuillez vérifier les champs du formulaire de création.";
                await LoadBaseDataAsync();
                return Page();
            }

            try
            {
                await _championshipService.CreateChampionshipAsync(new Models.Championship
                {
                    SeasonId = CSSeasonId,
                    Phase = CSPhase,
                    Rank = CSRank,
                    Level = CSLevel,
                    ChampionshipGroup = CSGroup,
                    Beginning = CSBeginning,
                    Ending = CSEnding
                });

                ChampionshipSuccessMessage = "Le championnat a été créé avec succès.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                ChampionshipErrorMessage = $"Erreur lors de la création du championnat : {ex.Message}";
                await LoadBaseDataAsync();
                return Page();
            }
        }

        public async Task<JsonResult> OnGetTeamsByClubAsync(int clubId)
        {
            var teams = await _championshipService.GetTeamsByClubAsync(clubId);
            return new JsonResult(teams);
        }

        private async Task LoadBaseDataAsync()
        {
            var data = await _championshipService.GetCreatePageDataAsync();
            SeasonSelectList = data.SeasonSelectList;
            Championships = data.Championships;
            Clubs = data.Clubs;
        }
    }
}