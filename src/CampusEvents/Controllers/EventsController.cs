using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

public class EventsController : Controller
{
	private readonly ILogger<EventsController> _logger;
	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;
	private readonly UserManager<ApplicationUser> _userManager;

	private const int DefaultPublicPageSize = 10;
	private static readonly int[] AllowedPublicPageSizes = { 10, 25, 50 };

	public EventsController(
			ILogger<EventsController> logger,
			ApplicationDbContext context,
			TimeProvider timeProvider,
			UserManager<ApplicationUser> userManager)
	{
		_logger = logger;
		_context = context;
		_timeProvider = timeProvider;
		_userManager = userManager;
	}

	public async Task<IActionResult> Index(
			string? search,
			int? categoryId,
			int? page,
			int? pageSize)
	{
		_logger.LogInformation(
				"Loading Published upcoming CEMS events.");

		var now = _timeProvider
				.GetLocalNow()
				.DateTime;

		var requestedPageSize = pageSize.GetValueOrDefault(DefaultPublicPageSize);
		var selectedPageSize = AllowedPublicPageSizes.Contains(requestedPageSize)
				? requestedPageSize
				: DefaultPublicPageSize;

		var query = _context.Events
				.AsNoTracking()
				.Include(eventItem => eventItem.Category)
				.Where(eventItem =>
						eventItem.Status == EventStatus.Published &&
						eventItem.StartDateTime > now);

		if (!string.IsNullOrWhiteSpace(search))
		{
			var searchTerm = search.Trim().ToLowerInvariant();

			query = query.Where(eventItem =>
					eventItem.Title.ToLower().Contains(searchTerm) ||
					eventItem.Location.ToLower().Contains(searchTerm));
		}

		if (categoryId.HasValue)
		{
			query = query.Where(eventItem =>
					eventItem.CategoryId == categoryId.Value);
		}

		var totalCount = await query.CountAsync();
		var totalPages = (int)Math.Ceiling(totalCount / (double)selectedPageSize);
		var currentPage = Math.Clamp(page.GetValueOrDefault(1), 1, Math.Max(totalPages, 1));

		var events = await query
				.OrderBy(eventItem => eventItem.StartDateTime)
				.ThenBy(eventItem => eventItem.Id)
				.Skip((currentPage - 1) * selectedPageSize)
				.Take(selectedPageSize)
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
			PageSizeOptions = AllowedPublicPageSizes,

			CurrentPage = currentPage,
			PageSize = selectedPageSize,
			TotalCount = totalCount,
			TotalPages = totalPages
		};

		return View(viewModel);
	}



	[HttpGet]
	public async Task<IActionResult> Details(int id)
	{
		var eventItem = await _context.Events
				.AsNoTracking()
				.Include(eventItem => eventItem.Category)
				.Include(eventItem => eventItem.Organizer)
				.Include(eventItem => eventItem.Registrations)
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id);

		if (eventItem is null)
		{
			return NotFound();
		}

		var user = await _userManager.GetUserAsync(User);

		// Published events are public. Non-published events are visible only to
		// their Organizer owner or an Administrator. Return 404 otherwise so we
		// do not disclose whether a private event exists.
		if (eventItem.Status != EventStatus.Published)
		{
			var isOrganizerOwner = user is not null &&
					user.Id == eventItem.OrganizerId &&
					await _userManager.IsInRoleAsync(user, "Organizer");
			var isAdministrator = user is not null &&
					await _userManager.IsInRoleAsync(user, "Administrator");

			if (!isOrganizerOwner && !isAdministrator)
			{
				return NotFound();
			}
		}

		var viewModel = new EventDetailsViewModel
		{
			EventItem = eventItem,

			CurrentRegistrationCount =
						eventItem.Registrations.Count,

			RemainingCapacity =
						eventItem.Capacity -
						eventItem.Registrations.Count,

			IsCurrentUserRegistered =
						user is not null &&
						eventItem.Registrations.Any(
								registration =>
										registration.UserId == user.Id)
		};

		return View(viewModel);
	}





	[Authorize(Roles = "Organizer,Administrator")]
	public async Task<IActionResult> Manage()
	{
		var user = await _userManager.GetUserAsync(User);

		if (user is null)
		{
			return Challenge();
		}

		var events = await _context.Events
				.AsNoTracking()
				.Include(eventItem => eventItem.Category)
				.Where(eventItem => eventItem.OrganizerId == user.Id)
				.OrderBy(eventItem => eventItem.StartDateTime)
				.ToListAsync();

		return View(events);
	}

	private async Task PopulateCategoryOptionsAsync(
			EventInputModel model)
	{
		var categories = await _context.Categories
				.AsNoTracking()
				.OrderBy(category => category.Name)
				.ToListAsync();

		model.CategoryOptions = categories
				.Select(category =>
						new SelectListItem(
								category.Name,
								category.Id.ToString()))
				.ToList();
	}

	private async Task ValidateCategoryAsync(
			EventInputModel model)
	{
		if (!model.CategoryId.HasValue ||
				model.CategoryId.Value <= 0)
		{
			return;
		}

		var categoryExists = await _context.Categories
				.AnyAsync(category =>
						category.Id == model.CategoryId.Value);

		if (!categoryExists)
		{
			ModelState.AddModelError(
					nameof(model.CategoryId),
					"Select an existing Category.");
		}
	}

	[HttpGet]
	[Authorize(Roles = "Organizer,Administrator")]
	public async Task<IActionResult> Create()
	{
		var model = new EventInputModel();

		await PopulateCategoryOptionsAsync(model);

		return View(model);
	}

	[HttpPost]
	[Authorize(Roles = "Organizer,Administrator")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(
			EventInputModel model)
	{
		await ValidateCategoryAsync(model);

		if (!ModelState.IsValid)
		{
			await PopulateCategoryOptionsAsync(model);

			return View(model);
		}

		var user = await _userManager.GetUserAsync(User);

		if (user is null)
		{
			return Challenge();
		}

		var eventItem = new Event
		{
			Title = model.Title,
			Description = model.Description,
			CategoryId = model.CategoryId!.Value,
			Location = model.Location,
			StartDateTime = model.StartDateTime!.Value,
			EndDateTime = model.EndDateTime!.Value,
			Capacity = model.Capacity!.Value,
			Status = EventStatus.Draft,
			CreatedAt = _timeProvider
						.GetLocalNow()
						.DateTime,
			OrganizerId = user.Id
		};

		_context.Events.Add(eventItem);

		await _context.SaveChangesAsync();
		TempData["StatusMessage"] = "Event created as a draft. You can publish it from this page.";

		return RedirectToAction(nameof(Manage));
	}

	[HttpGet]
	[Authorize(Roles = "Organizer,Administrator")]
	public async Task<IActionResult> Edit(int id)
	{
		var organizer = await _userManager.GetUserAsync(User);

		if (organizer is null)
		{
			return Challenge();
		}

		var eventItem = await _context.Events
				.AsNoTracking()
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id &&
						eventItem.OrganizerId == organizer.Id &&
						eventItem.Status != EventStatus.Cancelled);

		if (eventItem is null)
		{
			return NotFound();
		}

		var model = new EventInputModel
		{
			Title = eventItem.Title,
			Description = eventItem.Description,
			CategoryId = eventItem.CategoryId,
			Location = eventItem.Location,
			StartDateTime = eventItem.StartDateTime,
			EndDateTime = eventItem.EndDateTime,
			Capacity = eventItem.Capacity
		};

		await PopulateCategoryOptionsAsync(model);

		return View(model);
	}

	[HttpPost]
	[Authorize(Roles = "Organizer,Administrator")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(
			int id,
			EventInputModel model)
	{
		var organizer = await _userManager.GetUserAsync(User);

		if (organizer is null)
		{
			return Challenge();
		}

		var eventItem = await _context.Events
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id &&
						eventItem.OrganizerId == organizer.Id &&
						eventItem.Status != EventStatus.Cancelled);

		if (eventItem is null)
		{
			return NotFound();
		}

		await ValidateCategoryAsync(model);



		var currentRegistrations =
				await _context.Registrations
						.CountAsync(registration =>
								registration.EventId == eventItem.Id);

		if (model.Capacity.HasValue &&
				model.Capacity.Value < currentRegistrations)
		{
			ModelState.AddModelError(
					nameof(model.Capacity),
					$"Capacity cannot be less than the current registration count ({currentRegistrations}).");
		}









		if (!ModelState.IsValid)
		{
			await PopulateCategoryOptionsAsync(model);

			return View(model);
		}

		eventItem.Title = model.Title.Trim();
		eventItem.Description = model.Description.Trim();
		eventItem.CategoryId = model.CategoryId!.Value;
		eventItem.Location = model.Location.Trim();
		eventItem.StartDateTime = model.StartDateTime!.Value;
		eventItem.EndDateTime = model.EndDateTime!.Value;
		eventItem.Capacity = model.Capacity!.Value;

		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Manage));
	}

	[HttpPost]
	[Authorize(Roles = "Organizer,Administrator")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Publish(int id)
	{
		var organizer = await _userManager.GetUserAsync(User);

		if (organizer is null)
		{
			return Challenge();
		}

		var eventItem = await _context.Events
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id &&
						eventItem.OrganizerId == organizer.Id);

		if (eventItem is null)
		{
			TempData["ErrorMessage"] =
					"The requested Event could not be found.";

			return RedirectToAction(nameof(Manage));
		}

		if (eventItem.Status != EventStatus.Draft)
		{
			TempData["ErrorMessage"] =
					"Only Draft Events can be published.";

			return RedirectToAction(nameof(Manage));
		}

		eventItem.Status = EventStatus.Published;

		await _context.SaveChangesAsync();

		TempData["StatusMessage"] =
				"Event published successfully.";

		return RedirectToAction(nameof(Manage));
	}

	[HttpPost]
	[Authorize(Roles = "Organizer,Administrator")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Cancel(int id)
	{
		var organizer = await _userManager.GetUserAsync(User);

		if (organizer is null)
		{
			return Challenge();
		}

		var eventItem = await _context.Events
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id &&
						eventItem.OrganizerId == organizer.Id);

		if (eventItem is null)
		{
			TempData["ErrorMessage"] =
					"The requested Event could not be found.";

			return RedirectToAction(nameof(Manage));
		}

		if (eventItem.Status != EventStatus.Published)
		{
			TempData["ErrorMessage"] =
					"Only Published Events can be cancelled.";

			return RedirectToAction(nameof(Manage));
		}

		eventItem.Status = EventStatus.Cancelled;

		await _context.SaveChangesAsync();

		TempData["StatusMessage"] =
				"Event cancelled successfully.";

		return RedirectToAction(nameof(Manage));
	}

	[HttpGet]
	[Authorize(Roles = "Organizer,Administrator")]
	public async Task<IActionResult> Delete(int id)
	{
		var organizer = await _userManager.GetUserAsync(User);

		if (organizer is null)
		{
			return Challenge();
		}

		var eventItem = await _context.Events
				.AsNoTracking()
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id &&
						eventItem.OrganizerId == organizer.Id);

		if (eventItem is null)
		{
			return NotFound();
		}

		return View(eventItem);
	}

	[HttpPost]
	[Authorize(Roles = "Organizer,Administrator")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		var organizer = await _userManager.GetUserAsync(User);

		if (organizer is null)
		{
			return Challenge();
		}

		var eventItem = await _context.Events
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id &&
						eventItem.OrganizerId == organizer.Id);

		if (eventItem is null)
		{
			TempData["ErrorMessage"] =
					"The requested Event could not be found.";

			return RedirectToAction(nameof(Manage));
		}


		var registrationCount =
				await _context.Registrations
						.CountAsync(registration =>
								registration.EventId == eventItem.Id);

		if (registrationCount > 0)
		{
			TempData["ErrorMessage"] =
					"Events with active Registrations cannot be deleted.";

			return RedirectToAction(nameof(Manage));
		}






		_context.Events.Remove(eventItem);

		await _context.SaveChangesAsync();

		TempData["StatusMessage"] =
				"Event deleted successfully.";

		return RedirectToAction(nameof(Manage));
	}


	[HttpPost]
	[Authorize]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Register(int id)
	{
		var participant = await _userManager.GetUserAsync(User);

		if (participant is null)
		{
			return Challenge();
		}

		var eventItem = await _context.Events
				.Include(eventItem => eventItem.Registrations)
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id);

		if (eventItem is null)
		{
			return NotFound();
		}

		if (eventItem.Status != EventStatus.Published)
		{
			TempData["ErrorMessage"] =
					"Only Published Events accept registrations.";

			return RedirectToAction(
					nameof(Details),
					new { id });
		}

		var alreadyRegistered =
				eventItem.Registrations.Any(registration =>
						registration.UserId == participant.Id);

		if (alreadyRegistered)
		{
			TempData["ErrorMessage"] =
					"You are already registered for this Event.";

			return RedirectToAction(
					nameof(Details),
					new { id });
		}

		if (eventItem.Registrations.Count >= eventItem.Capacity)
		{
			TempData["ErrorMessage"] =
					"This Event is already full.";

			return RedirectToAction(
					nameof(Details),
					new { id });
		}

		var registration = new Registration
		{
			UserId = participant.Id,
			EventId = eventItem.Id,
			CreatedAt = _timeProvider
						.GetLocalNow()
						.DateTime
		};

		_context.Registrations.Add(registration);

		await _context.SaveChangesAsync();

		TempData["StatusMessage"] =
				"Registration completed successfully.";

		return RedirectToAction(
				nameof(Details),
				new { id });
	}




	[HttpGet]
	[Authorize(Roles = "Organizer,Administrator")]
	public async Task<IActionResult> Registrations(int id)
	{
		var organizer = await _userManager.GetUserAsync(User);

		if (organizer is null)
		{
			return Challenge();
		}

		var eventItem = await _context.Events
				.AsNoTracking()
				.Include(eventItem => eventItem.Registrations)
						.ThenInclude(registration => registration.User)
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == id &&
						eventItem.OrganizerId == organizer.Id);

		if (eventItem is null)
		{
			return NotFound();
		}

		var viewModel = new OrganizerRegistrationViewModel
		{
			EventId = eventItem.Id,
			EventTitle = eventItem.Title,
			Capacity = eventItem.Capacity,

			CurrentRegistrationCount =
						eventItem.Registrations.Count,

			RemainingCapacity =
						eventItem.Capacity -
						eventItem.Registrations.Count,

			Participants = eventItem.Registrations
						.OrderBy(registration => registration.CreatedAt)
						.Select(registration =>
								new OrganizerRegistrationParticipantViewModel
								{
									DisplayName =
												registration.User.DisplayName,

									Email =
												registration.User.Email ?? string.Empty,

									RegisteredAt =
												registration.CreatedAt
								})
						.ToList()
		};

		return View(viewModel);
	}








}
