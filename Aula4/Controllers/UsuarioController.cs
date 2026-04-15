using Aula4.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Aula4.Controllers
{
    public class UsuarioController : Controller
    {
        // GET: PessoaController
        public ActionResult Index()
        {
            var lista = LerLista();
            return View(lista);
        }

        private List<Usuario> LerLista()
        {
            List<Usuario> lista;
            string usuarios = HttpContext.Session.GetString("usuarios");

            if (string.IsNullOrEmpty(usuarios))
                lista = IniciarLista();
            else
            {
                lista = JsonConvert.DeserializeObject<List<Usuario>>(usuarios);
                if (lista == null || lista.Count == 0)
                    lista = IniciarLista();
            }

            return lista;
        }

        private List<Usuario> IniciarLista()
        {
            List<Usuario> lista = Usuario.Lista;
            AtualizarLista(lista);
            return lista;
        }

        private void AtualizarLista(List<Usuario> lista)
        {
            string usuarios = JsonConvert.SerializeObject(lista);
            HttpContext.Session.SetString("usuarios", usuarios);
        }

        // GET: PessoaController/Details/5
        public ActionResult Details(int id)
        {
            var lista = LerLista();
            if (id < 0 || id >= lista.Count)
                return NotFound();
            return View(lista[id]);
        }

        // GET: PessoaController/Create
        public ActionResult Create()
        {
            return View(new Usuario());
        }

        // POST: PessoaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Usuario usuario)
        {
            try
            {
                var lista = LerLista();
                lista.Add(usuario);
                AtualizarLista(lista);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PessoaController/Edit/5
        public ActionResult Edit(int id)
        {
            var lista = LerLista();
            if (id < 0 || id >= lista.Count)
                return NotFound();
            return View(lista[id]);
        }

        // POST: PessoaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Usuario usuario)
        {
            try
            {
                var lista = LerLista();
                if (id < 0 || id >= lista.Count)
                    return NotFound();

                lista[id] = usuario;
                AtualizarLista(lista);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PessoaController/Delete/5
        public ActionResult Delete(int id)
        {
            var lista = LerLista();
            if (id < 0 || id >= lista.Count)
                return NotFound();

            ViewBag.Id = id; 
            return View(lista[id]);
        }

        // POST: PessoaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var lista = LerLista();
                if (id < 0 || id >= lista.Count)
                    return NotFound();

                lista.RemoveAt(id);
                AtualizarLista(lista);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}