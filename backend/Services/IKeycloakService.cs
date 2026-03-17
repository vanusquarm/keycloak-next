namespace backend.Services;

public interface IKeycloakService
{
    Task<string> GetMachineTokenAsync();
}
