using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

[Authorize(Roles = "Administrator")]
public class AdminCategoriesController : Controller
{
	private readonly ApplicationDbContext _context;

	public AdminCategoriesController(
			ApplicationDbContext context)
	{
		_context = context;
	}

	[HttpGet]
	public async Task<IActionResult> Index()
	{
		var categories = await _context.Categories
				.AsNoTracking()
				.OrderBy(category => category.Name)
				.ToListAsync();

		return View(categories);
	}

	[HttpGet]
	public IActionResult Create()
	{
		return View(
				new CategoryInputModel());
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(
			CategoryInputModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var normalizedName =
				model.Name.Trim();

		var exists = await _context.Categories
				.AnyAsync(category =>
						category.Name == normalizedName);

		if (exists)
		{
			ModelState.AddModelError(
					nameof(model.Name),
					"A Category with this name already exists.");

			return View(model);
		}

		_context.Categories.Add(
				new Category
				{
					Name = normalizedName
				});

		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Index));
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int id)
	{
		var category = await _context.Categories
				.AsNoTracking()
				.FirstOrDefaultAsync(category =>
						category.Id == id);

		if (category is null)
		{
			return NotFound();
		}

		return View(
				new CategoryInputModel
				{
					Name = category.Name
				});
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(
			int id,
			CategoryInputModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var category = await _context.Categories
				.FirstOrDefaultAsync(category =>
						category.Id == id);

		if (category is null)
		{
			return NotFound();
		}

		var normalizedName =
				model.Name.Trim();

		var duplicateExists =
				await _context.Categories
						.AnyAsync(category =>
								category.Id != id &&
								category.Name == normalizedName);

		if (duplicateExists)
		{
			ModelState.AddModelError(
					nameof(model.Name),
					"A Category with this name already exists.");

			return View(model);
		}

		category.Name = normalizedName;

		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Index));
	}

	[HttpGet]
	public async Task<IActionResult> Delete(int id)
	{
		var category = await _context.Categories
				.AsNoTracking()
				.Include(category => category.Events)
				.FirstOrDefaultAsync(category =>
						category.Id == id);

		if (category is null)
		{
			return NotFound();
		}

		return View(
				new CategoryDeleteViewModel
				{
					Id = category.Id,
					Name = category.Name,
					IsInUse = category.Events.Any()
				});
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(
			int id,
			CategoryDeleteViewModel model)
	{
		var category = await _context.Categories
				.Include(category => category.Events)
				.FirstOrDefaultAsync(category =>
						category.Id == id);

		if (category is null)
		{
			return NotFound();
		}

		if (category.Events.Any())
		{
			ModelState.AddModelError(
					string.Empty,
					"Categories used by Events cannot be deleted.");

			return View(
					new CategoryDeleteViewModel
					{
						Id = category.Id,
						Name = category.Name,
						IsInUse = true
					});
		}

		_context.Categories.Remove(category);

		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Index));
	}
}
