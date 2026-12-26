using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;

namespace MedDeskPRO.UI
{
    public sealed class OrdonnancePrintService : IOrdonnancePrintService
    {
        private const int A5WidthHundredths = 583;
        private const int A5HeightHundredths = 827;

        private const int MarginLeft = 40;
        private const int MarginRight = 40;
        private const int MarginTop = 40;
        private const int MarginBottom = 40;

        private const float HeaderBlockHeight = 118f;
        private const float FooterBlockHeight = 96f;

        private const float HeaderBottomSpacing = 12f;
        private const float SectionSpacing = 10f;
        private const float MetaLineSpacing = 18f;
        private const float SeparatorSpacing = 12f;
        private const float LogoGap = 12f;

        private const float MaxLogoWidth = 72f;
        private const float MaxLogoHeight = 64f;

        private const float MinimumHeaderTextWidth = 100f;

        public PrintDocument CreatePrintDocument(OrdonnanceApercuDto apercu)
        {
            if (apercu == null)
                throw new ArgumentNullException(nameof(apercu));

            var document = new PrintDocument();
            Image logoImage = null;
            bool resourcesReleased = false;

            try
            {
                document.DocumentName = string.Format("Ordonnance_{0}", apercu.OrdonnanceId);
                ConfigurerPapierA5(document);

                logoImage = ChargerLogo(apercu.LogoPath);

                document.PrintPage += (sender, e) =>
                {
                    PrintDocPrintPage(e, apercu, logoImage);
                };

                document.EndPrint += (sender, e) =>
                {
                    LibererRessources(ref logoImage, ref resourcesReleased);
                };

                return document;
            }
            catch
            {
                LibererRessources(ref logoImage, ref resourcesReleased);
                document.Dispose();
                throw;
            }
        }

        private static void ConfigurerPapierA5(PrintDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            foreach (PaperSize paper in document.PrinterSettings.PaperSizes)
            {
                if (paper.Kind == PaperKind.A5 ||
                    string.Equals(paper.PaperName, "A5", StringComparison.OrdinalIgnoreCase))
                {
                    document.DefaultPageSettings.PaperSize = paper;
                    document.DefaultPageSettings.Margins = new Margins(MarginLeft, MarginRight, MarginTop, MarginBottom);
                    document.DefaultPageSettings.Landscape = false;
                    return;
                }
            }

            document.DefaultPageSettings.PaperSize = new PaperSize("A5", A5WidthHundredths, A5HeightHundredths);
            document.DefaultPageSettings.Margins = new Margins(MarginLeft, MarginRight, MarginTop, MarginBottom);
            document.DefaultPageSettings.Landscape = false;
        }

        private static Image ChargerLogo(string logoPath)
        {
            if (string.IsNullOrWhiteSpace(logoPath))
                return null;

            try
            {
                var path = logoPath.Trim();
                if (!File.Exists(path))
                    return null;

                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var temp = Image.FromStream(fs))
                {
                    return new Bitmap(temp);
                }
            }
            catch
            {
                return null;
            }
        }

        private static void LibererRessources(ref Image logoImage, ref bool resourcesReleased)
        {
            if (resourcesReleased)
                return;

            if (logoImage != null)
            {
                logoImage.Dispose();
                logoImage = null;
            }

            resourcesReleased = true;
        }

        private static void PrintDocPrintPage(PrintPageEventArgs e, OrdonnanceApercuDto apercu, Image logoImage)
        {
            Graphics g = e.Graphics;
            Rectangle margin = e.MarginBounds;

            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float left = margin.Left;
            float top = margin.Top;
            float right = margin.Right;
            float bottom = margin.Bottom;
            float width = margin.Width;
            float y = top;

            using (Font titleFont = new Font("Segoe UI", 13.5f, FontStyle.Bold))
            using (Font headerFont = new Font("Segoe UI", 8.6f, FontStyle.Regular))
            using (Font bodyFont = new Font("Segoe UI", 9.4f, FontStyle.Regular))
            using (Font bodyBoldFont = new Font("Segoe UI", 9.4f, FontStyle.Bold))
            using (Font footerFont = new Font("Segoe UI", 7.9f, FontStyle.Italic))
            using (Pen linePen = new Pen(Color.FromArgb(150, 150, 150), 0.7f))
            using (SolidBrush blackBrush = new SolidBrush(Color.Black))
            using (SolidBrush grayBrush = new SolidBrush(Color.DimGray))
            {
                float logoWidth = 0f;
                float logoHeight = 0f;
                float logoX = right;
                float logoY = y + 4f;

                if (logoImage != null && logoImage.Width > 0 && logoImage.Height > 0)
                {
                    float ratioX = MaxLogoWidth / logoImage.Width;
                    float ratioY = MaxLogoHeight / logoImage.Height;
                    float ratio = Math.Min(ratioX, ratioY);

                    logoWidth = logoImage.Width * ratio;
                    logoHeight = logoImage.Height * ratio;

                    logoX = right - logoWidth;
                    g.DrawImage(logoImage, logoX, logoY, logoWidth, logoHeight);
                }

                float headerRightLimit = logoWidth > 0f ? logoX - LogoGap : right;
                float headerTextWidth = Math.Max(MinimumHeaderTextWidth, headerRightLimit - left);

                if (!string.IsNullOrWhiteSpace(apercu.TexteEntete))
                {
                    RectangleF enteteRect = new RectangleF(
                        left,
                        y,
                        headerTextWidth,
                        HeaderBlockHeight - 8f);

                    using (StringFormat enteteFormat = new StringFormat())
                    {
                        enteteFormat.Alignment = StringAlignment.Near;
                        enteteFormat.LineAlignment = StringAlignment.Near;
                        enteteFormat.Trimming = StringTrimming.Word;
                        enteteFormat.FormatFlags = StringFormatFlags.LineLimit;

                        g.DrawString(apercu.TexteEntete.Trim(), headerFont, blackBrush, enteteRect, enteteFormat);
                    }
                }

                y += HeaderBlockHeight;
                g.DrawLine(linePen, left, y, right, y);
                y += HeaderBottomSpacing;

                const string titre = "ORDONNANCE";
                SizeF titreSize = g.MeasureString(titre, titleFont);
                float titreX = left + (width - titreSize.Width) / 2f;
                g.DrawString(titre, titleFont, blackBrush, titreX, y);
                y += titreSize.Height + SectionSpacing;

                g.DrawString("Date : " + apercu.DateCreation.ToString("dd/MM/yyyy"), bodyBoldFont, blackBrush, left, y);
                y += MetaLineSpacing;

                g.DrawString("Patient : " + (apercu.PatientNom ?? string.Empty), bodyBoldFont, blackBrush, left, y);
                y += MetaLineSpacing;

                if (!string.IsNullOrWhiteSpace(apercu.PatientCin))
                {
                    g.DrawString("CIN : " + apercu.PatientCin.Trim(), bodyBoldFont, blackBrush, left, y);
                    y += MetaLineSpacing;
                }

                g.DrawLine(linePen, left, y, right, y);
                y += SeparatorSpacing;

                string texteCorps = !string.IsNullOrWhiteSpace(apercu.TexteCorps)
                    ? apercu.TexteCorps.Trim()
                    : (apercu.TexteImprimable ?? string.Empty).Trim();

                RectangleF corpsRect = new RectangleF(
                    left,
                    y,
                    width,
                    Math.Max(45f, bottom - y - FooterBlockHeight));

                using (StringFormat corpsFormat = new StringFormat())
                {
                    corpsFormat.Alignment = StringAlignment.Near;
                    corpsFormat.LineAlignment = StringAlignment.Near;
                    corpsFormat.Trimming = StringTrimming.Word;
                    g.DrawString(texteCorps, bodyFont, blackBrush, corpsRect, corpsFormat);
                }

                float footerLineY = bottom - FooterBlockHeight + 8f;
                g.DrawLine(linePen, left, footerLineY, right, footerLineY);

                float piedTop = footerLineY + 8f;
                if (!string.IsNullOrWhiteSpace(apercu.TextePied))
                {
                    RectangleF piedRect = new RectangleF(
                        left,
                        piedTop,
                        width,
                        FooterBlockHeight - 24f);

                    using (StringFormat piedFormat = new StringFormat())
                    {
                        piedFormat.Alignment = StringAlignment.Near;
                        piedFormat.LineAlignment = StringAlignment.Near;
                        piedFormat.Trimming = StringTrimming.Word;
                        piedFormat.FormatFlags = StringFormatFlags.LineLimit;

                        g.DrawString(apercu.TextePied.Trim(), footerFont, grayBrush, piedRect, piedFormat);
                    }
                }

                g.DrawString("Généré par MedDeskPRO", footerFont, grayBrush, left, bottom + 3f);
            }

            e.HasMorePages = false;
        }
    }
}