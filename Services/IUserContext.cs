namespace SurgeonQualityDashboard.Services
{
    
    public interface IUserContext
    {
        bool IsAuthenticated();
        string GetNetworkDomainUsername();
        string GetUsernameWithoutDomain();
    }

}
