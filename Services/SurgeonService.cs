using SurgeonQualityDashboard.Core.Model;
using SurgeonQualityDashboard.Repositories;

namespace SurgeonQualityDashboard.Services
{
    public class SurgeonService : ISurgeonService
    {
        private readonly ISurgeonRepository _surgeonRepository;

        public SurgeonService(ISurgeonRepository surgeonRepository)
        {
            _surgeonRepository = surgeonRepository;
        }

        public async Task<Surgeon?> GetSurgeonByNetworkIdAsync(string networkId)
        {
            return await _surgeonRepository.GetByNetworkIdAsync(networkId);
        }
    }
}