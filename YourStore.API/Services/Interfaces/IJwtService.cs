using YourStore.API.DTOs;

namespace YourStore.API.Services.Interfaces;

public interface IJwtService
{
    string GenerateToken(UserDto user);
}

