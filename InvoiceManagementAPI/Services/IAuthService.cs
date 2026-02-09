using InvoiceManagementAPI.DTOs;

namespace InvoiceManagementAPI.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> RegisterAsync(RegisterUserDto registerDto);
        Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
    }
}