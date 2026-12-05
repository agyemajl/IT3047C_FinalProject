using IT3047C_FinalProject.Migrations;
using IT3047C_FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT3047C_FinalProject.Controllers
{
    [Route("/team-members")]
    public class TeamMemberController : Controller
    {
        private readonly Team10Context _context;

        public TeamMemberController(Team10Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTeamMembers()
        {
            var model = await _context.TeamMembers.ToListAsync();
            return View("TeamMemberViewModel", model);
        }

        [HttpGet("{id:int}/profile")]
        public async Task<IActionResult> Profile(int id)
        {
            var teamMember = await GetTeamMemberWithProfile(id);
            if (teamMember is null)
            {
                return NotFound();
            }

            var bio = teamMember.Bio ?? new TeamMemberBio
            {
                TeamMemberId = teamMember.Id,
                TeamMember = teamMember
            };
            return View(bio);
        }

        [HttpGet("{id:int}/profile/edit")]
        public async Task<IActionResult> EditProfile(int id)
        {
            var teamMember = await GetTeamMemberWithProfile(id);
            if (teamMember is null)
            {
                return NotFound();
            }

            return View(await BuildBioEditModel(teamMember));
        }

        [HttpPost("{id:int}/profile/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveProfile(int id, TeamMemberBio profile)
        {
            var teamMember = await GetTeamMemberWithProfile(id);
            if (teamMember is null)
            {
                return NotFound();
            }

            profile.Id = teamMember.Bio?.Id ?? 0;
            profile.TeamMemberId = teamMember.Id;
            profile.TeamMember = teamMember;

            var favoriteGameIds = profile.SelectedFavoriteGameIds.Distinct().ToList();
            var favoriteGames = await _context.VideoGames
                .Where(game => favoriteGameIds.Contains(game.Id))
                .ToListAsync();

            if (favoriteGames.Count != favoriteGameIds.Count)
            {
                ModelState.AddModelError(
                    nameof(profile.SelectedFavoriteGameIds),
                    "One or more selected games are no longer available.");
            }

            if (!ModelState.IsValid)
            {
                return View("EditProfile", await BuildBioEditModel(teamMember, profile, favoriteGameIds));
            }

            var bio = teamMember.Bio;
            if (bio is null)
            {
                bio = new TeamMemberBio
                {
                    TeamMemberId = teamMember.Id,
                    TeamMember = teamMember
                };
                teamMember.Bio = bio;
                _context.TeamMemberBios.Add(bio);
            }

            bio.CollegeMajor = profile.CollegeMajor;
            bio.Year = profile.Year;
            bio.Age = profile.Age;
            bio.FavoriteGames = favoriteGames;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profile saved successfully.";
            return RedirectToAction(nameof(Profile), new { id = teamMember.Id });
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View(new TeamMember());
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(TeamMember teamMember)
        {
            if (!ModelState.IsValid)
            {
                return View(teamMember);
            }

            _context.TeamMembers.Add(teamMember);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(GetTeamMembers));
        }

        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var teamMember = await _context.TeamMembers.FindAsync(id);
            if (teamMember is null)
            {
                return NotFound();
            }

            return View(teamMember);
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, TeamMember teamMember)
        {
            if (!ModelState.IsValid)
            {
                return View(teamMember);
            }

            var existingMember = await _context.TeamMembers.FindAsync(id);
            if (existingMember is null)
            {
                return NotFound();
            }

            existingMember.Name = teamMember.Name;
            existingMember.MNumber = teamMember.MNumber;
            existingMember.Email = teamMember.Email;
            existingMember.GitHubUsername = teamMember.GitHubUsername;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(GetTeamMembers));
        }

        [HttpPost("delete/{id}")]
        public async Task<IActionResult> DeleteFromList(int id)
        {
            var teamMember = await _context.TeamMembers.FindAsync(id);
            if (teamMember is null)
            {
                return NotFound();
            }

            _context.TeamMembers.Remove(teamMember);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Team member deleted successfully.";
            return RedirectToAction(nameof(GetTeamMembers));
        }

        private Task<TeamMember?> GetTeamMemberWithProfile(int id)
        {
            return _context.TeamMembers
                .Include(member => member.Bio)
                .ThenInclude(bio => bio!.FavoriteGames)
                .FirstOrDefaultAsync(member => member.Id == id);
        }

        private async Task<TeamMemberBio> BuildBioEditModel(
            TeamMember teamMember,
            TeamMemberBio? submittedBio = null,
            List<int>? selectedGameIds = null)
        {
            var availableGames = await _context.VideoGames
                .AsNoTracking()
                .OrderBy(game => game.Title)
                .ToListAsync();

            var bio = submittedBio ?? teamMember.Bio ?? new TeamMemberBio();
            bio.Id = teamMember.Bio?.Id ?? 0;
            bio.TeamMemberId = teamMember.Id;
            bio.TeamMember = teamMember;
            bio.SelectedFavoriteGameIds = selectedGameIds
                ?? teamMember.Bio?.FavoriteGames.Select(game => game.Id).ToList()
                ?? [];
            bio.AvailableGames = availableGames;
            return bio;
        }
    }
}
