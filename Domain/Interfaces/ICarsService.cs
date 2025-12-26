namespace Domain;

    public interface ICarsService
    {
        public void AddCars(Cars cars);
        public string UptadeCars(int Cars_id, string Brand, string Model, int Year,decimal DailyPrice);
        public string? DeleteCars(int Cars_id);
        public string? Getbyid(int Cars_id);
        public void GetCars();
     
    } 