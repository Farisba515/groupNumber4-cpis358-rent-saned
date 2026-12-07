namespace RentSaned.Models
{
    // Customer: the data that comes from the Sign Up form
    public class Customer
    {
        public int id { get; set; }
        public string fullName { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string password { get; set; }
        public DateTime birthDate { get; set; }
        public string city { get; set; }
        public string? district { get; set; }
        public string accountType { get; set; }
        public string? notes { get; set; }

        public Customer()
        {

        }
    }
}
