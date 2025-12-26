using System.ComponentModel;
using System.Runtime.CompilerServices;
using Domain;
using Infrastructure;
namespace MyApp;
class Program
{
    static void Main(string[] args)
    {
        CustomerService customerService = new CustomerService();
        CarsService carsService = new CarsService();
        RentalsService rentalsService = new RentalsService();
       
        
while (true)
{
    System.Console.WriteLine("Choose operation: ");
    System.Console.WriteLine(
        "1-Add Customers.\n2-Delete Customers\n3-Get all customers \n4-Update customers\n5-Add cars\n6-Delete cars\n7-Get all cars\n8-Update cars \n9-Rent Cars\n10-Return Cars"
    );
    var a = Console.ReadLine();
    switch (a)
    {
        case "1":
            System.Console.WriteLine("Eneter Full Name: ");
            var name = Console.ReadLine();
            System.Console.WriteLine("Enter phone: ");
            var phone = Console.ReadLine();
            var customer = new Customers(){Fullname = name, Phone = phone};
            customerService.AddCustomers(customer);
            break;
        case "2":
            System.Console.WriteLine("enter id of customers that you want to delete: ");
            var Customer_id = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine(customerService.DeleteCustomers(Customer_id));
            break;
          case "3" :
         System.Console.WriteLine("All customers");
         customerService.GetCustomers();
         break;
        case "4" :
               System.Console.WriteLine("Enter id: ");
            var idS = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine("Enter new Fullname: ");
            var newname =Console.ReadLine();
            System.Console.WriteLine("Enter new Phone: ");
            var newPhone =Console.ReadLine();
            System.Console.WriteLine(customerService.UptadeCustomers(idS, newname, newPhone));
        break;
        case "5":
             System.Console.WriteLine("Eneter Brand, Model,Year,DailyPrice : ");
            var name_ = Console.ReadLine();
            var cars = new Cars() {Brand = name_, Model = name_};
            carsService.AddCars(cars);
        break;
        case "6" :
         System.Console.WriteLine("enter id of cars that you want to delete: ");
            var cars_id = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine(customerService.DeleteCustomers(cars_id));
        break;
        case "7" :
         System.Console.WriteLine("All cars");
         carsService.GetCars();
        break;
        case "9":
        System.Console.WriteLine("Enter car id to rent: ");
        var rentId = Convert.ToInt32(Console.ReadLine());
        rentalsService.RentCar(rentId);
         break;

    case "10":
        System.Console.WriteLine("Enter car id to return: ");
        var returnId = Convert.ToInt32(Console.ReadLine());
        rentalsService.ReturnCar(returnId);
        break;

        
   
               
    }   
    }
    }
}
