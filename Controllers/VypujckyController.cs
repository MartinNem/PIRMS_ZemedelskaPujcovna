using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZemedelskaPujcovna.Models;

namespace ZemedelskaPujcovna.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VypujckyController : ControllerBase
    {
        private readonly ZemedelskaPujcovnaDbContext _context;

        public VypujckyController(ZemedelskaPujcovnaDbContext context)
        {
            _context = context;
        }

        // POST: api/vypujcky
        [HttpPost]
        [Authorize(Roles = "Zakaznik")]
        public async Task<IActionResult> VytvoritZadost([FromBody] Vypujcka novaVypujcka)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var stroj = await _context.Stroje.FindAsync(novaVypujcka.StrojId);
            if (stroj == null) return NotFound("Požadovaný zemědělský stroj neexistuje.");

            novaVypujcka.Stav = "Zadost";
            _context.Vypujcky.Add(novaVypujcka);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(VytvoritZadost), new { id = novaVypujcka.Id }, novaVypujcka);
        }

        // PUT: api/vypujcky/{id}/schvalit
        [HttpPut("{id}/schvalit")]
        [Authorize(Roles = "Zamestnanec")]
        public async Task<IActionResult> SchvalitVypujcku(int id)
        {
            var vypujcka = await _context.Vypujcky
                .Include(v => v.Stroj)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vypujcka == null) return NotFound("Výpůjčka nebyla nalezena.");
            if (vypujcka.Stav != "Zadost") return BadRequest("Lze schválit pouze čekající žádosti.");
            if (vypujcka.Stroj!.DostupneKusy <= 0) return BadRequest("Chyba: Zemědělská technika není momentálně skladem.");

            vypujcka.Stav = "Aktivni";
            vypujcka.Stroj.DostupneKusy -= 1;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUT: api/vypujcky/{id}/vratit
        [HttpPut("{id}/vratit")]
        [Authorize(Roles = "Zamestnanec")]
        public async Task<IActionResult> VratitVypujcku(int id)
        {
            var vypujcka = await _context.Vypujcky
                .Include(v => v.Stroj)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vypujcka == null) return NotFound("Výpůjčka nebyla nalezena.");
            if (vypujcka.Stav != "Aktivni") return BadRequest("Nelze ukončit výpůjčku, která není aktivní.");

            vypujcka.Stav = "Dokonceno";
            vypujcka.Stroj!.DostupneKusy += 1;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}