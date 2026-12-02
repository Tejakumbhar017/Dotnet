namespace PortalApp.Repositories;
using System.Threading.Tasks;
using PortalApp.Models;


public interface IRegisterRepository
{
    Task <List<Register>> GetAllAsync (CancellationToken cancellationToken);
    Task<Register> GetByUserNameAsync(string username,CancellationToken cancellationToken);
    Task<bool> CreateAsync(Register theRegister,CancellationToken cancellationToken);
}