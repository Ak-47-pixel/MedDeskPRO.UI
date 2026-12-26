using MedDeskPRO.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    internal sealed class FactureGlobalePrintRenderer
    {
        private const string LogoPath = @"C:\\Users\\Akram\\Desktop\\MedDesk Solutions Software\\PearlHaven Graphics\\PearlHaven dental logo WaterMark Blue.png";

        private readonly PrintDocument printDocument;
        private readonly PrintPreviewDialog printPreviewDialog;

        private FactureGlobaleDetailDto factureToPrint;
        private string patientDisplayText;

        private string hospitalName;
        private string hospitalAddress;
        private string hospitalPhone;
        private string hospitalEmail;
        private Image hospitalLogo;

        private int currentActeIndex;
        private int currentPageNumber;

        public FactureGlobalePrintRenderer()
        {
            printDocument = new PrintDocument();
            printDocument.DocumentName = "Facture globale médicale";
            printDocument.BeginPrint += PrintDocument_BeginPrint;
            printDocument.PrintPage += PrintDocument_PrintPage;

            printPreviewDialog = new PrintPreviewDialog
            {
                Document = printDocument,
                WindowState = FormWindowState.Maximized,
                ShowIcon = false
            };

            hospitalName = "PearlHeaven";
            hospitalAddress = "Adresse : Alger, Algérie";
            hospitalPhone = "Téléphone : 05 55 55 55 55";
            hospitalEmail = "Email : contact@pearlheaven.dz";

            hospitalLogo = ChargerLogoDepuisPath(LogoPath);
        }

        private static Image ChargerLogoDepuisPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            if (!File.Exists(path))
                return null;

            return Image.FromFile(path);
        }

        public void ShowPreview(
            IWin32Window owner,
            FactureGlobaleDetailDto facture,
            string patientInfo)
        {
            if (facture == null)
                throw new ArgumentNullException(nameof(facture));

            factureToPrint = facture;
            patientDisplayText = NettoyerInfosPatient(patientInfo);

            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog(owner);
        }

        public void ShowPreview(
            IWin32Window owner,
            FactureGlobaleDetailDto facture,
            string patientInfo,
            string hospitalDisplayName,
            Image logo)
        {
            if (facture == null)
                throw new ArgumentNullException(nameof(facture));

            factureToPrint = facture;
            patientDisplayText = NettoyerInfosPatient(patientInfo);

            if (!string.IsNullOrWhiteSpace(hospitalDisplayName))
                hospitalName = hospitalDisplayName.Trim();

            if (logo != null)
                hospitalLogo = logo;

            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog(owner);
        }

        private void PrintDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            currentActeIndex = 0;
            currentPageNumber = 1;
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (factureToPrint == null)
            {
                e.HasMorePages = false;
                return;
            }

            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int right = e.MarginBounds.Right;
            int bottom = e.MarginBounds.Bottom;
            int width = e.MarginBounds.Width;

            using (Font hospitalFont = new Font("Segoe UI", 16f, FontStyle.Bold))
            using (Font infoFont = new Font("Segoe UI", 9f, FontStyle.Regular))
            using (Font titleFont = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (Font sectionFont = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font textFont = new Font("Segoe UI", 9f, FontStyle.Regular))
            using (Font boldFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (Pen pen = new Pen(Color.Black, 0.5f))
            using (Pen lightPen = new Pen(Color.Gray, 0.3f))
            {
                float y = top;

                y = DrawHeader(e.Graphics, left, y, width, hospitalFont, infoFont, titleFont, pen);

                float textLine = textFont.GetHeight(e.Graphics) + 3f;

                y = DrawPatientAndFactureSummary(e.Graphics, left, right, y, textFont, boldFont, pen, textLine);

                y += 12f;
                e.Graphics.DrawString("Détail des actes rattachés", sectionFont, Brushes.Black, left, y);
                y += sectionFont.GetHeight(e.Graphics) + 6f;

                float colDate = 80f;
                float colType = 260f;
                float colMedecin = 190f;
                float colCout = 80f;
                float colPaye = 80f;

                const float sectionPaddingX = 14f;
                const float sectionPaddingY = 4f;
                const float cellPaddingLeft = 10f;

                float actsBoxLeft = left - sectionPaddingX;
                float actsBoxWidth = (right - left) + (sectionPaddingX * 2);
                float actsBoxTop = y - sectionPaddingY;

                RectangleF headerRect = new RectangleF(
                    actsBoxLeft,
                    y,
                    actsBoxWidth,
                    textLine + 6f);

                using (Brush headerBack = new SolidBrush(Color.FromArgb(230, 230, 230)))
                {
                    e.Graphics.FillRectangle(headerBack, headerRect);
                }

                e.Graphics.DrawRectangle(lightPen, headerRect.X, headerRect.Y, headerRect.Width, headerRect.Height);

                float headerY = y + 3f;
                float x = actsBoxLeft + cellPaddingLeft;

                e.Graphics.DrawString("Date", boldFont, Brushes.Black, x, headerY);
                x += colDate;

                e.Graphics.DrawString("Type de soins", boldFont, Brushes.Black, x, headerY);
                x += colType;

                e.Graphics.DrawString("Médecin", boldFont, Brushes.Black, x, headerY);
                x += colMedecin;

                e.Graphics.DrawString("Coût", boldFont, Brushes.Black, x, headerY);
                x += colCout;

                e.Graphics.DrawString("Payé", boldFont, Brushes.Black, x, headerY);
                x += colPaye;

                e.Graphics.DrawString("Reste", boldFont, Brushes.Black, x, headerY);

                y = headerRect.Bottom;

                int actesCount = factureToPrint.Actes?.Count ?? 0;
                bool isAlternate = false;

                while (currentActeIndex < actesCount)
                {
                    var acte = factureToPrint.Actes[currentActeIndex];
                    float rowHeight = textLine + 4f;

                    if (y + rowHeight > bottom - 40)
                    {
                        float actsBoxBottom = y + sectionPaddingY;
                        RectangleF actsBox = new RectangleF(
                            actsBoxLeft,
                            actsBoxTop,
                            actsBoxWidth,
                            actsBoxBottom - actsBoxTop);

                        e.Graphics.DrawRectangle(lightPen, actsBox.X, actsBox.Y, actsBox.Width, actsBox.Height);

                        DrawPageNumber(e.Graphics, textFont, right, bottom, currentPageNumber);
                        currentPageNumber++;
                        e.HasMorePages = true;
                        return;
                    }

                    RectangleF rowRect = new RectangleF(
                        actsBoxLeft,
                        y,
                        actsBoxWidth,
                        rowHeight);

                    if (isAlternate)
                    {
                        using (Brush altBack = new SolidBrush(Color.FromArgb(245, 245, 245)))
                        {
                            e.Graphics.FillRectangle(altBack, rowRect);
                        }
                    }

                    x = actsBoxLeft + cellPaddingLeft;
                    float rowTextY = y + 2f;

                    e.Graphics.DrawString(acte.DateActe.ToString("dd/MM/yyyy"), textFont, Brushes.Black, x, rowTextY);
                    x += colDate;

                    e.Graphics.DrawString(Truncate(acte.TypedeSoins, 40), textFont, Brushes.Black, x, rowTextY);
                    x += colType;

                    e.Graphics.DrawString(Truncate(acte.MedecinNom, 26), textFont, Brushes.Black, x, rowTextY);
                    x += colMedecin;

                    e.Graphics.DrawString(acte.CoutActe.ToString("N2"), textFont, Brushes.Black, x, rowTextY);
                    x += colCout;

                    e.Graphics.DrawString(acte.TotalPaye.ToString("N2"), textFont, Brushes.Black, x, rowTextY);
                    x += colPaye;

                    e.Graphics.DrawString(acte.Reste.ToString("N2"), textFont, Brushes.Black, x, rowTextY);

                    e.Graphics.DrawLine(lightPen, rowRect.Left, rowRect.Bottom, rowRect.Right, rowRect.Bottom);

                    y += rowHeight;
                    currentActeIndex++;
                    isAlternate = !isAlternate;
                }

                float finalActsBoxBottom = y + sectionPaddingY;
                RectangleF finalActsBox = new RectangleF(
                    actsBoxLeft,
                    actsBoxTop,
                    actsBoxWidth,
                    finalActsBoxBottom - actsBoxTop);

                e.Graphics.DrawRectangle(lightPen, finalActsBox.X, finalActsBox.Y, finalActsBox.Width, finalActsBox.Height);

                DrawPageNumber(e.Graphics, textFont, right, bottom, currentPageNumber);
                e.Graphics.DrawLine(lightPen, left, bottom - 18, right, bottom - 18);
                e.Graphics.DrawString("Généré par MedDeskPRO", infoFont, Brushes.Gray, left, bottom - 16);

                e.HasMorePages = false;
            }
        }

        private float DrawHeader(
            Graphics graphics,
            int left,
            float top,
            int width,
            Font hospitalFont,
            Font infoFont,
            Font titleFont,
            Pen pen)
        {
            float y = top;

            Rectangle logoBounds = new Rectangle(left, (int)y, 110, 110);

            if (hospitalLogo != null)
                DrawLogo(graphics, hospitalLogo, logoBounds);

            float textLeft = hospitalLogo != null ? logoBounds.Right + 12f : left;

            graphics.DrawString(
                string.IsNullOrWhiteSpace(hospitalName) ? "Nom de l'hôpital" : hospitalName,
                hospitalFont,
                Brushes.Black,
                textLeft,
                y);

            float infoLineHeight = infoFont.GetHeight(graphics) + 1f;
            float infoY = y + hospitalFont.GetHeight(graphics) + 4f;

            if (!string.IsNullOrWhiteSpace(hospitalAddress))
            {
                graphics.DrawString(hospitalAddress, infoFont, Brushes.Black, textLeft, infoY);
                infoY += infoLineHeight;
            }

            if (!string.IsNullOrWhiteSpace(hospitalPhone))
            {
                graphics.DrawString(hospitalPhone, infoFont, Brushes.Black, textLeft, infoY);
                infoY += infoLineHeight;
            }

            if (!string.IsNullOrWhiteSpace(hospitalEmail))
            {
                graphics.DrawString(hospitalEmail, infoFont, Brushes.Black, textLeft, infoY);
                infoY += infoLineHeight;
            }

            string titre = "Facture globale";
            SizeF titreSize = graphics.MeasureString(titre, titleFont);
            float titreX = left + width - titreSize.Width;
            float titreY = y + 15f;

            graphics.DrawString(titre, titleFont, Brushes.Black, titreX, titreY);

            float bottomHeader = Math.Max(logoBounds.Bottom, infoY);
            bottomHeader = Math.Max(bottomHeader, titreY + titreSize.Height);
            bottomHeader += 8f;

            graphics.DrawLine(pen, left, bottomHeader, left + width, bottomHeader);
            bottomHeader += 10f;

            return bottomHeader;
        }

        private float DrawPatientAndFactureSummary(
            Graphics graphics,
            int left,
            int right,
            float top,
            Font textFont,
            Font boldFont,
            Pen borderPen,
            float textLineHeight)
        {
            float y = top;
            float boxPadding = 6f;
            float boxWidth = right - left;
            float boxHeight = (textLineHeight * 5) + (boxPadding * 2);

            RectangleF box = new RectangleF(left, y, boxWidth, boxHeight);

            using (Brush backBrush = new SolidBrush(Color.FromArgb(245, 245, 245)))
            {
                graphics.FillRectangle(backBrush, box);
            }

            graphics.DrawRectangle(borderPen, box.X, box.Y, box.Width, box.Height);

            float contentX = left + boxPadding;
            float contentY = y + boxPadding;

            graphics.DrawString("Patient :", boldFont, Brushes.Black, contentX, contentY);
            float labelWidth = graphics.MeasureString("Patient :", boldFont).Width + 4f;
            graphics.DrawString(patientDisplayText, textFont, Brushes.Black, contentX + labelWidth, contentY);
            contentY += textLineHeight;

            graphics.DrawString("Libellé :", boldFont, Brushes.Black, contentX, contentY);
            labelWidth = graphics.MeasureString("Libellé :", boldFont).Width + 4f;
            graphics.DrawString(factureToPrint.Libelle ?? "-", textFont, Brushes.Black, contentX + labelWidth, contentY);
            contentY += textLineHeight;

            graphics.DrawString("Date de création :", boldFont, Brushes.Black, contentX, contentY);
            labelWidth = graphics.MeasureString("Date de création :", boldFont).Width + 4f;
            graphics.DrawString(DateTime.Now.ToString("dd/MM/yyyy HH:mm"), textFont, Brushes.Black, contentX + labelWidth, contentY);
            contentY += textLineHeight;

            float rightColX = left + boxWidth / 2f;

            graphics.DrawString("Total coût :", boldFont, Brushes.Black, rightColX, y + boxPadding);
            graphics.DrawString(factureToPrint.TotalCout.ToString("N2"), textFont, Brushes.Black, rightColX + 90f, y + boxPadding);

            graphics.DrawString("Total payé :", boldFont, Brushes.Black, rightColX, y + boxPadding + textLineHeight);
            graphics.DrawString(factureToPrint.TotalPayer.ToString("N2"), textFont, Brushes.Black, rightColX + 90f, y + boxPadding + textLineHeight);

            graphics.DrawString("Reste à payer :", boldFont, Brushes.Black, rightColX, y + boxPadding + (2 * textLineHeight));
            graphics.DrawString(factureToPrint.TotalReste.ToString("N2"), textFont, Brushes.Black, rightColX + 90f, y + boxPadding + (2 * textLineHeight));

            return box.Bottom + 5f;
        }

        private static void DrawLogo(Graphics graphics, Image logo, Rectangle bounds)
        {
            if (graphics == null || logo == null)
                return;

            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = SmoothingMode.HighQuality;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle target = CalculateImageBounds(logo.Size, bounds);
            graphics.DrawImage(logo, target);
        }

        private static Rectangle CalculateImageBounds(Size imageSize, Rectangle bounds)
        {
            if (imageSize.Width <= 0 || imageSize.Height <= 0)
                return bounds;

            float ratioX = (float)bounds.Width / imageSize.Width;
            float ratioY = (float)bounds.Height / imageSize.Height;
            float ratio = Math.Min(ratioX, ratioY);

            int drawWidth = (int)(imageSize.Width * ratio);
            int drawHeight = (int)(imageSize.Height * ratio);

            int drawX = bounds.X + ((bounds.Width - drawWidth) / 2);
            int drawY = bounds.Y + ((bounds.Height - drawHeight) / 2);

            return new Rectangle(drawX, drawY, drawWidth, drawHeight);
        }

        private static void DrawPageNumber(Graphics graphics, Font font, int right, int bottom, int pageNumber)
        {
            string pageText = "Page " + pageNumber;
            SizeF size = graphics.MeasureString(pageText, font);
            graphics.DrawString(pageText, font, Brushes.Black, right - size.Width, bottom + 8);
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Trim();
            if (value.Length <= maxLength)
                return value;

            return value.Substring(0, maxLength - 3) + "...";
        }

        private static string NettoyerInfosPatient(string patientInfo)
        {
            if (string.IsNullOrWhiteSpace(patientInfo))
                return string.Empty;

            string value = patientInfo.Trim();

            int premierTiret = value.IndexOf(" - ", StringComparison.Ordinal);
            if (premierTiret >= 0)
            {
                value = value.Substring(premierTiret + 3).Trim();
            }

            int indexCin = value.IndexOf(" - CIN", StringComparison.OrdinalIgnoreCase);
            if (indexCin >= 0)
            {
                value = value.Substring(0, indexCin).Trim();
            }

            return value;
        }
    }
}
