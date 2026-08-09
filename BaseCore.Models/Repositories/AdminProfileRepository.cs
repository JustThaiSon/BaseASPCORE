using Microsoft.EntityFrameworkCore;
using BaseCore.Models.HandleData;
using BaseCore.Models.Interface.Repositories;
using BaseCore.Models.Models;

namespace BaseCore.Models.Repositories
{
    public class AdminProfileRepository : Repository<AdminProfile>, IAdminProfileRepository
    {
        public AdminProfileRepository(BaseCoreContext context)
            : base(context)
        {
        }

        private BaseCoreContext BaseCoreContext
        {
            get { return Context as BaseCoreContext; }
        }

        public async Task<AdminProfile> GetByUserName(string userName)
        {
            return await BaseCoreContext.AdminProfile.SingleOrDefaultAsync(u => u.UserName == userName);
        }
    }
}
