using HailouAICore.Models.Models;
using HailouAICore.Models.Repositories;

namespace HailouAICore.Models.Interface.Repositories
{
    public interface IAdminProfileRepository : IRepository<AdminProfile>
    {
        Task<AdminProfile> GetByUserName(string userName);
    }
}
