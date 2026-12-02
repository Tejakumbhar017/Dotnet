namespace PortalApp.Services;

using System.Formats.Asn1;
using System .Threading .Tasks;
using PortalApp.Models;
using PortalApp.Repositories;

public class RegisterServices : IRegisterServices
{
    private IRegisterRepository _repository;
    
    public RegisterServices(IRegisterRepository repo)
    {
        this._repository = repo;
    }
    
    public async Task<List<Register>> GetAllAsync(CancellationToken cancellationToken)
    {
        List<Register> register = new List<Register>();
        register=await  _repository.GetAllAsync(cancellationToken);
        return register;
        
    }

    public async Task<Register> GetByUserNameAsync(Register model,CancellationToken cancellationToken)
    {
    Register register = new Register();
    register= await _repository.GetByUserNameAsync(model.Username,cancellationToken);
    return register;
    }

   public async Task<bool> CreateAsync( Register model,CancellationToken cancellationToken)
   {
    return await _repository.CreateAsync(model, cancellationToken);
    }

}
