using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Chocofreso.Models;
using Microsoft.AspNetCore.Authorization;

namespace Chocofreso.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ClientesController : Controller
    {
        private readonly ChocofresoContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ClientesController(
            ChocofresoContext context,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // ============================================
        // GET: Clientes
        // ============================================
        public async Task<IActionResult> Index()
        {
            return View(await _context.Clientes.ToListAsync());
        }

        // ============================================
        // GET: Clientes/Details/5
        // ============================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.ClienteId == id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // ============================================
        // GET: Clientes/Create
        // ============================================
        public IActionResult Create()
        {
            return View();
        }

        // ============================================
        // POST: Clientes/Create
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cliente cliente, string password)
        {
            if (ModelState.IsValid)
            {
                // 1. Crear usuario en Identity
                var user = new IdentityUser
                {
                    UserName = cliente.Email,
                    Email = cliente.Email
                };

                var result = await _userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    foreach (var e in result.Errors)
                        ModelState.AddModelError("", e.Description);

                    return View(cliente);
                }

                // 2. Asegurar rol Cliente
                if (!await _roleManager.RoleExistsAsync("Cliente"))
                    await _roleManager.CreateAsync(new IdentityRole("Cliente"));

                // 3. Asignar el rol
                await _userManager.AddToRoleAsync(user, "Cliente");

                // 4. Relacionar y guardar Cliente
                cliente.UserId = user.Id;
                _context.Add(cliente);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Cliente creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        // ============================================
        // GET: Clientes/Edit/5
        // ============================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // ============================================
        // POST: Clientes/Edit/5
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.ClienteId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cliente actualizado exitosamente";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.ClienteId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        // ============================================
        // GET: Clientes/Delete/5
        // ============================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.User) // IMPORTANTE: Incluir el usuario
                .FirstOrDefaultAsync(c => c.ClienteId == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // ============================================
        // POST: Clientes/Delete
        // ✅ CORREGIDO: Ahora elimina el usuario también
        // ============================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1. Buscar el cliente con su usuario relacionado
            var cliente = await _context.Clientes
                .Include(c => c.User) // IMPORTANTE: Incluir el usuario
                .FirstOrDefaultAsync(c => c.ClienteId == id);

            if (cliente == null)
            {
                TempData["Error"] = "Cliente no encontrado";
                return RedirectToAction(nameof(Index));
            }

            // 2. Guardar referencia al usuario antes de eliminar
            var user = cliente.User;

            try
            {
                // 3. Eliminar el cliente primero
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                // 4. Eliminar el usuario de Identity si existe
                if (user != null)
                {
                    var result = await _userManager.DeleteAsync(user);

                    if (!result.Succeeded)
                    {
                        // Log de errores (opcional)
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        TempData["Warning"] = $"Cliente eliminado pero hubo problemas al eliminar el usuario: {errors}";
                        return RedirectToAction(nameof(Index));
                    }
                }

                TempData["Success"] = "Cliente y usuario eliminados exitosamente";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // ============================================
        // Método auxiliar
        // ============================================
        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.ClienteId == id);
        }
    }
}