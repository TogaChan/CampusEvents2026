using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

[Authorize]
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

		await _userManager.AddToRoleAsync(
				user,
				"Organizer");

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

		await _userManager.RemoveFromRoleAsync(
				user,
				"Organizer");

		return RedirectToAction(nameof(Index));
	}
}