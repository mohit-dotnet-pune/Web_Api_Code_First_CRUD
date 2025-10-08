using System.ComponentModel.DataAnnotations;

namespace Web_Api_Code_First_CRUD.Model
{
    public class Bike
    {
        [Key]
        public int BikeId { get; set; }

        [Required]
        public string? BikeName { get; set; }


        public string? BikeModel { get; set; }
        public string? BikeBrand { get; set; }

        [Range(100000,500000)]
        public int BikePrice { get; set; }
    }
}
