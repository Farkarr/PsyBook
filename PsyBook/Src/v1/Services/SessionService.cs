using PsyBook.Enums;
using PsyBook.Models;
using PsyBook.Src.v1.Dtos;
using PsyBook.Src.v1.Repositories;

namespace PsyBook.Src.v1.Services;

public class SessionService
{
    private readonly SessionRepository _sessionsService;
    private readonly PatientRepository _patientsService;
    private readonly UserService _userService;

    public SessionService(SessionRepository sessions, PatientRepository patients, UserService current)
    {
        _sessionsService = sessions;
        _patientsService = patients;
        _userService = current;
    }

    public async Task<List<SessionDTO>> ListAsync()
    {
        var userId = _userService.GetUserId();
        var list = await _sessionsService.ListByUserAsync(userId);

        return list.Select(s => new SessionDTO
        {
            Id = s.Id,
            PatientId = s.PatientId,
            PatientName = s.Patient.Name,
            StartTimeUtc = s.StartTimeUtc,
            EndTimeUtc = s.EndTimeUtc,
            Status = s.Status,
            Notes = s.Notes
        }).ToList();
    }

    public async Task<SessionDTO> CreateAsync(CreateSessionDTO dto)
    {
        var userId = _userService.GetUserId();

        if (dto.PatientId == Guid.Empty)
            throw new ArgumentException("PatientId is required.");
        if (dto.EndTimeUtc <= dto.StartTimeUtc)
            throw new ArgumentException("EndTimeUtc must be after StartTimeUtc.");

        // Seguridad: comprobar que el paciente pertenece al usuario autenticado
        var patient = await _patientsService.GetByUserNoTrackingAsync(dto.PatientId, userId);
        if (patient is null)
            throw new KeyNotFoundException("Patient not found.");

        var session = new Session
        {
            UserId = userId,
            PatientId = dto.PatientId,
            StartTimeUtc = dto.StartTimeUtc,
            EndTimeUtc = dto.EndTimeUtc,
            Status = SessionStatus.Scheduled,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _sessionsService.AddAsync(session);
        await _sessionsService.SaveChangesAsync();

        return new SessionDTO
        {
            Id = session.Id,
            PatientId = session.PatientId,
            PatientName = patient.Name,
            StartTimeUtc = session.StartTimeUtc,
            EndTimeUtc = session.EndTimeUtc,
            Status = session.Status,
            Notes = session.Notes
        };
    }

    public async Task<SessionDTO?> GetByIdAsync(Guid id)
    {
        var userId = _userService.GetUserId();
        var s = await _sessionsService.GetByUserNoTrackingAsync(id, userId);
        return s is null ? null : Map(s);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateSessionDTO req)
    {
        var userId = _userService.GetUserId();

        if (req.EndTimeUtc <= req.StartTimeUtc)
            throw new ArgumentException("EndTimeUtc must be after StartTimeUtc");

        // Validar que el paciente pertenece al usuario
        var patient = await _patientsService.GetByUserNoTrackingAsync(req.PatientId, userId);
        if (patient is null)
            throw new InvalidOperationException("Patient does not belong to the current user");

        var s = await _sessionsService.GetByUserAsync(id, userId);
        if (s is null) return false;

        s.PatientId = req.PatientId;
        s.StartTimeUtc = req.StartTimeUtc;
        s.EndTimeUtc = req.EndTimeUtc;

        // Si usas enum SessionStatus, aquí parseas o asignas directamente
        s.Status = Enum.TryParse<SessionStatus>(req.Status, true, out var st)
            ? st
            : throw new ArgumentException("Invalid session status");

        s.Notes = req.Notes;

        await _sessionsService.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userId = _userService.GetUserId();

        var s = await _sessionsService.GetByUserNoTrackingAsync(id, userId);
        if (s is null) return false;

        _sessionsService.Remove(s);
        await _sessionsService.SaveChangesAsync();
        return true;
    }

    private static SessionDTO Map(Session s) => new()
    {
        Id = s.Id,
        PatientId = s.PatientId,
        StartTimeUtc = s.StartTimeUtc,
        EndTimeUtc = s.EndTimeUtc,
        Status = s.Status,
        Notes = s.Notes,
        CreatedAtUtc = s.CreatedAtUtc,
        Patient = new PatientDTO
        {
            Id = s.Patient.Id,
            Name = s.Patient.Name,
            Email = s.Patient.Email,
            Phone = s.Patient.Phone,
            Notes = s.Patient.Notes,
            CreatedAtUtc = s.CreatedAtUtc,
        }
    };
}
