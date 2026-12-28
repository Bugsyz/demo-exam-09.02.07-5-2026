using System.IO;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace MolkombinatPolesieValidator.Services;

public class TestCaseDocument
{
    private readonly string _path = Path.Combine(AppContext.BaseDirectory, "Documents", "ТестКейс.docx");

    public void WriteResults(bool firstPassed, bool secondPassed)
    {
        using var document = WordprocessingDocument.Open(_path, true);
        Body body = document.MainDocumentPart!.Document!.Body!;
        SetBookmarkText(body, "СпецСимвол1", firstPassed);
        SetBookmarkText(body, "СпецСимвол2", secondPassed);
    }

    private static void SetBookmarkText(Body body, string bookmarkName, bool isPassed)
    {
        BookmarkStart bookmark = body.Descendants<BookmarkStart>().First(b => b.Name == bookmarkName);

        // убираем прошлый результат
        bookmark.Parent!.RemoveAllChildren<Run>();

        var properties = new RunProperties(
            new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" },
            new FontSize { Val = "24" });
        var text = new Text(isPassed ? "Успешно" : "Не успешно");
        bookmark.InsertAfterSelf(new Run(properties, text));
    }
}
