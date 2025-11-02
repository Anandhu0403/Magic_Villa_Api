namespace Magic_Villa_Api.Models
{
    public class Villa
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string Details { get; set; }

        public double Rate { get; set; }
        public int Sqft { get; set; }
        public int Occupancy { get; set; }

        public string Imageurl { get; set; }

        public string Amenity { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }
}
