using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

public class EventsController : Controller
{
	private readonly ILogger<EventsController> _logger;
	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;

	private const int PublicPageSize = 10;

	public EventsController(
			ILogger<EventsController> logger,
			ApplicationDbContext context,
			TimeProvider timeProvider)
	{
		_logger = logger;
		_context = context;
		_timeProvider = timeProvider;
	}

	public async Task<IActionResult> Index(
			string? search,
			int? categoryId,
			int? page)
	{
		_logger.LogInformation(
				"Loading Published upcoming CEMS events.");

		var now = _timeProvider
				.GetLocalNow()
				.DateTime;

		var currentPage = page ?? 1;

		var query = _context.Events
				.AsNoTracking()
				.Include(eventItem => eventItem.Category)
				.Where(eventItem =>
						eventItem.Status == EventStatus.Published &&
						eventItem.StartDateTime > now);

		if (!string.IsNullOrWhiteSpace(search))
		{
			query = query.Where(eventItem =>
					eventItem.Title.Contains(search) ||
					eventItem.Location.Contains(search));
		}

		if (categoryId.HasValue)
		{
			query = query.Where(eventItem =>
					eventItem.CategoryId == categoryId.Value);
		}

		var totalCount = await query.CountAsync();

		var events = await query
				.OrderBy(eventItem => eventItem.StartDateTime)
				.ThenBy(eventItem => eventItem.Id)
				.Skip((currentPage - 1) * PublicPageSize)
				.Take(PublicPageSize)
				.ToListAsync();

		var viewModel = new EventSearchViewModel
		{
			Events = events,

			Categories = await _context.Categories
						.AsNoTracking()
						.OrderBy(category => category.Name)
						.ToListAsync(),

			Search = search,
			CategoryId = categoryId,

			CurrentPage = currentPage,
			PageSize = PublicPageSize,
			TotalCount = totalCount,
			TotalPages = (int)Math.Ceiling(
						totalCount / (double)PublicPageSize)
		};

		return View(viewModel);
	}
}