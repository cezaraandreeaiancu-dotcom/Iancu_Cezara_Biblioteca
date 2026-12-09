// Mcp/LibraryTools.cs
// Descrierile tool-urilor vin din Mcp/Descrieri.cs (C1, C2 sau C3).
using Biblioteca.Data;
using Biblioteca.Models;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

public record BookInfo(int Id, string Title, string? Author, string? Genre, int Year, decimal Price);

public record BookDetails(int Id, string Title, string? Author, string? Genre, int Year,
                          decimal Price, string? Description, int Orders);

[McpServerToolType]
public class LibraryTools
{
    [McpServerTool(Name = "search_books", ReadOnly = true, Destructive = false, OpenWorld = false)]
    [Description(Descrieri.SearchBooks)]
    public static async Task<List<BookInfo>> SearchBooks(
        LibraryContext db,
        [Description(Descrieri.SearchBooks_Query)] string query,
        CancellationToken ct)
    {
        var q = query.Trim();
        return await db.Book.AsNoTracking()
            .Where(b => b.Title.Contains(q)
                     || (b.Author != null && (b.Author.LastName.Contains(q) || b.Author.FirstName.Contains(q))))
            .OrderBy(b => b.Title)
            .Take(10)
            .Select(b => new BookInfo(b.ID, b.Title,
                b.Author == null ? null : b.Author.FirstName + " " + b.Author.LastName,
                b.Genre == null ? null : b.Genre.Name,
                b.Year, b.Price))
            .ToListAsync(ct);
    }

    [McpServerTool(Name = "get_book_details", ReadOnly = true, Destructive = false, OpenWorld = false)]
    [Description(Descrieri.GetBookDetails)]
    public static async Task<BookDetails?> GetBookDetails(
        LibraryContext db,
        [Description(Descrieri.GetBookDetails_BookId)] int bookId,
        CancellationToken ct)
    {
        return await db.Book.AsNoTracking()
            .Where(b => b.ID == bookId)
            .Select(b => new BookDetails(b.ID, b.Title,
                b.Author == null ? null : b.Author.FirstName + " " + b.Author.LastName,
                b.Genre == null ? null : b.Genre.Name,
                b.Year, b.Price, b.Description, b.Orders.Count()))
            .FirstOrDefaultAsync(ct);
    }

    [McpServerTool(Name = "recommend_books", ReadOnly = true, Destructive = false, OpenWorld = false)]
    [Description(Descrieri.RecommendBooks)]
    public static async Task<List<RecommendationResult>> RecommendBooks(
        RecommendationService recs,
        [Description(Descrieri.RecommendBooks_ReaderId)] int readerId,
        [Description(Descrieri.RecommendBooks_Top)] int top = 5,
        CancellationToken ct = default)
    {
        return await recs.RecommendAsync(readerId, Math.Clamp(top, 1, 10), ct);
    }

    [McpServerTool(Name = "top_books_by_price", ReadOnly = true, Destructive = false, OpenWorld = false)]
    [Description(Descrieri.TopBooksByPrice)]
    public static async Task<List<BookInfo>> TopBooksByPrice(
        LibraryContext db,
        [Description(Descrieri.TopBooksByPrice_MostExpensive)] bool mostExpensive,
        [Description(Descrieri.TopBooksByPrice_Top)] int top = 3,
        CancellationToken ct = default)
    {
        var books = db.Book.AsNoTracking();
        books = mostExpensive ? books.OrderByDescending(b => b.Price) : books.OrderBy(b => b.Price);
        return await books.Take(Math.Clamp(top, 1, 10))
            .Select(b => new BookInfo(b.ID, b.Title,
                b.Author == null ? null : b.Author.FirstName + " " + b.Author.LastName,
                b.Genre == null ? null : b.Genre.Name, b.Year, b.Price))
            .ToListAsync(ct);
    }

    [McpServerTool(Name = "books_by_author", ReadOnly = true, Destructive = false, OpenWorld = false)]
    [Description(Descrieri.BooksByAuthor)]
    public static async Task<List<BookInfo>> BooksByAuthor(
        LibraryContext db,
        [Description(Descrieri.BooksByAuthor_Author)] string author,
        CancellationToken ct = default)
    {
        var q = author.Trim();
        return await db.Book.AsNoTracking()
            .Where(b => b.Author != null && (b.Author.LastName.Contains(q) || b.Author.FirstName.Contains(q)))
            .OrderBy(b => b.Year)
            .Select(b => new BookInfo(b.ID, b.Title,
                b.Author == null ? null : b.Author.FirstName + " " + b.Author.LastName,
                b.Genre == null ? null : b.Genre.Name,
                b.Year, b.Price))
            .ToListAsync(ct);
    }
}
