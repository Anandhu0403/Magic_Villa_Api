using Magic_Villa_Api.Models;
using Magic_Villa_Api.Models.Dto;

namespace Magic_Villa_Api.Mapping
{
    public static class VillaMapping
    {
        public static Villa ToModel(this VillaDto dto)
        {
            return new Villa()
            {
                Id = dto.Id,
                Name = dto.Name,
                Amenity = dto.Amenity,
                Imageurl = dto.Imageurl,
                Occupancy = dto.Occupancy,
                Sqft = dto.Sqft,
                Rate = dto.Rate,
                Details = dto.Details

            };
        }

    }
}
