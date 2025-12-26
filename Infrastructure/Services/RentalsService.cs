using System.Reflection.Metadata;
using Domain;
using Npgsql;
namespace Infrastructure;

public class RentalsService : AplicationDB, IIRentalsService
{
    public void RentCar(int rentId )
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string query = "update Cars  set IsAvailable = false where Id = @Id and IsAvailable = true";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("Id", rentId);
        int affected = cmd.ExecuteNonQuery();
        if (affected == 0)
            Console.WriteLine("Mawina nedostupno ne suwetvuet");
       
    }

    public void ReturnCar(int rentId_)
    {
          using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string query = "update cars set IsAvailable = true where id = @Id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("Id", rentId_);
        cmd.ExecuteNonQuery();
    }
}