// Mcp/Descrieri.cs
// Proiect · Intrebarea 7: Cum influenteaza descrierea unui tool MCP alegerea corecta?
//
// Schimbati linia de mai jos in C1, C2 sau C3,
// apoi Build -> Rebuild Solution si reporniti Biblioteca.
#define C1

// C1 = descrierile din laborator (referinta, comuna)
// C2 = aceleasi descrieri, traduse in engleza
// C3 = descrierile C1 + reguli de delimitare ("Foloseste cand... / Nu folosi pentru...")

public static class Descrieri
{
#if C1
    public const string Config = "C1 - descrierile din laborator (referinta)";

    public const string SearchBooks =
        "Cauta carti in catalogul Bibliotecii dupa un cuvant din titlu sau din numele autorului. " +
        "Intoarce cel mult 10 carti, cu ID, titlu, autor, gen, an si pret.";
    public const string SearchBooks_Query = "Cuvantul cautat, de exemplu 'Rebreanu' sau 'Ion'.";

    public const string GetBookDetails =
        "Intoarce detaliile unei carti dupa ID: autor, gen, an, pret, descriere si numarul de comenzi. " +
        "Daca nu stii ID-ul, cauta intai cartea cu search_books.";
    public const string GetBookDetails_BookId = "ID-ul cartii din catalog.";

    public const string RecommendBooks =
        "Recomandă carti unui cititor, dupa evaluarile lui (modelul ML.NET al Bibliotecii). " +
        "Pentru un cititor fara evaluari intoarce cele mai bine evaluate carti (Fallback = true).";
    public const string RecommendBooks_ReaderId = "ID-ul cititorului (ReaderId).";
    public const string RecommendBooks_Top = "Câte recomandări (1–10). Implicit 5.";

    public const string TopBooksByPrice = "Intoarce cele mai scumpe sau cele mai ieftine carti din catalog.";
    public const string TopBooksByPrice_MostExpensive = "true = cele mai scumpe; false = cele mai ieftine.";
    public const string TopBooksByPrice_Top = "Câte cărți (1–10). Implicit 3.";

    public const string BooksByAuthor = "Intoarce toate cartile scrise de un anumit autor, cautat dupa nume sau prenume.";
    public const string BooksByAuthor_Author = "Numele sau prenumele autorului cautat, de exemplu 'Rebreanu' sau 'Liviu'.";

    // tool-ul nou (implementarea), descris in acelasi stil
    public const string BooksByYear =
        "Intoarce cartile aparute intr-un interval de ani, de exemplu intre 1900 si 1930. " +
        "Intoarce cel mult 10 carti, cu ID, titlu, autor, gen, an si pret.";
    public const string BooksByYear_FromYear = "Primul an din interval, de exemplu 1900.";
    public const string BooksByYear_ToYear = "Ultimul an din interval, de exemplu 1930.";

#elif C2
    public const string Config = "C2 - descrierile C1 traduse in engleza";

    public const string SearchBooks =
        "Searches the Library catalog for books by a word from the title or from the author's name. " +
        "Returns at most 10 books, with ID, title, author, genre, year and price.";
    public const string SearchBooks_Query = "The searched word, for example 'Rebreanu' or 'Ion'.";

    public const string GetBookDetails =
        "Returns the details of a book by ID: author, genre, year, price, description and number of orders. " +
        "If you don't know the ID, first search for the book with search_books.";
    public const string GetBookDetails_BookId = "The ID of the book in the catalog.";

    public const string RecommendBooks =
        "Recommends books to a reader, based on their ratings (the Library's ML.NET model). " +
        "For a reader without ratings it returns the best rated books (Fallback = true).";
    public const string RecommendBooks_ReaderId = "The ID of the reader (ReaderId).";
    public const string RecommendBooks_Top = "How many recommendations (1-10). Default 5.";

    public const string TopBooksByPrice = "Returns the most expensive or the cheapest books in the catalog.";
    public const string TopBooksByPrice_MostExpensive = "true = the most expensive; false = the cheapest.";
    public const string TopBooksByPrice_Top = "How many books (1-10). Default 3.";

    public const string BooksByAuthor = "Returns all the books written by a given author, searched by last name or first name.";
    public const string BooksByAuthor_Author = "The last name or first name of the author, for example 'Rebreanu' or 'Liviu'.";

    public const string BooksByYear =
        "Returns the books published in a range of years, for example between 1900 and 1930. " +
        "Returns at most 10 books, with ID, title, author, genre, year and price.";
    public const string BooksByYear_FromYear = "The first year of the range, for example 1900.";
    public const string BooksByYear_ToYear = "The last year of the range, for example 1930.";

#elif C3
    public const string Config = "C3 - descrierile C1 + reguli de delimitare";

    public const string SearchBooks =
        "Cauta carti in catalogul Bibliotecii dupa un cuvant din titlu sau din numele autorului. " +
        "Intoarce cel mult 10 carti, cu ID, titlu, autor, gen, an si pret. " +
        "Foloseste cand utilizatorul cauta carti dupa autor, titlu, gen sau subiect. " +
        "Nu folosi cand intrebarea da ID-ul unei carti (foloseste get_book_details) " +
        "sau ID-ul unui cititor (foloseste recommend_books). " +
        "Nu folosi niciun tool pentru intrebari generale care nu sunt despre catalogul Bibliotecii.";
    public const string SearchBooks_Query = "Cuvantul cautat, de exemplu 'Rebreanu' sau 'Ion'.";

    public const string GetBookDetails =
        "Intoarce detaliile unei carti dupa ID: autor, gen, an, pret, descriere si numarul de comenzi. " +
        "Daca nu stii ID-ul, cauta intai cartea cu search_books. " +
        "Foloseste cand intrebarea contine ID-ul unei carti si cere ceva despre ea (pret, an, autor, gen, descriere). " +
        "Nu folosi pentru cautari dupa autor, titlu sau gen (foloseste search_books).";
    public const string GetBookDetails_BookId = "ID-ul cartii din catalog.";

    public const string RecommendBooks =
        "Recomandă carti unui cititor, dupa evaluarile lui (modelul ML.NET al Bibliotecii). " +
        "Pentru un cititor fara evaluari intoarce cele mai bine evaluate carti (Fallback = true). " +
        "Foloseste cand utilizatorul isi da ID-ul de cititor si intreaba ce sa citeasca. " +
        "Nu folosi pentru cautari dupa autor, titlu sau gen (foloseste search_books).";
    public const string RecommendBooks_ReaderId = "ID-ul cititorului (ReaderId).";
    public const string RecommendBooks_Top = "Câte recomandări (1–10). Implicit 5.";

    public const string TopBooksByPrice =
        "Intoarce cele mai scumpe sau cele mai ieftine carti din catalog. " +
        "Foloseste cand intrebarea este despre pret (cea mai scumpa, cea mai ieftina). " +
        "Nu folosi search_books pentru preturi.";
    public const string TopBooksByPrice_MostExpensive = "true = cele mai scumpe; false = cele mai ieftine.";
    public const string TopBooksByPrice_Top = "Câte cărți (1–10). Implicit 3.";

    public const string BooksByAuthor =
        "Intoarce toate cartile scrise de un anumit autor, cautat dupa nume sau prenume. " +
        "Foloseste cand utilizatorul intreaba ce carti are un autor. " +
        "Nu folosi pentru cautari dupa titlu (foloseste search_books).";
    public const string BooksByAuthor_Author = "Numele sau prenumele autorului cautat, de exemplu 'Rebreanu' sau 'Liviu'.";

    public const string BooksByYear =
        "Intoarce cartile aparute intr-un interval de ani, de exemplu intre 1900 si 1930. " +
        "Intoarce cel mult 10 carti, cu ID, titlu, autor, gen, an si pret. " +
        "Foloseste cand utilizatorul intreaba de carti dupa anul aparitiei. " +
        "Nu folosi pentru cautari dupa autor, titlu sau gen (foloseste search_books).";
    public const string BooksByYear_FromYear = "Primul an din interval, de exemplu 1900.";
    public const string BooksByYear_ToYear = "Ultimul an din interval, de exemplu 1930.";
#endif
}
