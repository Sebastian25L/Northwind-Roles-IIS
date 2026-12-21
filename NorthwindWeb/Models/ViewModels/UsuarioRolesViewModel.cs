namespace NorthwindWeb.Models.ViewModels;

public class UsuarioRolesViewModel
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public bool EmailConfirmado { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
}

public class GestionRolesViewModel
{
    public string UserId { get; set; } = "";
    public string Email { get; set; } = "";
    public bool EsUsuarioActual { get; set; }
    public List<RolAsignableViewModel> Roles { get; set; } = new();
}

public class RolAsignableViewModel
{
    public string Nombre { get; set; } = "";
    public bool Asignado { get; set; }
}
