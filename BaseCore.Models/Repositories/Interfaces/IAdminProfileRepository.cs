using BaseCore.Models.Models;
using BaseCore.Models.Repositories;

namespace BaseCore.Models.Interface.Repositories
{
    public interface IAdminProfileRepository : IRepository<AdminProfile>
    {
        Task<AdminProfile> GetByUserName(string userName);
    }
}
