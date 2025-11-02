using Magic_Villa_Api.Data;
using Magic_Villa_Api.Mapping;
using Magic_Villa_Api.Models;
using Magic_Villa_Api.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace Magic_Villa_Api.Controllers
{
    [ApiController]
    [Route("api/Villa")]

    public class VillaController : ControllerBase
    {
        private readonly ApplicationDbContextcs _db;

        public VillaController(ApplicationDbContextcs db)
        {
            _db = db;
        }
        [HttpGet]
        public ActionResult< IEnumerable<VillaDto>> GetVillas()
        {
            return Ok( _db.Villas);
        }
        [HttpGet("{id:int}",Name ="GetVilla")]
        public ActionResult<VillaDto>    GetVilla(int id)
        {
            if (id == 0)
            {
                //_logger.LogError("Error not found with id " + id);
                return BadRequest();
            }
            var villa=_db.Villas.FirstOrDefault(u=>u.Id==id);
            if (villa == null)
            {
              
                return NotFound();

            }
            else
            {
                return Ok(villa);
            }
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public ActionResult<VillaDto> CreateVilla([FromBody]VillaDto villadto)
        {
            if (villadto == null)
            {
                return BadRequest(villadto);
            }
            if(_db.Villas.Any(u=>u.Name.ToLower()==villadto.Name.ToLower()))
            {
                ModelState.AddModelError("", "Villa Already Exists");
                return BadRequest(ModelState);
            }
            if(villadto.Id > 0)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
           
            _db.Villas.Add(villadto.ToModel());
            _db.SaveChanges();
            return CreatedAtRoute("GetVilla",new {id=villadto.Id},villadto);


          
            
        }
        [HttpDelete("id:int", Name = "DeleteVilla")]
        public IActionResult DeleteVilla(int id)
        {
               if(id==0)
            {
                return BadRequest();
            }
           var villa= _db.Villas.FirstOrDefault(u => u.Id == id);
            if(villa==null)
            {
                return NotFound();
            }
            else
            {
                _db.Villas.Remove(villa);
                return NoContent();
            }
        }
        [HttpPut("id:int", Name = "UpdateVilla")]
        public ActionResult<VillaDto> UpdateVilla([FromBody] VillaDto villadto,int id)
        {
            if (villadto == null || id != villadto.Id)
                return BadRequest();

            var villa = _db.Villas.FirstOrDefault(u => u.Id == id);
            if (villa == null)
                return NotFound();

            // Update only the fields you want
            villa.Name = villadto.Name;
            villa.Details = villadto.Details;
            villa.Rate = villadto.Rate;
            villa.Sqft = villadto.Sqft;
            villa.Imageurl = villadto.Imageurl;
            villa.Occupancy = villadto.Occupancy;

            _db.Villas.Update(villa);
            _db.SaveChanges();

            return NoContent();
        }
    }
    
}
 