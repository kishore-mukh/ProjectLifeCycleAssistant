using ProjectLifeCycleAssistant.Domain.Entities;

namespace ProjectLifeCycleAssistant.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
