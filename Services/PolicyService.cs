using CarInsurance.Api.Data;
using CarInsurance.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarInsurance.Api.Services;

public class PolicyService
{
    private readonly AppDbContext _context;

    public PolicyService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InsurancePolicy> UpdateStatusAsync(long policyId, string status)
    {
        var allowedStatuses = new[] { "Active", "Expired", "Cancelled", "Pending" };

        if (string.IsNullOrWhiteSpace(status))
            throw new ArgumentException("Status cannot be empty.");

        if (!allowedStatuses.Contains(status))
            throw new ArgumentException($"Invalid status '{status}'. Allowed: {string.Join(", ", allowedStatuses)}");

        var policy = await _context.Policies.FirstOrDefaultAsync(p => p.Id == policyId);
        if (policy == null)
            throw new KeyNotFoundException($"Policy {policyId} not found.");

        policy.Status = status;
        await _context.SaveChangesAsync();

        return policy;
    }
}
