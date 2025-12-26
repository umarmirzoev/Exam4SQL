using Domain;
using Npgsql;
namespace Infrastructure;

public class CarsService : AplicationDB, ICarsService
{
    public void AddCars(Cars cars)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string query = $"insert into Cars(Brand, Model,Year,DailyPrice) values('{cars.Brand}', '{cars.Model}', '{cars.Year}', '{cars.DailyPrice}')";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.ExecuteNonQuery();
    }

    public string? DeleteCars(int Carsid)
    {
         using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string query = $"delete from cars where id={Carsid}";
        using var cmd = new NpgsqlCommand(query,conn);
        var res = cmd.ExecuteNonQuery();
        return res==0? "Can not delete cars" : "Deleted successfully!";
    }

    public void Getbyid(int Cars_id)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        System.Console.WriteLine("Type id of Cars that you are searching: ");
        int a = Convert.ToInt32(Console.ReadLine());
        System.Console.WriteLine("Item that you were searching for: ");
        var selectQuery = $"select * from cars where id = {a}";
        using var cmd = new NpgsqlCommand(selectQuery,conn);
        var res = cmd.ExecuteReader();
        while (res.Read())
        {
            System.Console.WriteLine($"{res["id"]}--{res["Model"]}--{res["Brand"]}--{res["Year"]}--{res["DailyPrice"]}");
        }
    }

  

    public void GetCars()
    {
          using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = "select * from cars";
        using var cmd = new NpgsqlCommand(query, conn);
        var result = cmd.ExecuteReader();
        while (result.Read())
        {
            System.Console.WriteLine($"{result["id"]}--{result["Model"]}--{result["Brand"]}--{result["Year"]}--{result["DailyPrice"]}");
        }
    }

    public string UptadeCars(int Cars_id, string Brand, string Model, int Year, decimal DailyPrice)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"update cars set cars_id ={Cars_id}, Brand ={Brand}, Model = {Model}, Year = {Year}, DailyPrice = {DailyPrice} where id={Cars_id}";
        var cmd = new NpgsqlCommand(query, conn);
        var res = cmd.ExecuteNonQuery();
        return res==0 ? "can not update cars": "cars updated successfully";
    
    }

  

    string? ICarsService.Getbyid(int Cars_id)
    {
        throw new NotImplementedException();
    }
}