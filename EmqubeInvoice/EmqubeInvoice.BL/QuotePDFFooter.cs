using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace EmqubeInvoice.BL
{
    class QuotePDFFooter : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document document)

        {
            var bodyFont = FontFactory.GetFont("Arial", 9, Font.NORMAL);
            base.OnEndPage(writer, document);
            PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            tabFot.TotalWidth = 500f;
            string text = "The information contained in this quote cannot be altered after its generation and accurately reflects the data recorded in our accounting system.The print version may be treated as the original";
            PdfPCell cell = new PdfPCell(new Phrase(text, bodyFont));

            //PdfPTable FooterTable = new PdfPTable(1);
            //FooterTable.HorizontalAlignment = 0;
            //FooterTable.WidthPercentage = 100;
            //FooterTable.SetWidths(new float[] { 10 });
            //InvoiceService.addCell(FooterTable, "This is a computer generated invoice and does not need a signature or seal. The information contained in this invoice cannot be altered after its generation and  accurately reflects the data recorded in our accounting system. The print version may be treated as the original", iTextSharp.text.Font.NORMAL, Rectangle.NO_BORDER, 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

            cell.Border = Rectangle.NO_BORDER;
            cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            tabFot.AddCell(cell);

            tabFot.WriteSelectedRows(0, -1, 50, document.Bottom, writer.DirectContent);
        }
    }
}
