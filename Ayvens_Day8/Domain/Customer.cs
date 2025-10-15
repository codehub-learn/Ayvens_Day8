namespace Ayvens_Day8.Domain
{
    public class Customer
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        private int SecretId { get; set; }
        public List<Car> RentedCars { get; set; }

        public void PrintName()
        {
            Console.WriteLine(FullName);
        }
    }
}
