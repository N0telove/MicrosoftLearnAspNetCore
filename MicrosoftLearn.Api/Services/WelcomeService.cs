using MicrosoftLearn.Api.Interfaces;

namespace MicrosoftLearn.Api.Services;

public class WelcomeService : IWelcomeService
{
    DateTime _serviceCreated;
    Guid _serviceId;

    public WelcomeService()
    {
        _serviceCreated = DateTime.UtcNow;
        _serviceId = Guid.NewGuid();
    }

    public string GetWelcomeMessage() =>
        $"Welcome to Contoso! The current time is {_serviceCreated}. " +
        $"This service instance has an ID of {_serviceId}.";

}