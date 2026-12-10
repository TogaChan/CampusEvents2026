using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

[Authorize(Roles = "Administrator")]
public class AdminUsersController : Controller
{
	private readonly UserManager<ApplicationUser> _userManager;

	public AdminUsersController(
			UserManager<ApplicationUser> userManager)
	{
		_userManager = userManager;
	}

	[HttpGet]
	public async Task<IActionResult> Index()
	{
		var users = await _userManager.Users
				.AsNoTracking()
				.OrderBy(user => user.Email)
				.ToListAsync();

		var organizers =
				await _userManager.GetUsersInRoleAsync("Organizer");

		var organizerIds =
				organizers.Select(user => user.Id)
						.ToHashSet();

		var model = users
				.Select(user =>
						new AdminUserViewModel
						{
							Id = user.Id,
							DisplayName = user.DisplayName,
							Email = user.Email ?? string.Empty,
							IsOrganizer =
										organizerIds.Contains(user.Id)
						})
				.ToList();

		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> MakeOrganizer(
			string id)
	{
		var user = await _userManager
				.FindByIdAsync(id);

		if (user is null)
		{
			return NotFound();
		}

		if (await _userManager.IsInRoleAsync(user, "Organizer"))
		{
			TempData["StatusMessage"] =
					"This user already has Organizer access.";

			return RedirectToAction(nameof(Index));
		}

		var result = await _userManager.AddToRoleAsync(
				user,
				"Organizer");

		if (!result.Succeeded)
		{
			TempData["ErrorMessage"] =
					$"Could not grant Organizer access: {string.Join(" ", result.Errors.Select(error => error.Description))}";

			return RedirectToAction(nameof(Index));
		}

		TempData["StatusMessage"] =
				"Organizer access was granted successfully.";

		return RedirectToAction(nameof(Index));
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> RemoveOrganizer(
			string id)
	{
		var user = await _userManager
				.FindByIdAsync(id);

		if (user is null)
		{
			return NotFound();
		}

		var result = await _userManager.RemoveFromRoleAsync(
				user,
				"Organizer");

		if (!result.Succeeded)
		{
			TempData["ErrorMessage"] =
					$"Could not remove Organizer access: {string.Join(" ", result.Errors.Select(error => error.Description))}";

			return RedirectToAction(nameof(Index));
		}

		TempData["StatusMessage"] =
				"Organizer access was removed successfully.";

		return RedirectToAction(nameof(Index));
	}
}
