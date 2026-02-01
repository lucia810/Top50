namespace DiscosPDF.Models
{
    public class MusicResponse
    {
        public List<AlbumData> top50 { get; set; }
    }

    public class AlbumData
    {
        public int ranking { get; set; }
        public string artista { get; set; }
        public string album { get; set; }
        public int anio { get; set; }
        public int ventas { get; set; }
    }
}
