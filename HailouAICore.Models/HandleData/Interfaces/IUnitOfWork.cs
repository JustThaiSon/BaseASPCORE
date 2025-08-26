using Microsoft.Data.SqlClient;
using HailouAICore.Models.Interface.Repositories;

namespace HailouAICore.Models.HandleData.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IAdminProfileRepository AdminProfileRepository { get; }

        Task<int> CommitAsync();
    }
}
