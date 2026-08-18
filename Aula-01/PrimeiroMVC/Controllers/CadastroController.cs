using Microsoft.AspNetCore.Mvc;

namespace AulasMVC;

//Controlador

public class CadastroController: Controller
{
    public IActionResult Aluno()
    {
        return View();
    }
}
