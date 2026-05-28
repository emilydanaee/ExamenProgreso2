using ExamenProgreso2.Models;
using ExamenProgreso2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ExamenProgreso2.Controllers
{
    public class PokemonController : Controller
    {
        public async Task<ActionResult> Index(string nombre = "")
        {
            try
            {
                if (string.IsNullOrEmpty(nombre))
                {
                    return View();
                }

                PokemonService service =
                    new PokemonService();

                Pokemon pokemon =
                    await service.ObtenerPokemon(nombre);

                if (pokemon == null)
                {
                    ViewBag.Error =
                        "El Pokémon no existe.";

                    return View();
                }

                return View(pokemon);
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    "Error: " + ex.Message;

                return View();
            }
        }
    }
}