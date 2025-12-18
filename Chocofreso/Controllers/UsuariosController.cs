using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Chocofreso.ViewModels;
using Chocofreso.Models;

namespace Chocofreso.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ChocofresoContext _context;

        public UsuariosController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ChocofresoContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // GET: Usuarios (CON BUSCADOR)
        public async Task<IActionResult> Index(string searchEmail)
        {
            ViewData["CurrentFilterEmail"] = searchEmail;

            var users = _userManager.Users.AsQueryable();

            if (!String.IsNullOrEmpty(searchEmail))
            {
                users = users.Where(u => u.Email.Contains(searchEmail) || u.UserName.Contains(searchEmail));
            }

            var userList = await users.ToListAsync();

            // Obtener roles de cada usuario
            var userWithRoles = new List<UserWithRolesViewModel>();
            foreach (var user in userList)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userWithRoles.Add(new UserWithRolesViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = string.Join(", ", roles)
                });
            }

            return View(userWithRoles);
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.Roles = string.Join(", ", roles);

            return View(user);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            ViewBag.Roles = _roleManager.Roles.ToList();
            return View();
        }

        // POST: Usuarios/Create
        // ✅ SIMPLE: Solo crea el usuario, sin tablas adicionales
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Asignar rol
                    if (!string.IsNullOrEmpty(model.RoleName))
                    {
                        await _userManager.AddToRoleAsync(user, model.RoleName);
                    }

                    TempData["Success"] = "Usuario creado exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            ViewBag.Roles = _roleManager.Roles.ToList();
            return View(model);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                CurrentRole = userRoles.FirstOrDefault()
            };

            ViewBag.Roles = _roleManager.Roles.ToList();
            return View(model);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EditUserViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                user.Email = model.Email;
                user.UserName = model.Email;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    // Actualizar rol
                    var currentRoles = await _userManager.GetRolesAsync(user);
                    await _userManager.RemoveFromRolesAsync(user, currentRoles);

                    if (!string.IsNullOrEmpty(model.NewRole))
                    {
                        await _userManager.AddToRoleAsync(user, model.NewRole);
                    }

                    // Cambiar contraseña si se proporcionó
                    if (!string.IsNullOrEmpty(model.NewPassword))
                    {
                        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                        await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                    }

                    TempData["Success"] = "Usuario actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            ViewBag.Roles = _roleManager.Roles.ToList();
            return View(model);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.Roles = string.Join(", ", roles);

            // ✅ Verificar si tiene Empleado/Cliente asociado
            var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.UserId == id);
            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.UserId == id);

            ViewBag.TieneEmpleado = empleado != null;
            ViewBag.TieneCliente = cliente != null;
            ViewBag.EmpleadoNombre = empleado != null ? $"{empleado.Nombre} {empleado.Apellido}" : null;
            ViewBag.ClienteNombre = cliente != null ? $"{cliente.Nombre} {cliente.Apellido}" : null;

            return View(user);
        }

        // POST: Usuarios/Delete/5
        // ✅ Elimina Empleado/Cliente asociado antes de eliminar el usuario
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                try
                {
                    // 1. Buscar y eliminar Empleado asociado
                    var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.UserId == id);
                    if (empleado != null)
                    {
                        _context.Empleados.Remove(empleado);
                        await _context.SaveChangesAsync();
                    }

                    // 2. Buscar y eliminar Cliente asociado
                    var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.UserId == id);
                    if (cliente != null)
                    {
                        _context.Clientes.Remove(cliente);
                        await _context.SaveChangesAsync();
                    }

                    // 3. Eliminar el usuario
                    var result = await _userManager.DeleteAsync(user);

                    if (result.Succeeded)
                    {
                        if (empleado != null || cliente != null)
                        {
                            TempData["Success"] = "Usuario y registros asociados eliminados exitosamente";
                        }
                        else
                        {
                            TempData["Success"] = "Usuario eliminado exitosamente";
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Error al eliminar el usuario: " +
                            string.Join(", ", result.Errors.Select(e => e.Description));
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error al eliminar: {ex.Message}";
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}