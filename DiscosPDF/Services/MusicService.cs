using System.Text.Json;
using DiscosPDF.Models;

namespace DiscosPDF.Services
{
    public class MusicService
    {
        private readonly HttpClient _http = new HttpClient();

        public async Task<MusicResponse?> GetMusicAsync()
        {
            try
            {
                // API Real de iTunes para traer 50 canciones
                string url = "https://itunes.apple.com/search?term=pop&limit=50&entity=song";
                string json = await _http.GetStringAsync(url);

                using JsonDocument doc = JsonDocument.Parse(json);
                var response = new MusicResponse { top50 = new List<AlbumData>() };
                int rank = 1;

                foreach (var element in doc.RootElement.GetProperty("results").EnumerateArray())
                {
                    response.top50.Add(new AlbumData
                    {
                        ranking = rank++,
                        artista = element.GetProperty("artistName").GetString() ?? "Artista",
                        album = element.GetProperty("collectionName").GetString() ?? "Álbum",
                        anio = 2024,
                        ventas = new Random().Next(1000000, 50000000)
                    });
                }
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error API: {ex.Message}");
                return null;
            }
        }
    }
}