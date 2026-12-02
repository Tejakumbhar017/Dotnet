namespace PortalApp.Repositories;
using System .Threading .Tasks;
using PortalApp.Repositories;
using PortalApp.Models;
using PortalApp.Helpers;


public class RegisterRepository :IRegisterRepository
{
    private readonly string filePath = @"E:\TAP\dotnet\MVCDemo\PortalApp\Data\Register.json";

    public async Task<List<Register>> GetAllAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("get all method invoked");
        return await PersistManager.LoadAsync(filePath,cancellationToken);
    }
    
    public async Task<Register> GetByUserNameAsync(string username,CancellationToken cancellationToken)
    {
        List<Register> allRegister = await GetAllAsync (cancellationToken);
        Register theRegister = null;

        for (int i = 0; i < allRegister.Count; i++)
        {
            if (allRegister[i].Username == username)
            {
                theRegister = allRegister[i];
                return theRegister;
            }
        }
        return theRegister;
    }

    public async Task<bool> CreateAsync(Register theRegister,CancellationToken cancellationToken)
    {
        bool status = false;
        List<Register> allRegister =await GetAllAsync(cancellationToken);
        allRegister.Add(theRegister);
        return await PersistManager.DumpAsync(filePath, allRegister,cancellationToken);
       
    }

    
}
