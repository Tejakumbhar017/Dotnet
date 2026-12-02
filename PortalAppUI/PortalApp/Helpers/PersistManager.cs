using PortalApp.Models;

using System.Text.Json;
using System.Threading.Tasks;

namespace PortalApp.Helpers;

public class PersistManager
{
    public static async Task<List<Register>> LoadAsync(string filePath,CancellationToken cancellationToken)
    {
        List<Register> register = new List<Register>();
        if (File.Exists(filePath))
        {
            string json = await File.ReadAllTextAsync(filePath,cancellationToken);
            register = JsonSerializer.Deserialize<List<Register>>(json) ?? new List<Register>();
        }
        return register;
    }

    public static async Task <bool> DumpAsync(string filePath , List<Register> register,CancellationToken cancellationToken)
    {
        string directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(register, JsonSerializerOptions.Default);
        await File.WriteAllTextAsync(filePath, json,cancellationToken);
        return true;
    }

}