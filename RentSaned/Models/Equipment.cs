namespace RentSaned.Models
{
    // Equipment: one medical item that the customer can rent
    public class Equipment
    {
        public int id { get; set; }
        public string name { get; set; }
        public string category { get; set; }
        public int dayPrice { get; set; }
        public int weekPrice { get; set; }
        public int monthPrice { get; set; }

        public Equipment()
        {

        }
    }
}
