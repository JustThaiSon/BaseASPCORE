using HailouAICore.Models.HandleData.Interfaces;
using HailouAICore.Models.Interface.Repositories;
using HailouAICore.Models.Repositories;

namespace HailouAICore.Models.HandleData
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HailouAICoreContext context;

        private AdminProfileRepository _adminProfileRepository;

        public UnitOfWork(HailouAICoreContext context)
        {
            this.context = context;
        }

        public IAdminProfileRepository AdminProfileRepository => _adminProfileRepository ??= new AdminProfileRepository(context);

        public async Task<int> CommitAsync()
        {
            return await context.SaveChangesAsync();
        }

        public void Dispose()
        {
            context.Dispose();
            GC.SuppressFinalize(true);
        }
    }
}
