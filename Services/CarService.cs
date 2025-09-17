using CarInsurance.Api.Data;
using CarInsurance.Api.Dtos;
using CarInsurance.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarInsurance.Api.Services;

public class CarService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    public async Task<List<CarDto>> ListCarsAsync()
    {
        return await _db.Cars.Include(c => c.Owner)
            .Select(c => new CarDto(c.Id, c.Vin, c.Make, c.Model, c.YearOfManufacture,
                                    c.OwnerId, c.Owner.Name, c.Owner.Email))
            .ToListAsync();
    }

    public async Task<bool> IsInsuranceValidAsync(long carId, DateOnly date)
    {
        var carExists = await _db.Cars.AnyAsync(c => c.Id == carId);
        if (!carExists) throw new KeyNotFoundException($"Car {carId} not found");

        return await _db.Policies.AnyAsync(p =>
            p.CarId == carId &&
            p.StartDate <= date &&
            p.EndDate >= date
        );
    }

    public async Task<ClaimDto> AddClaimAsync(long carId, CreateClaimDto dto)
    {
        var car = await _db.Cars.FindAsync(carId);
        if (car == null) throw new KeyNotFoundException($"Car {carId} not found");
        var claim = new Models.Claim
        {
            CarId = carId,
            ClaimDate = dto.ClaimDate,
            Description = dto.Description,
            Amount = dto.Amount
        };
        _db.Claims.Add(claim);
        await _db.SaveChangesAsync();
        return new ClaimDto(claim.Id, claim.ClaimDate, claim.Description, claim.Amount);
    }

    public async Task<CarHistoryDto> GetCarHistoryAsync(long carId)
    { 
        var car = await _db.Cars
            .Include(c=>c.Policies)
            .Include(c=>c.Claims)
            .FirstOrDefaultAsync(c => c.Id == carId);

        if (car == null) throw new KeyNotFoundException($"Car {carId} not found");

        var events = new List<HistoryEventDto>();
        events.AddRange(car.Policies.Select(p =>
            new HistoryEventDto("Policy",p.StartDate,$"Policy from {p.StartDate} to {p.EndDate}")));
        events.AddRange(car.Claims.Select(c =>
            new HistoryEventDto("Claim",c.ClaimDate,$"Claim on {c.ClaimDate}: {c.Description} Amount: {c.Amount}")));

        events = events.OrderBy(e => e.Date).ToList();
        return new CarHistoryDto(carId, events);
    }

    public async Task<InsurancePolicy?> UpdatePolicyStatusAsync(long policyId, string status)
    {
        var policy = await _db.Policies.FindAsync(policyId);
        if (policy == null) return null;

        policy.Status = status;
        await _db.SaveChangesAsync();
        return policy;
    }

}
