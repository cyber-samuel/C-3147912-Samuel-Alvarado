using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Chocofreso.Models;

namespace Chocofreso.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class EmpleadoesController : Controller
    {
        private readonly ChocofresoContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public EmpleadoesController(
            ChocofresoContext context,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // ============================================================
        // GET: Empleadoes
        // ============================================================
        public async Task<IActionResult> Index()
        {
            return View(await _context.Empleados.ToListAsync());
        }

        // ============================================================
        // GET: Empleadoes/Details/5
        // ============================================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.EmpleadoId == id);

            if (empleado == null) return NotFound();

            return View(empleado);
        }

        // ============================================================
        // GET: Empleadoes/Create
        // ============================================================
        public IActionResult Create()
        {
            return View();
        }

        // ============================================================
        // POST: Empleadoes/Create
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empleado empleado, string password)
        {
            if (ModelState.IsValid)
            {
                // 1. Crear usuario Identity
                var user = new IdentityUser
                {
                    UserName = empleado.Email,
                    Email = empleado.Email
                };

                var result = await _userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    foreach (var e in result.Errors)
                        ModelState.AddModelError("", e.Description);

                    return View(empleado);
                }

                // 2. Verificar si existe rol "Empleado"
                if (!await _roleManager.RoleExistsAsync("Empleado"))
                    await _roleManager.CreateAsync(new IdentityRole("Empleado"));

                // 3. Asignar rol
                await _userManager.AddToRoleAsync(user, "Empleado");

                // 4. Relacionar Empleado con UserId
                empleado.UserId = user.Id;

                // 5. Guardar en BD
                _context.Add(empleado);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Empleado creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            return View(empleado);
        }

        // ============================================================
        // GET: Empleadoes/Edit/5
        // ============================================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var empleado = await _context.Empleados.FindAsync(id);

            if (empleado == null) return NotFound();

            return View(empleado);
        }

        // ============================================================
        // POST: Empleadoes/Edit/5
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Empleado empleado)
        {
            if (id != empleado.EmpleadoId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(empleado);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Empleado actualizado exitosamente";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpleadoExists(empleado.EmpleadoId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(empleado);
        }

        // ============================================================
        // GET: Empleadoes/Delete/5
        // ============================================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var empleado = await _context.Empleados
                .Include(e => e.User) // IMPORTANTE: Incluir el usuario
                .FirstOrDefaultAsync(e => e.EmpleadoId == id);

            if (empleado == null) return NotFound();

            return View(empleado);
        }

        // ============================================================
        // POST: Empleadoes/DeleteConfirmed
        // ✅ CORREGIDO: Ahora elimina el usuario también
        // ============================================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1. Buscar el empleado con su usuario relacionado
            var empleado = await _context.Empleados
                .Include(e => e.User) // IMPORTANTE: Incluir el usuario
                .FirstOrDefaultAsync(e => e.EmpleadoId == id);

            if (empleado == null)
            {
                TempData["Error"] = "Empleado no encontrado";
                return RedirectToAction(nameof(Index));
            }

            // 2. Guardar referencia al usuario antes de eliminar
            var user = empleado.User;

            try
            {
                // 3. Eliminar el empleado primero
                _context.Empleados.Remove(empleado);
                await _context.SaveChangesAsync();

                // 4. Eliminar el usuario de Identity si existe
                if (user != null)
                {
                    var result = await _userManager.DeleteAsync(user);

                    if (!result.Succeeded)
                    {
                        // Log de errores (opcional)
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        TempData["Warning"] = $"Empleado eliminado pero hubo problemas al eliminar el usuario: {errors}";
                        return RedirectToAction(nameof(Index));
                    }
                }

                TempData["Success"] = "Empleado y usuario eliminados exitosamente";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // Método auxiliar
        // ============================================================
        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.EmpleadoId == id);
        }
    }
}   