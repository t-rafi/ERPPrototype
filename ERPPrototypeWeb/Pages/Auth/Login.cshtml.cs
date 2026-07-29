using ERPLib.DTOs.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace ERPPrototypeWeb.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public LoginRequestDto Input { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public LoginModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            var client = _httpClientFactory.CreateClient("ERPApi");
            var response = await client.PostAsJsonAsync("/api/Auth/login", Input);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                HttpContext.Session.SetString("JwtToken", result!.Token!);
                return RedirectToPage("/SalesBookingReport/Index");
            }

            ErrorMessage = "Invalid username or password";
            return Page();
        }
    }
}