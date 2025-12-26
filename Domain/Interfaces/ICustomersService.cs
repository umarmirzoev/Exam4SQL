    namespace Domain;

    public interface ICustomersService
    {
        public void AddCustomers(Customers customers);
        public string UptadeCustomers(int Customer_id, string Fullname, string Phone);
        public string? DeleteCustomers(int Customer_id);
        public void GetCustomers();

    }