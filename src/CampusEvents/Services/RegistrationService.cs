using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Services;

public enum RegistrationAttemptStatus
{
	Success,
	Duplicate,
	Full,
	Unavailable,
	EventNotFound
}

public class RegistrationService
{
	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;

	public RegistrationService(
			ApplicationDbContext context,
			TimeProvider timeProvider)
	{
		_context = context;
		_timeProvider = timeProvider;
	}

	public async Task<RegistrationAttemptStatus> TryRegisterAsync(
			string userId,
			int eventId)
	{
		var eventItem = await _context.Events
				.Include(eventItem => eventItem.Registrations)
				.FirstOrDefaultAsync(eventItem =>
						eventItem.Id == eventId);

		if (eventItem is null)
		{
			return RegistrationAttemptStatus.EventNotFound;
		}

		if (eventItem.Status != EventStatus.Published)
		{
			return RegistrationAttemptStatus.Unavailable;
		}

		var alreadyRegistered =
				eventItem.Registrations.Any(registration =>
						registration.UserId == userId);

		if (alreadyRegistered)
		{
			return RegistrationAttemptStatus.Duplicate;
		}

		if (eventItem.Registrations.Count >= eventItem.Capacity)
		{
			return RegistrationAttemptStatus.Full;
		}

		var registration = new Registration
		{
			UserId = userId,
			EventId = eventId,
			CreatedAt = _timeProvider
						.GetLocalNow()
						.DateTime
		};

		_context.Registrations.Add(registration);

		await _context.SaveChangesAsync();

		return RegistrationAttemptStatus.Success;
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