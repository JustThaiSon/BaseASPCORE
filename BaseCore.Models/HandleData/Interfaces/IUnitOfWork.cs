using Microsoft.Data.SqlClient;
using BaseCore.Models.Interface.Repositories;

namespace BaseCore.Models.HandleData.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IAdminProfileRepository AdminProfileRepository { get; }

        Task<int> CommitAsync();
    }
}
