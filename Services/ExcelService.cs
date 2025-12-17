using OfficeOpenXml;
using gestionlocation.Models;

namespace gestionlocation.Services
{
    public class ExcelService
    {
        public ExcelService()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public byte[] ExportLocationsToExcel(List<Location> locations)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Locations");

            // Headers
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Client";
            worksheet.Cells[1, 3].Value = "Véhicule";
            worksheet.Cells[1, 4].Value = "Date Début";
            worksheet.Cells[1, 5].Value = "Date Fin";
            worksheet.Cells[1, 6].Value = "Statut";
            worksheet.Cells[1, 7].Value = "Prix Total";
            worksheet.Cells[1, 8].Value = "Employé";
            worksheet.Cells[1, 9].Value = "Créé Le";

            // Style headers
            using (var range = worksheet.Cells[1, 1, 1, 9])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
            }

            // Data
            int row = 2;
            foreach (var location in locations)
            {
                worksheet.Cells[row, 1].Value = location.Id;
                worksheet.Cells[row, 2].Value = $"{location.Client?.Nom} {location.Client?.Prenom}";
                worksheet.Cells[row, 3].Value = $"{location.Vehicule?.Marque} {location.Vehicule?.Modele}";
                worksheet.Cells[row, 4].Value = location.DateDebut.ToString("dd/MM/yyyy");
                worksheet.Cells[row, 5].Value = location.DateFin.ToString("dd/MM/yyyy");
                worksheet.Cells[row, 6].Value = location.Statut;
                worksheet.Cells[row, 7].Value = location.PrixTotal;
                worksheet.Cells[row, 8].Value = $"{location.Employe?.Nom} {location.Employe?.Prenom}";
                worksheet.Cells[row, 9].Value = location.CreeLe.ToString("dd/MM/yyyy HH:mm");
                row++;
            }

            // Auto-fit columns
            worksheet.Cells.AutoFitColumns();

            return package.GetAsByteArray();
        }

        public byte[] ExportClientsToExcel(List<Client> clients)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Clients");

            // Headers
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Nom";
            worksheet.Cells[1, 3].Value = "Prénom";
            worksheet.Cells[1, 4].Value = "Email";
            worksheet.Cells[1, 5].Value = "Téléphone";
            worksheet.Cells[1, 6].Value = "Adresse";

            // Style headers
            using (var range = worksheet.Cells[1, 1, 1, 6])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);
            }

            // Data
            int row = 2;
            foreach (var client in clients)
            {
                worksheet.Cells[row, 1].Value = client.Id;
                worksheet.Cells[row, 2].Value = client.Nom;
                worksheet.Cells[row, 3].Value = client.Prenom;
                worksheet.Cells[row, 4].Value = client.Email;
                worksheet.Cells[row, 5].Value = client.Telephone;
                worksheet.Cells[row, 6].Value = client.Adresse;
                row++;
            }

            // Auto-fit columns
            worksheet.Cells.AutoFitColumns();

            return package.GetAsByteArray();
        }

        public byte[] ExportVehiculesToExcel(List<Vehicule> vehicules)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Véhicules");

            // Headers
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Immatriculation";
            worksheet.Cells[1, 3].Value = "Marque";
            worksheet.Cells[1, 4].Value = "Modèle";
            worksheet.Cells[1, 5].Value = "Année";
            worksheet.Cells[1, 6].Value = "Kilométrage";
            worksheet.Cells[1, 7].Value = "Disponible";
            worksheet.Cells[1, 8].Value = "Type";
            worksheet.Cells[1, 9].Value = "Tarif Journalier";

            // Style headers
            using (var range = worksheet.Cells[1, 1, 1, 9])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightCoral);
            }

            // Data
            int row = 2;
            foreach (var vehicule in vehicules)
            {
                worksheet.Cells[row, 1].Value = vehicule.Id;
                worksheet.Cells[row, 2].Value = vehicule.Immatriculation;
                worksheet.Cells[row, 3].Value = vehicule.Marque;
                worksheet.Cells[row, 4].Value = vehicule.Modele;
                worksheet.Cells[row, 5].Value = vehicule.Annee;
                worksheet.Cells[row, 6].Value = vehicule.Kilometrage;
                worksheet.Cells[row, 7].Value = vehicule.Disponible ? "Oui" : "Non";
                worksheet.Cells[row, 8].Value = vehicule.TypeVehicule?.Nom;
                worksheet.Cells[row, 9].Value = vehicule.Tarif?.PrixJournalier;
                row++;
            }

            // Auto-fit columns
            worksheet.Cells.AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
