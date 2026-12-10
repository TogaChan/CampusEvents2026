using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

[Authorize(Roles = "Administrator")]
public class AdminController : Controller
{
	private const int DefaultPageSize = 10;

	private static readonly int[] AllowedPageSizes =
			{ 10, 25, 50 };

	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;

	public AdminController(
			ApplicationDbContext context,
			TimeProvider timeProvider)
	{
		_context = context;
		_timeProvider = timeProvider;
	}

	[HttpGet]
	public IActionResult Index()
	{
		return View();
	}

	[HttpGet]
	public async Task<IActionResult> Events(
			int? page,
			int? pageSize)
	{
		var selectedPageSize =
				pageSize.GetValueOrDefault(DefaultPageSize);
		if (!AllowedPageSizes.Contains(selectedPageSize))
		{
			selectedPageSize = DefaultPageSize;
		}

		var query = _context.Events
				.AsNoTracking();

		var totalCount =
				await query.CountAsync();

		var totalPages = (int)Math.Ceiling(
				totalCount /
				(double)selectedPageSize);

		var currentPage = Math.Clamp(
				page.GetValueOrDefault(1),
				1,
				Math.Max(totalPages, 1));

		var events = await query
				.Include(eventItem => eventItem.Category)
				.Include(eventItem => eventItem.Organizer)
				.OrderBy(eventItem =>
						eventItem.StartDateTime)
				.ThenBy(eventItem =>
						eventItem.Id)
				.Skip(
						(currentPage - 1) *
						selectedPageSize)
				.Take(selectedPageSize)
				.ToListAsync();

		return View(
				new AdminEventsViewModel
				{
					Events = events,
					TotalCount = totalCount,
					CurrentPage = currentPage,
					PageSize = selectedPageSize,
					TotalPages = totalPages,
					PageSizeOptions =
								AllowedPageSizes
				});
	}



	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CancelEvent(
			int id)
	{
		var eventItem = await _context.Events
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id);

		if (eventItem is null)
		{
			return NotFound();
		}

		if (eventItem.Status != EventStatus.Published)
		{
			TempData["ErrorMessage"] =
					"Only Published Events can be cancelled by an Administrator.";

			return RedirectToAction(nameof(Events));
		}

		eventItem.Status = EventStatus.Cancelled;

		await _context.SaveChangesAsync();

		TempData["StatusMessage"] =
				"Event cancelled by Administrator.";

		return RedirectToAction(nameof(Events));
	}





}

