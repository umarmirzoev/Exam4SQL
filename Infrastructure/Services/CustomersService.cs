using Domain;
using Npgsql;
namespace Infrastructure;
public class CustomerService : AplicationDB,ICustomersService
{
    public void AddCustomers(Customers customers)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string query = $"insert into customers(fullname, phone) values('{customers.Fullname}', '{customers.Phone}')";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.ExecuteNonQuery();
    }
    public string? DeleteCustomers(int Customerid)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string query = $"delete from customers where id={Customerid}";
        using var cmd = new NpgsqlCommand(query,conn);
        var res = cmd.ExecuteNonQuery();
        return res==0? "Can not delete customers" : "Deleted successfully!";
    }

  
    public void GetCustomers()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = "select * from customers";
        using var cmd = new NpgsqlCommand(query, conn);
        var result = cmd.ExecuteReader();
        while (result.Read())
        {
            System.Console.WriteLine($"{result["id"]}--{result["Fullname"]}--{result["Phone"]}");
        }
    }



    public string UptadeCustomers(int Customer_id, string Fullname, string Phone)
    {
           using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"update customers set fullname ={Fullname}, phone ={Phone}";
        var cmd = new NpgsqlCommand(query, conn);
        var res = cmd.ExecuteNonQuery();
        return res==0 ? "can not update customers": "customers updated successfully";
    
    }
}
