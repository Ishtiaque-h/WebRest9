using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebRest.EF.Data;
using WebRest.EF.Models;
using WebRestAPI.Interfaces.Area.Common;


namespace WebRestAPI.Controllers.UD;

[ApiController]
[Route("api/[controller]")]
public class CustomerAddressController : ControllerBase, iCRUD<CustomerAddress>
{
    private WebRestOracleContext _context;
    // Create a field to store the mapper object
    private readonly IMapper _mapper;

    public CustomerAddressController(WebRestOracleContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    [Route("Get")]
    public async Task<IActionResult> Get()
    {

        var lst = await _context.CustomerAddresses.ToListAsync();
        return Ok(lst);
    }


    [HttpGet]
    [Route("Get/{ID}")]
    public async Task<IActionResult> Get(string ID)
    {
        var itm = await _context.CustomerAddresses.Where(x => x.CustomerAddressId == ID).FirstOrDefaultAsync();
        return Ok(itm);
    }


    [HttpDelete]
    [Route("Delete/{ID}")]
    public async Task<IActionResult> Delete(string ID)
    {
        var itm = await _context.CustomerAddresses.Where(x => x.CustomerAddressId == ID).FirstOrDefaultAsync();
        if (itm == null)
        {
            return StatusCode(StatusCodes.Status204NoContent, "Record not deleted. ");
        }
        try
        {
            _context.CustomerAddresses.Remove(itm);
            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status204NoContent, "Record not deleted. " + ex.Message);
        }
    }

    [HttpPut]
    public async Task<IActionResult> Put([FromBody] CustomerAddress _Item)
    {
        var trans = _context.Database.BeginTransaction();

        try
        {
            var itm = await _context.CustomerAddresses.AsNoTracking()
            .Where(x => x.CustomerAddressId == _Item.CustomerAddressId)
            .FirstOrDefaultAsync();
            if (itm != null)
            {
                itm = _mapper.Map<CustomerAddress>(_Item);
                _context.CustomerAddresses.Update(itm);
                await _context.SaveChangesAsync();
                trans.Commit();

            }
        }
        catch (Exception ex)
        {
            trans.Rollback();
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CustomerAddress _Item)
    {
        var trans = _context.Database.BeginTransaction();
        try
        {
            _Item.CustomerAddressId = Guid.NewGuid().ToString().ToUpper().Replace("-", "");
            _context.CustomerAddresses.Add(_Item);
            await _context.SaveChangesAsync();
            trans.Commit();
        }
        catch (Exception ex)
        {
            trans.Rollback();
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }
        return Ok(_Item);
    }
}
