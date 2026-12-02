namespace PortalApp.Services;
using System.Threading.Tasks;
using PortalApp.Models;

public interface IRegisterServices
{
    Task <List<Register>> GetAllAsync(CancellationToken cancellationToken);
    Task <Register> GetByUserNameAsync(Register model,CancellationToken cancellationToken);
    Task<bool> CreateAsync(Register model,CancellationToken cancellationToken);

}