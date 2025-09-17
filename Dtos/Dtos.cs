using System.ComponentModel.DataAnnotations;

namespace CarInsurance.Api.Dtos;

public record CarDto(long Id, string Vin, string? Make, string? Model, int Year, long OwnerId, string OwnerName, string? OwnerEmail);
public record InsuranceValidityResponse(long CarId, string Date, bool Valid);
public class CreateClaimDto
{
    [Required]
    public DateOnly ClaimDate { get; set; }

    [Required, StringLength(200)]
    public string Description { get; set; } = default!;

    [Range(1, double.MaxValue)]
    public decimal Amount { get; set; }
}
public record ClaimDto(long Id, DateOnly ClaimDate, string Description, decimal Amount);
public record HistoryEventDto(string Type, DateOnly Date, string Description);
public record CarHistoryDto(long CarId, List<HistoryEventDto> Events);