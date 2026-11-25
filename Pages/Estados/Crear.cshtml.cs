using KameRequest.Services;
using KameRequest.Services.Abstract;
// logica de la pantalla Crear.cshtml
using KameRequest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KameRequest.Pages.Estados;

[Authorize]
public class CrearModel(IEstadoService estados, IBitacoraService bitacora) : PageModel
{
    [BindProperty]
    public Estado Estado { get; set; } = new();

    // procesa los datos enviados desde el formulario
    public IActionResult OnPost()
    {
        try
        {
            Estado.idEstado = estados.Crear(Estado);
        }
        catch (ArgumentException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return Page();
        }
        bitacora.RegistrarCreacion(User, "estado", estados.Obtener(Estado.idEstado)!);
        TempData["Mensaje"] = "El estado se creo correctamente.";
        return RedirectToPage("Index");
    }
}

