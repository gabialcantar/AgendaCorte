using AgendaCorte.Models;
using Microsoft.AspNetCore.Mvc;

namespace AgendaCorte.Controllers
{
    public class ContaController : Controller
    {
        private readonly AppDbContext _context;

        public ContaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Login model)
        {
            if (ModelState.IsValid)
            {
                // Verifica se existe usuário com Nick e Senha
                var usuario = _context.Cadastros
                    .FirstOrDefault(u => u.NickUsuario == model.NickUsuario && u.Senha == model.Senha);

                if (usuario != null)
                {
                    // Aqui você pode criar cookie, sessão, etc
                    TempData["Mensagem"] = $"Bem-vindo {usuario.Nome}!";
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Usuário ou senha inválidos.");
            }

            return View(model);
        }
    }
}
