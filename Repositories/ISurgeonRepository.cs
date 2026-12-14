using SurgeonQualityDashboard.Core.Model;
namespace SurgeonQualityDashboard.Repositories
{
    public interface ISurgeonRepository
    {
        Task<Surgeon?> GetByNetworkIdAsync(string networkId);
    }
}