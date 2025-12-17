using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using gestionlocation.Models;
using QRCoder;
using System.Text.Json;

namespace gestionlocation.Services
{
    public class PdfService
    {
        private byte[] GenerateQRCode(Location location)
        {
            var qrData = new
            {
                LocationId = $"LOC-{location.Id:D6}",
                Client = $"{location.Client?.Nom} {location.Client?.Prenom}",
                Vehicle = $"{location.Vehicule?.Marque} {location.Vehicule?.Modele}",
                DateDebut = location.DateDebut.ToString("dd/MM/yyyy"),
                DateFin = location.DateFin.ToString("dd/MM/yyyy"),
                PrixTotal = $"{location.PrixTotal:F2} EUR"
            };

            var jsonData = JsonSerializer.Serialize(qrData);
            
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(jsonData, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            return qrCode.GetGraphic(20);
        }

        public byte[] GenerateContractPdf(Location location)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var qrCodeBytes = GenerateQRCode(location);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    // Header with QR Code
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Background(Colors.Blue.Darken2).Padding(15).Column(column =>
                            {
                                column.Item().Text("CONTRAT DE LOCATION").FontSize(18).Bold().FontColor(Colors.White);
                                column.Item().Text("GESTION LOCATION").FontSize(12).FontColor(Colors.White);
                            });
                            col.Item().Background(Colors.Blue.Lighten3).Padding(10).Text($"N° {location.Id:D6}").FontSize(14).Bold();
                        });

                        row.ConstantItem(100).AlignRight().Image(qrCodeBytes);
                    });

                    page.Content().PaddingTop(10).Column(column =>
                    {
                        column.Spacing(12);

                        // Info Client
                        column.Item().Background(Colors.Grey.Lighten3).Padding(10).Column(col =>
                        {
                            col.Item().Text("INFORMATIONS CLIENT").FontSize(12).Bold().FontColor(Colors.Blue.Darken2);
                            col.Item().PaddingTop(5).Row(r =>
                            {
                                r.RelativeItem().Text($"Nom: {location.Client?.Nom} {location.Client?.Prenom}").SemiBold();
                            });
                            col.Item().Text($"Email: {location.Client?.Email}").FontSize(9);
                            col.Item().Text($"Téléphone: {location.Client?.Telephone}").FontSize(9);
                            col.Item().Text($"Adresse: {location.Client?.Adresse}").FontSize(9);
                        });

                        // Info Véhicule
                        column.Item().Background(Colors.Grey.Lighten3).Padding(10).Column(col =>
                        {
                            col.Item().Text("INFORMATIONS VÉHICULE").FontSize(12).Bold().FontColor(Colors.Blue.Darken2);
                            col.Item().PaddingTop(5).Row(r =>
                            {
                                r.RelativeItem().Text($"{location.Vehicule?.Marque} {location.Vehicule?.Modele}").SemiBold();
                            });
                            col.Item().Text($"Immatriculation: {location.Vehicule?.Immatriculation}").FontSize(9);
                            col.Item().Text($"Année: {location.Vehicule?.Annee}").FontSize(9);
                            col.Item().Text($"Kilométrage: {location.Vehicule?.Kilometrage:N0} km").FontSize(9);
                        });

                        // Période et Prix
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Background(Colors.Blue.Lighten4).Padding(10).Column(col =>
                            {
                                col.Item().Text("PÉRIODE DE LOCATION").FontSize(11).Bold();
                                col.Item().PaddingTop(5).Text($"Du: {location.DateDebut:dd/MM/yyyy}").SemiBold();
                                col.Item().Text($"Au: {location.DateFin:dd/MM/yyyy}").SemiBold();
                                var duration = (location.DateFin - location.DateDebut).Days;
                                col.Item().PaddingTop(3).Text($"Durée: {duration} jour(s)").FontSize(9);
                            });

                            row.Spacing(10);

                            row.RelativeItem().Background(Colors.Green.Lighten4).Padding(10).Column(col =>
                            {
                                col.Item().Text("PRIX TOTAL").FontSize(11).Bold();
                                col.Item().PaddingTop(5).Text($"{location.PrixTotal:C2}").FontSize(16).Bold().FontColor(Colors.Green.Darken2);
                                col.Item().Text($"Statut: {location.Statut}").FontSize(9);
                            });
                        });

                        // Conditions
                        column.Item().PaddingTop(10).BorderTop(1).BorderColor(Colors.Grey.Medium).PaddingTop(10).Column(col =>
                        {
                            col.Item().Text("CONDITIONS GÉNÉRALES").FontSize(11).Bold();
                            col.Item().PaddingTop(5).Text(text =>
                            {
                                text.Span("• Le locataire s'engage à restituer le véhicule dans l'état dans lequel il l'a reçu.\n").FontSize(8);
                                text.Span("• Toute dégradation sera facturée au locataire.\n").FontSize(8);
                                text.Span("• Le véhicule doit être rendu avec le même niveau de carburant.\n").FontSize(8);
                                text.Span("• En cas de retard, des frais supplémentaires seront appliqués.").FontSize(8);
                            });
                        });

                        // Signatures
                        column.Item().PaddingTop(15).Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Signature du Client").FontSize(10).Bold();
                                col.Item().Text($"{location.Client?.Nom} {location.Client?.Prenom}").FontSize(8);
                                col.Item().PaddingTop(30).BorderTop(1).BorderColor(Colors.Black);
                                col.Item().PaddingTop(2).Text($"Date: {DateTime.Now:dd/MM/yyyy}").FontSize(8);
                            });

                            row.Spacing(40);

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Signature de l'Employé").FontSize(10).Bold();
                                if (location.Employe != null)
                                {
                                    col.Item().Text($"{location.Employe.Nom} {location.Employe.Prenom}").FontSize(8);
                                }
                                col.Item().PaddingTop(30).BorderTop(1).BorderColor(Colors.Black);
                                col.Item().PaddingTop(2).Text($"Date: {DateTime.Now:dd/MM/yyyy}").FontSize(8);
                            });
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.DefaultTextStyle(TextStyle.Default.FontSize(8).FontColor(Colors.Grey.Darken1));
                        x.Span("Gestion Location - ");
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" - ");
                        x.Span($"Généré le {DateTime.Now:dd/MM/yyyy à HH:mm}");
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}
