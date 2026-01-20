using iText.Commons.Actions;
using iText.Kernel.Pdf.Event;

namespace Agenda.Infrastructure.Context.Reports.Pdf;

internal class HeaderFooterEventHandler : AbstractPdfDocumentEventHandler, IEventHandler
{
    public new void OnEvent(IEvent @event)
    {
        if (@event is PdfDocumentEvent docEvent)
        {
            var pdf = docEvent.GetDocument();
            var page = docEvent.GetPage();
            if (page != null)
            {
                var pageNumber = pdf.GetPageNumber(page);
                var totalPages = pdf.GetNumberOfPages();
                PdfHeaderFooterBuilder.AddImages(pdf, page);
                PdfHeaderFooterBuilder.AddLeyenda(pdf, page);
                PdfHeaderFooterBuilder.AddFooter(pdf, page, pageNumber, totalPages);
            }
        }
    }

    protected override void OnAcceptedEvent(AbstractPdfDocumentEvent @event)
    {
        throw new NotImplementedException();
    }
}
