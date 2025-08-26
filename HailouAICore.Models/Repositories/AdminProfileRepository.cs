using Microsoft.EntityFrameworkCore;
using HailouAICore.Models.HandleData;
using HailouAICore.Models.Interface.Repositories;
using HailouAICore.Models.Models;

namespace HailouAICore.Models.Repositories
{
    public class AdminProfileRepository : Repository<AdminProfile>, IAdminProfileRepository
    {
        public AdminProfileRepository(HailouAICoreContext context)
            : base(context)
        {
        }

        private HailouAICoreContext HailouAICoreContext
        {
            get { return Context as HailouAICoreContext; }
        }

        public async Task<AdminProfile> GetByUserName(string userName)
        {
            return await HailouAICoreContext.AdminProfile.SingleOrDefaultAsync(u => u.UserName == userName);
        }
    }
}
