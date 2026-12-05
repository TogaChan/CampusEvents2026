using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Services;

public class RegistrationService
{
	private readonly ApplicationDbContext _context;

	public RegistrationService(
			ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<bool> IsRegisteredAsync(
			string userId,
			int eventId)
	{
		return await _context.Registrations
				.AnyAsync(registration =>
						registration.UserId == userId &&
						registration.EventId == eventId);
	}

	public async Task<int> GetRegistrationCountAsync(
			int eventId)
	{
		return await _context.Registrations
				.CountAsync(registration =>
						registration.EventId == eventId);
	}
}