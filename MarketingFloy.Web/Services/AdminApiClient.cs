using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MarketingFloy.Web.Services;

public class AdminApiClient(HttpClient httpClient, TokenService tokenService)
{
    private void SetAuth()
    {
        httpClient.DefaultRequestHeaders.Authorization = tokenService.Token is null
            ? null
            : new AuthenticationHeaderValue("Bearer", tokenService.Token);
    }

    public async Task<LoginResult?> LoginAsync(string username, string password)
    {
        var response = await httpClient.PostAsJsonAsync("/api/auth/login",
            new { Username = username, Password = password });
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<LoginResult>();
    }

    public async Task<List<ContactMessageDto>?> GetMessagesAsync()
    {
        SetAuth();
        return await httpClient.GetFromJsonAsync<List<ContactMessageDto>>("/api/contact");
    }

    public async Task<bool> MarkMessageReadAsync(int id)
    {
        SetAuth();
        var response = await httpClient.PutAsync($"/api/contact/{id}/read", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteMessageAsync(int id)
    {
        SetAuth();
        var response = await httpClient.DeleteAsync($"/api/contact/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<GalleryImageDto>?> GetAllGalleryImagesAsync()
    {
        SetAuth();
        return await httpClient.GetFromJsonAsync<List<GalleryImageDto>>("/api/gallery/all");
    }

    public async Task<bool> UploadGalleryImageAsync(
        Stream stream, string fileName, string titulo, string? descripcion, int orden)
    {
        SetAuth();
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(stream), "imagen", fileName);
        content.Add(new StringContent(titulo), "titulo");
        if (!string.IsNullOrEmpty(descripcion))
            content.Add(new StringContent(descripcion), "descripcion");
        content.Add(new StringContent(orden.ToString()), "orden");
        var response = await httpClient.PostAsync("/api/gallery/upload", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ToggleGalleryImageAsync(GalleryImageDto img)
    {
        SetAuth();
        var response = await httpClient.PutAsJsonAsync($"/api/gallery/{img.Id}",
            new { img.Titulo, img.Descripcion, img.Orden, Activo = !img.Activo });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteGalleryImageAsync(int id)
    {
        SetAuth();
        var response = await httpClient.DeleteAsync($"/api/gallery/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<DashboardStats?> GetStatsAsync()
    {
        SetAuth();
        return await httpClient.GetFromJsonAsync<DashboardStats>("/api/visits/stats");
    }
}

// ── DTOs ──────────────────────────────────────────────────────────────────────
public record LoginResult(string Token, string Username);

public record ContactMessageDto(
    int Id, string Nombre, string Email, string Mensaje,
    DateTime FechaCreacion, bool Leido);

public record GalleryImageDto(
    int Id, string Titulo, string? Descripcion, string UrlImagen,
    int Orden, bool Activo, DateTime FechaSubida);

public record DashboardStats(int Total, int Hoy, int Unread, int Gallery);
