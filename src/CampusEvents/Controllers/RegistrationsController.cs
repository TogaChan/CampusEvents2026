using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

[Authorize]
public class RegistrationsController : Controller
{
	private readonly ApplicationDbContext _context;
	private readonly UserManager<ApplicationUser> _userManager;

	public RegistrationsController(
			ApplicationDbContext context,
			UserManager<ApplicationUser> userManager)
	{
		_context = context;
		_userManager = userManager;
	}

	public async Task<IActionResult> Mine()
	{
		var participant =
				await _userManager.GetUserAsync(User);

		if (participant is null)
		{
			return Challenge();
		}

		var registrations = await _context.Registrations
				.AsNoTracking()
				.Include(registration => registration.Event)
				.ThenInclude(eventItem => eventItem.Category)
				.Where(registration =>
						registration.UserId == participant.Id)
				.OrderByDescending(registration =>
						registration.CreatedAt)
				.ToListAsync();

		return View(registrations);
	}
}