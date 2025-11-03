using DotnetSewaApp.Api.Models;
using DotnetSewaApp.Api.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotnetSewaApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SewaController : ControllerBase
{
    private readonly AppDbContext _context;

    public SewaController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/sewa
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SewaReadDto>>> GetAll()
    {
        var list = await _context.Sewas
            .Select(s => new SewaReadDto
            {
                Id = s.Id,
                NamaPenyewa = s.NamaPenyewa,
                Barang = s.Barang,
                TanggalSewa = s.TanggalSewa,
                DurasiHari = s.DurasiHari,
            })
            .ToListAsync();

        return Ok(list);
    }

    // GET: api/sewa/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<SewaReadDto>> GetById(int id)
    {
        var s = await _context.Sewas.FindAsync(id);
        if (s == null) return NotFound();

        return Ok(new SewaReadDto()
        {
            Id = s.Id,
            NamaPenyewa = s.NamaPenyewa,
            Barang = s.Barang,
            TanggalSewa = s.TanggalSewa,
            DurasiHari = s.DurasiHari,
        });
    }

    // POST: api/sewa
    [HttpPost]
    public async Task<ActionResult<SewaReadDto>> Create(SewaCreateDto dto)
    {
        var s = new Sewa
        {
            NamaPenyewa = dto.NamaPenyewa,
            Barang = dto.Barang,
            TanggalSewa = dto.TanggalSewa,
            DurasiHari = dto.DurasiHari
        };

        _context.Sewas.Add(s);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = s.Id }, new SewaReadDto
        {
            Id = s.Id,
            NamaPenyewa = s.NamaPenyewa,
            Barang = s.Barang,
            TanggalSewa = s.TanggalSewa,
            DurasiHari = s.DurasiHari
        });
    }

    // PUT: api/sewa/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SewaCreateDto dto)
    {
        var s = await _context.Sewas.FindAsync(id);
        if (s == null) return NotFound();

        s.NamaPenyewa = dto.NamaPenyewa;
        s.Barang = dto.Barang;
        s.TanggalSewa = dto.TanggalSewa;
        s.DurasiHari = dto.DurasiHari;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/sewa/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _context.Sewas.FindAsync(id);
        if (s == null) return NotFound();

        _context.Sewas.Remove(s);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}