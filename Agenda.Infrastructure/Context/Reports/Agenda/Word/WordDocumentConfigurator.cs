using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Agenda.Infrastructure.Context.Reports.Agenda.Word;

public class WordDocumentConfigurator
{
    public static void SetPageMargins(Body body,
        int topTwips = WordStyles.DefaultTopMargin,
        int rightTwips = WordStyles.NarrowSideMargin,
        int bottomTwips = WordStyles.DefaultBottomMargin,
        int leftTwips = WordStyles.NarrowSideMargin)
    {
        var sectPr = body.Elements<SectionProperties>().FirstOrDefault();
        if (sectPr == null)
        {
            sectPr = new SectionProperties();
            body.Append(sectPr);
        }

        sectPr.RemoveAllChildren<PageMargin>();

        var pageMargin = new PageMargin
        {
            Top = new Int32Value(topTwips),
            Bottom = new Int32Value(bottomTwips),
            Left = new UInt32Value((uint)leftTwips),
            Right = new UInt32Value((uint)rightTwips),
            Header = new UInt32Value(720U),
            Footer = new UInt32Value(720U),
            Gutter = new UInt32Value(0U)
        };

        sectPr.Append(pageMargin);
    }

    public static void AddTitle(Body body, string title)
    {
        var titleParagraph = new Paragraph();
        var titleRun = new Run();
        var titleText = new Text(title);

        titleRun.Append(WordStyles.CreateTitleRunProperties());
        titleRun.Append(titleText);

        titleParagraph.Append(WordStyles.CreateTitleParagraphProperties());
        titleParagraph.Append(titleRun);
        body.AppendChild(titleParagraph);
    }
}
