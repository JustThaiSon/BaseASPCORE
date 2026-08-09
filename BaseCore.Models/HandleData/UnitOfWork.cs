using BaseCore.Models.HandleData.Interfaces;
using BaseCore.Models.Interface.Repositories;
using BaseCore.Models.Repositories;

namespace BaseCore.Models.HandleData
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BaseCoreContext context;

        private AdminProfileRepository _adminProfileRepository;

        public UnitOfWork(BaseCoreContext context)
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
