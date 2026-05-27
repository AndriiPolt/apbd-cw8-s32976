using dbfirst.Data;
using dbfirst.DTOs;
using dbfirst.Exceptions;
using dbfirst.Models;
using Microsoft.EntityFrameworkCore;

namespace dbfirst.Services;

public class DbService : IDbService
{
    private readonly ClinicContext _context;

    public DbService(ClinicContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetPatientDto>> GetPatientsAsync(string? search)
    {
        var query = _context.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(e =>
                EF.Functions.Like(e.FirstName, $"%{search}%") ||
                EF.Functions.Like(e.LastName, $"%{search}%"));
        }

        return await query.Select(e => new GetPatientDto()
        {
            Pesel = e.Pesel,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Age = e.Age,
            Sex = e.Sex ? "Male" : "Female",
            Admissions = e.Admissions.Select(a => new GetAdmissionDto()
            {
                Id = a.Id,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                Ward = new GetWardDto()
                {
                    Id = a.Ward.Id,
                    Name = a.Ward.Name,
                    Description = a.Ward.Description
                }
            }),
            BedAssignments = e.BedAssignments.Select(b => new GetBedAssignmentDto()
            {
                Id = b.Id,
                From = b.From,
                To = b.To,
                Bed = new GetBedDto()
                {
                    Id = b.Bed.Id,
                    BedType = new GetBedTypeDto()
                    {
                        Id = b.Bed.BedType.Id,
                        Name = b.Bed.BedType.Name,
                        Description = b.Bed.BedType.Description
                    },
                    Room = new GetRoomDto()
                    {
                        Id = b.Bed.Room.Id,
                        HasTv = b.Bed.Room.HasTv,
                        Ward = new GetWardDto()
                        {
                            Id = b.Bed.Room.Ward.Id,
                            Name = b.Bed.Room.Ward.Name,
                            Description = b.Bed.Room.Ward.Description
                        }
                    }
                }
            })
        }).ToListAsync();
    }

    public async Task AssignBedAsync(string pesel, AssignBedDto assignBedDto)
    {
        var patientExists = await _context.Patients.AnyAsync(e => e.Pesel == pesel);

        if (!patientExists)
        {
            throw new NotFoundException("Patient with given PESEL does not exist");
        }

        if (assignBedDto.To != null && assignBedDto.From >= assignBedDto.To)
        {
            throw new BadRequestException("From date must be earlier than To date");
        }

        var bedTypeExists = await _context.BedTypes.AnyAsync(e => e.Name == assignBedDto.BedType);

        if (!bedTypeExists)
        {
            throw new NotFoundException("Bed type with given name does not exist");
        }

        var wardExists = await _context.Wards.AnyAsync(e => e.Name == assignBedDto.Ward);

        if (!wardExists)
        {
            throw new NotFoundException("Ward with given name does not exist");
        }

        var availableBed = await _context.Beds
            .Where(e =>
                e.BedType.Name == assignBedDto.BedType &&
                e.Room.Ward.Name == assignBedDto.Ward)
            .Where(e => !e.BedAssignments.Any(a =>
                a.From < (assignBedDto.To ?? new DateTime(2079, 6, 6)) &&
                (a.To == null || a.To > assignBedDto.From)))
            .FirstOrDefaultAsync();

        if (availableBed == null)
        {
            throw new NotFoundException("No available bed found for given ward, bed type and time range");
        }

        var bedAssignment = new BedAssignment()
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = assignBedDto.From,
            To = assignBedDto.To
        };

        await _context.BedAssignments.AddAsync(bedAssignment);
        await _context.SaveChangesAsync();
    }
}