
namespace EcobinSellerService.Application.DTOs.Request;

public class RegisterUserResponseDto
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateTime? CreatedAt { get; set; }

    public Guid ChallengeId { get; internal set; }
}
