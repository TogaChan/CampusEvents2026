using System.Net;
using System.Text.RegularExpressions;
using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CampusEvents.Tests;

public sealed class CampusEventsIntegrationTests
{
	[Fact]
	public async Task PublicCatalog_SupportsTenTwentyFiveAndFiftyEventsPerPage()
	{
		using var factory = new CampusEventsApplicationFactory();
		using var client = factory.CreateAppClient(allowAutoRedirect: false);
		var organizerId = await factory.CreateUserAsync("organizer-paging@test.invalid", "Organizer");
		var categoryId = await factory.CreateEventsAsync(organizerId, 51, "Library");

		foreach (var (pageSize, expectedCount) in new[] { (10, 10), (25, 25), (50, 50), (500, 10) })
		{
			using var response = await client.GetAsync(
				$"/Events?search=library&categoryId={categoryId}&pageSize={pageSize}");
			response.EnsureSuccessStatusCode();

			var html = await response.Content.ReadAsStringAsync();
			Assert.Equal(expectedCount, Regex.Matches(html, "class=\"event-card\"").Count);
			if (expectedCount != 10 || pageSize == 10)
			{
				Assert.Contains($"value=\"{(pageSize == 500 ? 10 : pageSize)}\" selected", html);
			}
		}

		using var secondPage = await client.GetAsync(
			$"/Events?search=library&categoryId={categoryId}&pageSize=25&page=2");
		secondPage.EnsureSuccessStatusCode();
		var secondPageHtml = await secondPage.Content.ReadAsStringAsync();
		Assert.Equal(25, Regex.Matches(secondPageHtml, "class=\"event-card\"").Count);
		Assert.Contains("pageSize=25", secondPageHtml);
		Assert.Contains($"categoryId={categoryId}", secondPageHtml);
		using var lastPage = await client.GetAsync(
			$"/Events?search=library&categoryId={categoryId}&pageSize=25&page=3");
		lastPage.EnsureSuccessStatusCode();
		var lastPageHtml = await lastPage.Content.ReadAsStringAsync();
		Assert.Single(Regex.Matches(lastPageHtml, "class=\"event-card\"").Cast<Match>());
	}

	[Fact]
	public async Task EventManagement_RequiresOrganizerOrAdministratorRole()
	{
		using var factory = new CampusEventsApplicationFactory();
		await factory.CreateUserAsync("participant-role@test.invalid", "Participant");
		var organizerId = await factory.CreateUserAsync("organizer-role@test.invalid", "Organizer");
		using var participantClient = factory.CreateAppClient(allowAutoRedirect: false);
		using var organizerClient = factory.CreateAppClient(allowAutoRedirect: false);
		await CampusEventsApplicationFactory.LoginAsync(participantClient, "participant-role@test.invalid");
		await CampusEventsApplicationFactory.LoginAsync(organizerClient, "organizer-role@test.invalid");

		using var denied = await participantClient.GetAsync("/Events/Create");
		Assert.Equal(HttpStatusCode.Redirect, denied.StatusCode);
		Assert.Contains("AccessDenied", denied.Headers.Location?.ToString());

		using var allowed = await organizerClient.GetAsync("/Events/Create");
		Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
	}

	[Fact]
	public async Task Organizer_CannotViewAnotherOrganizersRoster()
	{
		using var factory = new CampusEventsApplicationFactory();
		var ownerId = await factory.CreateUserAsync("roster-owner@test.invalid", "Organizer");
		await factory.CreateUserAsync("roster-other@test.invalid", "Organizer");
		var eventId = await factory.CreateEventAsync(ownerId, "Owned Event", EventStatus.Published);
		using var ownerClient = factory.CreateAppClient(allowAutoRedirect: false);
		using var otherClient = factory.CreateAppClient(allowAutoRedirect: false);
		await CampusEventsApplicationFactory.LoginAsync(ownerClient, "roster-owner@test.invalid");
		await CampusEventsApplicationFactory.LoginAsync(otherClient, "roster-other@test.invalid");

		using var ownerResponse = await ownerClient.GetAsync($"/Events/Registrations/{eventId}");
		using var otherResponse = await otherClient.GetAsync($"/Events/Registrations/{eventId}");
		Assert.Equal(HttpStatusCode.OK, ownerResponse.StatusCode);
		Assert.Equal(HttpStatusCode.NotFound, otherResponse.StatusCode);
	}

	[Fact]
	public async Task ParticipantRegistration_EnforcesCapacityAndPersistsToRelationalDatabase()
	{
		using var factory = new CampusEventsApplicationFactory();
		var ownerId = await factory.CreateUserAsync("capacity-owner@test.invalid", "Organizer");
		await factory.CreateUserAsync("first-participant@test.invalid", "Participant");
		await factory.CreateUserAsync("second-participant@test.invalid", "Participant");
		var eventId = await factory.CreateEventAsync(ownerId, "One Seat Event", EventStatus.Published, capacity: 1);
		using var firstClient = factory.CreateAppClient(allowAutoRedirect: false);
		using var secondClient = factory.CreateAppClient(allowAutoRedirect: false);
		await CampusEventsApplicationFactory.LoginAsync(firstClient, "first-participant@test.invalid");
		await CampusEventsApplicationFactory.LoginAsync(secondClient, "second-participant@test.invalid");

		using var firstDetails = await firstClient.GetAsync($"/Events/Details/{eventId}");
		var firstToken = await CampusEventsApplicationFactory.GetAntiForgeryTokenAsync(firstDetails);
		using var firstRegistration = await firstClient.PostAsync(
			$"/Events/Register/{eventId}",
			CampusEventsApplicationFactory.FormWithToken(firstToken));
		Assert.Equal(HttpStatusCode.Redirect, firstRegistration.StatusCode);

		using var secondDetails = await secondClient.GetAsync($"/Events/Details/{eventId}");
		var secondToken = await CampusEventsApplicationFactory.GetAntiForgeryTokenAsync(secondDetails);
		using var refusedRegistration = await secondClient.PostAsync(
			$"/Events/Register/{eventId}",
			CampusEventsApplicationFactory.FormWithToken(secondToken));
		Assert.Equal(HttpStatusCode.Redirect, refusedRegistration.StatusCode);

		using var detailsAfterRefusal = await secondClient.GetAsync($"/Events/Details/{eventId}");
		var html = await detailsAfterRefusal.Content.ReadAsStringAsync();
		Assert.Contains("already full", html, StringComparison.OrdinalIgnoreCase);
		Assert.Equal(1, await factory.GetRegistrationCountAsync(eventId));
	}

	[Fact]
	public async Task AccountRegistration_AssignsParticipantRoleAtomically()
	{
		using var factory = new CampusEventsApplicationFactory();
		using var client = factory.CreateAppClient(allowAutoRedirect: false);
		using var page = await client.GetAsync("/Account/Register");
		var token = await CampusEventsApplicationFactory.GetAntiForgeryTokenAsync(page);
		using var response = await client.PostAsync("/Account/Register", CampusEventsApplicationFactory.FormWithToken(
			token,
			("DisplayName", "Sample Participant"),
			("Email", "new-participant@test.invalid"),
			("Password", "Test123!Abc"),
			("ConfirmPassword", "Test123!Abc")));

		Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
		Assert.True(await factory.UserHasRoleAsync("new-participant@test.invalid", "Participant"));

		using var loginClient = factory.CreateAppClient(allowAutoRedirect: false);
		await CampusEventsApplicationFactory.LoginAsync(loginClient, "new-participant@test.invalid");
		using var registrations = await loginClient.GetAsync("/Registrations/Mine");
		Assert.Equal(HttpStatusCode.OK, registrations.StatusCode);
	}

	[Fact]
	public async Task AdminEventList_OffersValidatedPageSizesAndRoleProtection()
	{
		using var factory = new CampusEventsApplicationFactory();
		var ownerId = await factory.CreateUserAsync("admin-page-owner@test.invalid", "Organizer");
		await factory.CreateEventsAsync(ownerId, 51, "Admin Paging");
		await factory.CreateUserAsync("admin-page-user@test.invalid", "Administrator");
		await factory.CreateUserAsync("admin-page-participant@test.invalid", "Participant");
		using var adminClient = factory.CreateAppClient(allowAutoRedirect: false);
		using var participantClient = factory.CreateAppClient(allowAutoRedirect: false);
		await CampusEventsApplicationFactory.LoginAsync(adminClient, "admin-page-user@test.invalid");
		await CampusEventsApplicationFactory.LoginAsync(participantClient, "admin-page-participant@test.invalid");

		using var page = await adminClient.GetAsync("/Admin/Events?pageSize=25");
		var html = await page.Content.ReadAsStringAsync();
		Assert.Equal(HttpStatusCode.OK, page.StatusCode);
		Assert.Equal(25, Regex.Matches(html, "<tr>").Count - 1);
		Assert.Contains("pageSize=25", html);

		using var refused = await participantClient.GetAsync("/Admin/Events");
		Assert.Equal(HttpStatusCode.Redirect, refused.StatusCode);
		Assert.Contains("AccessDenied", refused.Headers.Location?.ToString());
	}

	[Fact]
	public async Task PublicStaticStylesheet_IsServedByTheApplication()
	{
		using var factory = new CampusEventsApplicationFactory();
		using var client = factory.CreateAppClient(allowAutoRedirect: false);
		using var response = await client.GetAsync("/css/site.css");
		var css = await response.Content.ReadAsStringAsync();

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Contains("@media (max-width: 48rem)", css);
	}
	[Fact]
	public void IntentionalCiFailure_RehearsalOnly()
	{
		Assert.True(false, "Deliberate CI failure rehearsal; remove immediately after confirming the gate.");
	}

}

internal sealed class CampusEventsApplicationFactory : WebApplicationFactory<Program>
{
	private const string TestPassword = "Test123!Abc";
	private readonly string _databasePath = Path.Combine(
		Path.GetTempPath(),
		$"campus-events-tests-{Guid.NewGuid():N}.db");

	public CampusEventsApplicationFactory()
	{
		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseSqlite($"Data Source={_databasePath};Pooling=False")
			.Options;
		using var context = new ApplicationDbContext(options);
		context.Database.EnsureCreated();
	}

	public HttpClient CreateAppClient(bool allowAutoRedirect = false) =>
		CreateClient(new WebApplicationFactoryClientOptions
		{
			BaseAddress = new Uri("https://localhost"),
			AllowAutoRedirect = allowAutoRedirect
		});

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder.UseEnvironment("Development");
		builder.UseSetting("DATABASE_URL", "postgresql://test:test@localhost/testdb");
		builder.ConfigureAppConfiguration((_, configuration) =>
			configuration.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["DATABASE_URL"] = "postgresql://test:test@localhost/testdb",
				["ADMIN_EMAIL"] = string.Empty
			}));

		builder.ConfigureTestServices(services =>
		{
			services.AddDataProtection().UseEphemeralDataProtectionProvider();
			services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
			services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
			services.RemoveAll<ApplicationDbContext>();
			services.AddDbContext<ApplicationDbContext>(options =>
				options.UseSqlite($"Data Source={_databasePath};Pooling=False"));
		});
	}

	public async Task<string> CreateUserAsync(string email, string role)
	{
		using var scope = Services.CreateScope();
		var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
		var user = new ApplicationUser { UserName = email, Email = email, DisplayName = email };
		var created = await userManager.CreateAsync(user, TestPassword);
		if (!created.Succeeded)
		{
			throw new InvalidOperationException(string.Join("; ", created.Errors.Select(error => error.Description)));
		}

		var roleResult = await userManager.AddToRoleAsync(user, role);
		if (!roleResult.Succeeded)
		{
			throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(error => error.Description)));
		}

		return user.Id;
	}

	public async Task<int> CreateEventsAsync(string organizerId, int count, string titlePrefix)
	{
		using var scope = Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		var category = new Category { Name = $"{titlePrefix} Category" };
		context.Categories.Add(category);
		await context.SaveChangesAsync();

		for (var index = 0; index < count; index++)
		{
			context.Events.Add(CreateEvent(category.Id, organizerId, $"{titlePrefix} Event {index:D2}", EventStatus.Published));
		}

		await context.SaveChangesAsync();
		return category.Id;
	}

	public async Task<int> CreateEventAsync(
		string organizerId,
		string title,
		EventStatus status,
		int capacity = 10)
	{
		using var scope = Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		var category = new Category { Name = $"Category for {title}" };
		context.Categories.Add(category);
		await context.SaveChangesAsync();

		var eventItem = CreateEvent(category.Id, organizerId, title, status, capacity);
		context.Events.Add(eventItem);
		await context.SaveChangesAsync();
		return eventItem.Id;
	}

	public async Task<int> GetRegistrationCountAsync(int eventId)
	{
		using var scope = Services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		return await context.Registrations.CountAsync(registration => registration.EventId == eventId);
	}

	public async Task<bool> UserHasRoleAsync(string email, string role)
	{
		using var scope = Services.CreateScope();
		var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
		var user = await userManager.FindByEmailAsync(email);
		return user is not null && await userManager.IsInRoleAsync(user, role);
	}

	public static async Task LoginAsync(HttpClient client, string email)
	{
		using var loginPage = await client.GetAsync("/Account/Login");
		var token = await GetAntiForgeryTokenAsync(loginPage);
		using var response = await client.PostAsync(
			"/Account/Login",
			FormWithToken(token, ("Email", email), ("Password", TestPassword)));
		if (response.StatusCode != HttpStatusCode.Redirect)
		{
			throw new InvalidOperationException($"Test login failed with HTTP {(int)response.StatusCode}.");
		}
	}

	public static async Task<string> GetAntiForgeryTokenAsync(HttpResponseMessage response)
	{
		var html = await response.Content.ReadAsStringAsync();
		var input = Regex.Match(html, "<input[^>]*name=\"__RequestVerificationToken\"[^>]*>", RegexOptions.IgnoreCase);
		if (!input.Success)
		{
			throw new InvalidOperationException($"The form did not contain an antiforgery token. HTTP {(int)response.StatusCode}: {html[..Math.Min(html.Length, 500)]}");
		}

		var value = Regex.Match(input.Value, "value=\"([^\"]+)\"", RegexOptions.IgnoreCase);
		return value.Success
			? WebUtility.HtmlDecode(value.Groups[1].Value)
			: throw new InvalidOperationException("The antiforgery token input had no value.");
	}

	public static FormUrlEncodedContent FormWithToken(string token, params (string Key, string Value)[] values)
	{
		var form = values.Select(value => new KeyValuePair<string, string>(value.Key, value.Value)).ToList();
		form.Add(new KeyValuePair<string, string>("__RequestVerificationToken", token));
		return new FormUrlEncodedContent(form);
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing && File.Exists(_databasePath))
		{
			File.Delete(_databasePath);
		}
	}

	private static Event CreateEvent(int categoryId, string organizerId, string title, EventStatus status, int capacity = 10)
	{
		var start = DateTime.Now.AddDays(30);
		return new Event
		{
			Title = title,
			Description = $"Description for {title}",
			Location = "Test Library",
			StartDateTime = start,
			EndDateTime = start.AddHours(1),
			Capacity = capacity,
			Status = status,
			CreatedAt = DateTime.Now,
			CategoryId = categoryId,
			OrganizerId = organizerId
		};
	}
}

