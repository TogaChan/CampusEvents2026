using CampusEvents.Models;
using CampusEvents.ViewModels;
using CampusEvents.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;


namespace CampusEvents.Controllers;

public class AccountController : Controller
{
	private readonly UserManager<ApplicationUser> _userManager;
	private readonly SignInManager<ApplicationUser> _signInManager;
	private readonly ApplicationDbContext _context;

	public AccountController(

		UserManager<ApplicationUser> userManager,
		SignInManager<ApplicationUser> signInManager,
		ApplicationDbContext context)
	{
		_userManager = userManager;
		_signInManager = signInManager;
		_context = context;

	}

	[HttpGet]
	[AllowAnonymous]
	public IActionResult Register()
	{
		return View();
	}




	[HttpPost]
	[AllowAnonymous]
	[EnableRateLimiting("account-post")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Register(RegisterViewModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var user = new ApplicationUser
		{
			UserName = model.Email,
			Email = model.Email,
			DisplayName = model.DisplayName
		};

		await using var transaction =
				await _context.Database.BeginTransactionAsync();

		var result = await _userManager.CreateAsync(user, model.Password);

		if (!result.Succeeded)
		{
			await transaction.RollbackAsync();
			foreach (var error in result.Errors)
			{
				ModelState.AddModelError(string.Empty, error.Description);
			}

			return View(model);
		}

		var roleResult = await _userManager.AddToRoleAsync(user, "Participant");
		if (!roleResult.Succeeded)
		{
			await transaction.RollbackAsync();
			foreach (var error in roleResult.Errors)
			{
				ModelState.AddModelError(string.Empty, error.Description);
			}

			return View(model);
		}

		await transaction.CommitAsync();
		TempData["AccountNotice"] = "Account created. Sign in to continue.";

		return RedirectToAction("Index", "Events");
	}

	[HttpGet]
	[AllowAnonymous]
	public IActionResult Login(string? returnUrl = null)
	{
		return View(
				new LoginViewModel
				{
					ReturnUrl = returnUrl
				});
	}

	[HttpPost]
	[AllowAnonymous]
	[EnableRateLimiting("account-post")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Login(
			LoginViewModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var user = await _userManager.FindByEmailAsync(
		model.Email);

		if (user is null)
		{
			ModelState.AddModelError(
					string.Empty,
					"Invalid login attempt.");

			return View(model);
		}

		var result =
				await _signInManager.PasswordSignInAsync(
						user.UserName!,
						model.Password,
						false,
						false);

		if (result.Succeeded)
		{
			if (Url.IsLocalUrl(model.ReturnUrl))
			{
				return LocalRedirect(model.ReturnUrl);
			}

			return RedirectToAction(
					"Index",
					"Events");
		}

		ModelState.AddModelError(
				string.Empty,
				"Invalid login attempt.");

		return View(model);
	}

	[HttpPost]
	[Authorize]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Logout()
	{
		await _signInManager.SignOutAsync();

		return RedirectToAction(
				"Index",
				"Events");
	}

	[HttpGet]
	[Authorize]
	public IActionResult AccessDenied()
	{
		Response.StatusCode =
				StatusCodes.Status403Forbidden;

		return View();
	}


}


