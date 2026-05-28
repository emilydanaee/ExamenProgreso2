using ExamenProgreso2.Models;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using static ExamenProgreso2.Models.Pokemon;

namespace ExamenProgreso2.Services
{
    public class PokemonService
    {
        private readonly string baseUrl = "https://pokeapi.co/api/v2/";

        public async Task<Pokemon> ObtenerPokemon(string nombre)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // URL base
                    client.BaseAddress = new Uri(baseUrl);

                    // Solicitud GET
                    HttpResponseMessage response = await client.GetAsync( $"pokemon/{nombre}");

                    // Validar respuesta
                    response.EnsureSuccessStatusCode();

                    // Leer JSON
                    string json = await response.Content.ReadAsStringAsync();

                    // Convertir JSON a objeto
                    Pokemon pokemon = JsonConvert.DeserializeObject<Pokemon>(json);

                    return pokemon;
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception(
                    "Error consumiendo la API: " + ex.Message);
            }
        }
    }
}