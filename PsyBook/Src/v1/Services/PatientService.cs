using PsyBook.Models;
using PsyBook.Src.v1.Dtos;
using PsyBook.Src.v1.Repositories;

namespace PsyBook.Src.v1.Services;

public class PatientService
{
    private readonly PatientRepository _patientsRepo;
    private readonly UserService _userService;

    public PatientService(PatientRepository patients, UserService userService)
    {
        _patientsRepo = patients;
        _userService = userService;
    }

    public async Task<List<PatientDTO>> GetByUserAsync()
    {
        var userId = _userService.GetUserId();
        var list = await _patientsRepo.ListByUserAsync(userId);

        return list.Select(p => new PatientDTO
        {
            Id = p.Id,
            Name = p.Name,
            Email = p.Email,
            Phone = p.Phone,
            Notes = p.Notes,
            CreatedAtUtc = p.CreatedAtUtc
        }).ToList();
    }

    public async Task<PatientDTO?> GetByIdAsync(Guid id)
    {
        var userId = _userService.GetUserId();
        var p = await _patientsRepo.GetByUserNoTrackingAsync(id, userId);
        return p is null ? null : Map(p);
    }

    public async Task<PatientDTO> CreateAsync(CreatePatientRequestDTO req)
    {
        var userId = _userService.GetUserId();

        var name = (req.Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        var patient = new Patient
        {
            UserId = userId,
            Name = name,
            Email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(req.Phone) ? null : req.Phone.Trim(),
            Notes = string.IsNullOrWhiteSpace(req.Notes) ? null : req.Notes.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _patientsRepo.AddAsync(patient);
        await _patientsRepo.SaveChangesAsync();

        return new PatientDTO
        {
            Id = patient.Id,
            Name = patient.Name,
            Email = patient.Email,
            Phone = patient.Phone,
            Notes = patient.Notes,
            CreatedAtUtc = patient.CreatedAtUtc
        };
    }

    public async Task<bool> UpdateAsync(Guid id, UpdatePatientDTO req)
    {
        var userId = _userService.GetUserId();

        if (string.IsNullOrWhiteSpace(req.Name))
            throw new ArgumentException("Name is required");

        var patient = await _patientsRepo.GetByUserAsync(id, userId);
        if (patient is null) return false;

        patient.Name = req.Name.Trim();
        patient.Email = req.Email?.Trim();
        patient.Phone = req.Phone?.Trim();
        patient.Notes = req.Notes;

        await _patientsRepo.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userId = _userService.GetUserId();

        var patient = await _patientsRepo.GetByUserAsync(id, userId);
        if (patient is null) return false;

        _patientsRepo.Remove(patient);
        await _patientsRepo.SaveChangesAsync();
        return true;
    }

    private static PatientDTO Map(Patient p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Email = p.Email,
        Phone = p.Phone,
        Notes = p.Notes,
        CreatedAtUtc = p.CreatedAtUtc
    };
}
