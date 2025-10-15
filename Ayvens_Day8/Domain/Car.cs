namespace Ayvens_Day8.Domain
{
    public class Car
    {
        public int Id { get; set; }
        public required string Model { get; set; }
        public string? Color { get; set; }
        public int Mileage { get; set; }
        public Customer? Renter { get; set; }
    }
}
