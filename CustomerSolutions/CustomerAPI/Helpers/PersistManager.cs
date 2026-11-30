using CustomerAPI.Entities;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace CustomerAPI.Helpers;

public class PersistManager
{
    public static async Task<List<Customer>> LoadAsync(string filePath,CancellationToken cancellationToken)
    {
        List<Customer> customer =new List<Customer>();
        if (File.Exists(filePath))
        {
            string json = await File.ReadAllTextAsync(filePath, cancellationToken);
            customer = JsonSerializer.Deserialize<List<Customer>>(json);
        }
        return customer;
    }

    public static async  Task<bool> DumpAsync(string filePath , List<Customer> customer,CancellationToken cancellationToken)
    {
        bool status = false;
        try
        {
            {
                string json = JsonSerializer.Serialize(customer, JsonSerializerOptions.Default);
                await File.WriteAllTextAsync(filePath, json, cancellationToken);
                status = true;
            }
        }
        catch (Exception ex)
        {
           
        }
        finally
        {

        }
        return status;
    }

}