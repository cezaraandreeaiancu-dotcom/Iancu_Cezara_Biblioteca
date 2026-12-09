// Mcp/YearTools.cs
// Proiect · Intrebarea 7 · implementarea: tool-ul nou, descris in acelasi stil
// ca descrierile castigatoare (vezi Mcp/Descrieri.cs).
// Am ales un tool care nu se suprapune cu search_books: evaluarea a aratat ca
// modelul alege search_books ori de cate ori intrebarea suna a "cauta carti".
using Biblioteca.Data;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

[McpServerToolType]
public class YearTools
{
    [McpServerTool(Name = "books_by_year", ReadOnly = true, Destructive = false, OpenWorld = false)]
    [Description(Descrieri.BooksByYear)]
    public static async Task<List<BookInfo>> BooksByYear(
        LibraryContext db,
        [Description(Descrieri.BooksByYear_FromYear)] int fromYear,
        [Description(Descrieri.BooksByYear_ToYear)] int toYear,
        CancellationToken ct = default)
    {
        if (fromYear > toYear) (fromYear, toYear) = (toYear, fromYear);

        return await db.Book.AsNoTracking()
            .Where(b => b.Year >= fromYear && b.Year <= toYear)
            .OrderBy(b => b.Year)
            .Take(10)
            .Select(b => new BookInfo(b.ID, b.Title,
                b.Author == null ? null : b.Author.FirstName + " " + b.Author.LastName,
                b.Genre == null ? null : b.Genre.Name,
                b.Year, b.Price))
            .ToListAsync(ct);
    }
}
