using iText.Commons.Actions;
using iText.Kernel.Pdf.Event;
using iText.Layout;

namespace Agenda.Infrastructure.Context.Reports.Agenda.Pdf;

internal class HeaderFooterEventHandler(Document? document = null) : AbstractPdfDocumentEventHandler, IEventHandler
{
    private readonly Document? _document = document;
    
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
                if (pageNumber > 1 && _document != null)
                {
                    _document.SetTopMargin(
                        PdfDocumentConfigurator.HeaderHeight +
                        PdfDocumentConfigurator.HeaderTopOffset +
                        PdfDocumentConfigurator.HeaderReservedPadding + 40
                    );
                }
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
