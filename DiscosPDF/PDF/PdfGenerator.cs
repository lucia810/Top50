using System;
using System.Collections.Generic;
using DiscosPDF.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

using QuestDocument = QuestPDF.Fluent.Document;

namespace DiscosPDF.Pdf
{
    public class PdfGenerator
    {
        private readonly IList<AlbumItem> _albums;

        public PdfGenerator(IList<AlbumItem> albums)
        {
            _albums = albums ?? throw new ArgumentNullException(nameof(albums));
        }

        public byte[] Generate()
        {
            // LICENCIA OBLIGATORIA
            QuestPDF.Settings.License = LicenseType.Community;

            IDocument document = QuestDocument.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Content().Column(column =>
                    {
                        column.Spacing(12);

                        // TITULO
                        column.Item()
                            .Text("Informe Musical – Últimos 10 días")
                            .FontSize(24)
                            .Bold();

                        column.Item()
                            .Text("Tendencias de álbumes y artistas")
                            .FontSize(14)
                            .Italic()
                            .FontColor("#555");

                        column.Item()
                            .Text($"Generado el {DateTime.Now:dd/MM/yyyy}")
                            .FontSize(10)
                            .FontColor("#777");

                        column.Item().LineHorizontal(1).LineColor("#DDD");

                        // TABLA
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); // Fecha
                                columns.RelativeColumn(3); // Artista
                                columns.RelativeColumn(3); // Álbum
                                columns.RelativeColumn(2); // Año
                                columns.RelativeColumn(2); // Ventas
                                columns.RelativeColumn(2); // Streams
                                columns.RelativeColumn(2); // Variación
                                columns.RelativeColumn(2); // Rank
                            });

                            // CABECERA
                            HeaderCell(table, "Fecha");
                            HeaderCell(table, "Artista");
                            HeaderCell(table, "Álbum");
                            HeaderCell(table, "Año");
                            HeaderCell(table, "Ventas");
                            HeaderCell(table, "Streams");
                            HeaderCell(table, "Variación");
                            HeaderCell(table, "Rank");

                            // FILAS CON ESTILO MEJORADO
                            int index = 0;

                            foreach (var a in _albums)
                            {
                                // Zebra rows
                                string background = index % 2 == 0
                                    ? "#FFFFFF"
                                    : "#F7F7FF";

                                BodyCell(table, a.Fecha.ToString("dd/MM"), background);
                                BodyCell(table, a.Artista ?? "-", background);
                                BodyCell(table, a.Album ?? "-", background);

                                // Centrado: Año
                                BodyCell(table, a.Anio.ToString(), background, alignCenter: true);

                                // Centrado: Ventas
                                BodyCell(table, a.Ventas ?? "-", background, alignCenter: true);

                                // Alineado a la derecha: Streams
                                BodyCell(table,
                                    a.Streams.ToString("N0"),
                                    background,
                                    alignRight: true);

                                // Variación con color y alineada a la derecha
                                string variacion = a.Variacion >= 0
                                    ? $"↑ {a.Variacion:N0}"
                                    : $"↓ {Math.Abs(a.Variacion):N0}";

                                string color = a.Variacion >= 0
                                    ? "#008000"
                                    : "#C00000";

                                BodyCell(table,
                                    variacion,
                                    background,
                                    alignRight: true,
                                    fontColor: color);

                                // Centrado: Rank
                                BodyCell(table,
                                    a.Ranking.ToString(),
                                    background,
                                    alignCenter: true);

                                index++;
                            }
                        });
                    });
                });
            });

            return document.GeneratePdf();
        }

        
        // CABECERA BONITA
        
        private static void HeaderCell(TableDescriptor table, string text)
        {
            table.Cell()
                .PaddingVertical(8)
                .PaddingHorizontal(6)
                .Background("#BFA2FF")
                .BorderBottom(1)
                .BorderColor("#AAA")
                .AlignMiddle()
                .Text(text)
                .Bold()
                .FontSize(11);
        }
        private static void BodyCell(
            TableDescriptor table,
            string text,
            string background,
            bool alignRight = false,
            bool alignCenter = false,
            string fontColor = "#222")
        {
            var cell = table.Cell()
                .Background(background)
                .PaddingVertical(6)
                .PaddingHorizontal(6)
                .BorderBottom(1)
                .BorderColor("#E0E0E0");

          
            if (alignRight)
            {
                cell.AlignRight()
                    .Text(text)
                    .FontSize(10)
                    .FontColor(fontColor);
            }
            else if (alignCenter)
            {
                cell.AlignCenter()
                    .Text(text)
                    .FontSize(10)
                    .FontColor(fontColor);
            }
            else
            {
                cell.Text(text)
                    .FontSize(10)
                    .FontColor(fontColor);
            }
        }
    }
}
