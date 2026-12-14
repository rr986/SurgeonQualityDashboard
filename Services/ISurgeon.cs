using SurgeonQualityDashboard.Core.Model;
namespace SurgeonQualityDashboard.Services
{
    public interface ISurgeonService
    {
        Task<Surgeon?> GetSurgeonByNetworkIdAsync(string networkId);
    }
}