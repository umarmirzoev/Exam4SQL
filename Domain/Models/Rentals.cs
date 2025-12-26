namespace Domain;

public class Rentals
{
    public int Id {get;set;}
    public int Cars_id {get;set;}
    public int Customers_id {get;set;}
    public DateOnly Rent_date {get;set;}
    public DateOnly Return_date {get;set;}
    public decimal Total_price {get;set;}
}