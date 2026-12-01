using CustomerAPI.Entities;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace CustomerAPI.Helpers;

public class PersistManager
{
    public static async Task<List<Customer>> LoadAsync(string filePath,CancellationToken cancellationToken)
    {
        List<Customer> customer = new List<Customer>();
        if (File.Exists(filePath))
        {
            string json = await File.ReadAllTextAsync(filePath,cancellationToken);
            customer = JsonSerializer.Deserialize<List<Customer>>(json) ?? new List<Customer>();
        }
        return customer;
    }

    public static async Task <bool> DumpAsync(string filePath , List<Customer> customer,CancellationToken cancellationToken)
    {
        string directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(customer, JsonSerializerOptions.Default);
        await File.WriteAllTextAsync(filePath, json,cancellationToken);
        return true;
    }

}