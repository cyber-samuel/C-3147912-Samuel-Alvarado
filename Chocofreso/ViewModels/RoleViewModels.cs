using System.ComponentModel.DataAnnotations;

namespace Chocofreso.ViewModels
{
    public class RoleWithCountViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int UserCount { get; set; }
    }

    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "El nombre del rol es obligatorio")]
        [Display(Name = "Nombre del Rol")]
        public string RoleName { get; set; }
    }

    public class EditRoleViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "El nombre del rol es obligatorio")]
        [Display(Name = "Nombre del Rol")]
        public string RoleName { get; set; }
    }
}