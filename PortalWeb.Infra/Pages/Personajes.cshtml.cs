using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PortalWeb.Infra.DTOs;

namespace PortalWeb.Infra.Pages
{
    [IgnoreAntiforgeryToken]
    public class PersonajesModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PersonajesModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public string TokenManual { get; set; }

        [BindProperty]
        public int? PersonajeId { get; set; }

        public List<PersonajeDto> Personajes { get; set; } = new List<PersonajeDto>();
        public string Mensaje { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(TokenManual))
            {
                Mensaje = "Error: El servidor recibió el campo del Token vacío.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", TokenManual.Trim());

            string url = (PersonajeId > 0)
                ? $"https://localhost:7148/api/Personajes/{PersonajeId}"
                : "https://localhost:7148/api/Personajes";

            try
            {
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    if (PersonajeId > 0)
                    {
                        var p = await response.Content.ReadFromJsonAsync<PersonajeDto>();
                        if (p != null) Personajes.Add(p);
                    }
                    else
                    {
                        Personajes = await response.Content.ReadFromJsonAsync<List<PersonajeDto>>() ?? new List<PersonajeDto>();
                    }
                }
                else
                {
                    Mensaje = "Token inválido o API fuera de línea (Error: " + response.StatusCode + ")";
                }
            }
            catch (Exception ex)
            {
                Mensaje = "Error de conexión: " + ex.Message;
            }
            return Page();
        }
    }
}