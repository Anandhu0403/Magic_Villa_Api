using System.ComponentModel.DataAnnotations;

namespace Magic_Villa_Api.Models.Dto
{
    public class VillaDto
    {
        public int Id { get; set; }
        [MaxLength(30)]
        public required string Name { get; set; }

        public string Details { get; set; }
        

        public double Rate { get; set; }
        public int Sqft { get; set; }
        public int Occupancy { get; set; }

        public string Imageurl { get; set; }

        public string Amenity { get; set; }

    }
}
