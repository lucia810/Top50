namespace DiscosPDF.Models
{
    public class AlbumItem
    {
        public DateTime Fecha { get; set; }
        public string Artista { get; set; }
        public string Album { get; set; }
        public int Anio { get; set; }
        public string Ventas { get; set; }
        public int Streams { get; set; }
        public int Variacion { get; set; }
        public int Ranking { get; set; }
    }
}
