using DiscosPDF.Models;
using DiscosPDF.Services;
using DiscosPDF.Pdf;
using System.Collections.ObjectModel;

namespace DiscosPDF
{
    public partial class MainPage : ContentPage
    {
        private MusicResponse _musicData;
        private MusicService _service;
        public ObservableCollection<AlbumItem> Albums { get; set; }

        public MainPage()
        {
            InitializeComponent();
            _service = new MusicService();
            Albums = new ObservableCollection<AlbumItem>();
            BindingContext = this;
        }

        private async void BtnGetData_Clicked(object sender, EventArgs e)
        {
            LblStatus.Text = "Cargando Top 50 desde la API...";
            _musicData = await _service.GetMusicAsync();

            if (_musicData?.top50 != null && _musicData.top50.Any())
            {
                Albums.Clear();
                foreach (var item in _musicData.top50)
                {
                    Albums.Add(new AlbumItem
                    {
                        Fecha = DateTime.Now,
                        Artista = item.artista,
                        Album = item.album,
                        Anio = item.anio,
                        Ventas = item.ventas.ToString("N0"),
                        Ranking = item.ranking
                    });
                }
                LblStatus.Text = "Datos cargados correctamente";
                BtnGeneratePdf.IsEnabled = true;
            }
            else
            {
                LblStatus.Text = "Error al obtener datos de la API";
            }
        }

        // ESTE MÉTODO ES EL QUE DABA EL ERROR EN TU CAPTURA
        private async void BtnGeneratePdf_Clicked(object sender, EventArgs e)
        {
            if (Albums == null || !Albums.Any()) return;

            try
            {
                LblStatus.Text = "Generando PDF...";
                PdfGenerator generator = new PdfGenerator(Albums);
                byte[] pdfBytes = generator.Generate();

                string path = Path.Combine(FileSystem.AppDataDirectory, "musica.pdf");
                File.WriteAllBytes(path, pdfBytes);

                await Share.RequestAsync(new ShareFileRequest
                {
                    Title = "Mi Top 50",
                    File = new ShareFile(path)
                });
                LblStatus.Text = "PDF Compartido";
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}