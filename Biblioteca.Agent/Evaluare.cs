// Biblioteca.Agent/Evaluare.cs
// Proiect · Intrebarea 7: Cum influenteaza descrierea unui tool MCP alegerea corecta?
// Masura: % alegeri corecte = la cate intrebari din eval_tools.json
// modelul alege ca PRIM tool pe cel asteptat.
//
// Modelul NU executa tool-urile aici: ne intereseaza doar ce tool alege.
// Temperature = 0, ca rezultatele sa fie cat mai stabile intre rulari.
using System.ClientModel;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI;

public static class Evaluare
{
    const string FisierEval = "eval_tools.json";

    // Acelasi prompt de sistem ca in modul Agent (optiunea 2).
    const string PromptSistem =
        "Ești asistentul Bibliotecii FSEGA. Răspunzi în limba română. " +
        "Pentru orice informație despre cărți, cititori sau recomandări folosește tool-urile. " +
        "Nu inventa titluri, prețuri sau autori: dacă tool-urile nu întorc informația, spune că nu o ai.";

    // Numele posibile ale campurilor din eval_tools.json (se ignora literele mari/mici).
    static readonly string[] CampuriIntrebare = ["question", "intrebare", "întrebare", "query", "prompt", "text", "q"];
    static readonly string[] CampuriTool = ["expected_tool", "expectedTool", "expected", "tool", "tool_corect",
                                            "toolCorect", "correct_tool", "correctTool", "expected_tools", "tools"];

    const string Niciunul = "niciunul";
    static bool EsteNiciunul(string t) =>
        t.Trim().ToLowerInvariant() is "niciunul" or "niciun" or "none" or "null" or "-" or "";

    record Caz(string Intrebare, List<string> ToolAsteptat);

    public static async Task RunAsync(IList<McpClientTool> tools, string ollamaEndpoint, string model)
    {
        if (!File.Exists(FisierEval))
        {
            Console.WriteLine($"Nu gasesc {FisierEval} langa executabil ({AppContext.BaseDirectory}).");
            Console.WriteLine("Puneti-l in proiectul Biblioteca.Agent, cu Copy to Output Directory = Copy if newer.");
            return;
        }

        var cazuri = Citeste(FisierEval);

        // Tool-urile despre care intreaba eval_tools.json (search_books, get_book_details, recommend_books).
        var dinEval = cazuri.SelectMany(c => c.ToolAsteptat).Where(t => t != Niciunul).ToHashSet();

        Console.Write("Configuratia (de ex. C1, C2, C3): ");
        var config = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(config)) config = "C?";

        Console.Write($"Tool-uri oferite modelului: 1 = doar cele din {FisierEval} ({dinEval.Count}), " +
                      $"2 = toate de pe server ({tools.Count}) (Enter = 1): ");
        if (Console.ReadLine()?.Trim() != "2")
            tools = tools.Where(t => dinEval.Contains(t.Name)).ToList();
        var disponibile = tools.Select(t => t.Name).ToHashSet();

        IChatClient chat = new OpenAIClient(new ApiKeyCredential("ollama"),
                                            new OpenAIClientOptions { Endpoint = new Uri(ollamaEndpoint) })
            .GetChatClient(model)
            .AsIChatClient();   // fara UseFunctionInvocation: doar vedem ce tool alege modelul

        var optiuni = new ChatOptions { Tools = [.. tools], Temperature = 0f };

        Console.WriteLine($"\nModel: {model} · tool-uri: {string.Join(", ", disponibile)}");
        Console.WriteLine($"Intrebari in {FisierEval}: {cazuri.Count}\n");

        int corecte = 0, evaluate = 0, sarite = 0;
        var gresite = new List<string>();

        for (int i = 0; i < cazuri.Count; i++)
        {
            var caz = cazuri[i];

            // Intrebarile care cer un tool pe care serverul nu il are (de ex. search_documents din Î8) se sar.
            var lipsa = caz.ToolAsteptat.Where(t => t != Niciunul && !disponibile.Contains(t)).ToList();
            if (lipsa.Count > 0 && lipsa.Count == caz.ToolAsteptat.Count)
            {
                sarite++;
                Console.WriteLine($"{i + 1,2}. [sarit] {caz.Intrebare}  (cere {string.Join("/", lipsa)}, care nu exista pe server)");
                continue;
            }

            List<ChatMessage> mesaje =
            [
                new(ChatRole.System, PromptSistem),
                new(ChatRole.User, caz.Intrebare)
            ];

            string ales;
            try
            {
                ChatResponse r = await chat.GetResponseAsync(mesaje, optiuni);
                var apel = r.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>().FirstOrDefault();
                if (apel is not null) ales = apel.Name;
                else if (Regex.IsMatch(r.Text ?? "", "\"name\"\\s*:")) ales = "(apel scris ca text)";
                else ales = Niciunul;
            }
            catch (Exception ex)
            {
                ales = "(eroare: " + ex.Message.Split('\n')[0] + ")";
            }

            evaluate++;
            bool ok = caz.ToolAsteptat.Contains(ales);
            if (ok) corecte++;
            else gresite.Add($"\"{caz.Intrebare}\" · asteptat {string.Join("/", caz.ToolAsteptat)} · ales {ales}");

            Console.WriteLine($"{i + 1,2}. {(ok ? "OK  " : "GRESIT")} {caz.Intrebare}");
            Console.WriteLine($"      asteptat: {string.Join("/", caz.ToolAsteptat)} · ales: {ales}");
        }

        double procent = evaluate == 0 ? 0 : 100.0 * corecte / evaluate;
        var rezumat = $"{config}: {corecte}/{evaluate} alegeri corecte = {procent:0.0}%" +
                      (sarite > 0 ? $" ({sarite} intrebari sarite)" : "");

        Console.WriteLine("\n==================== REZULTAT ====================");
        Console.WriteLine(rezumat);
        if (gresite.Count > 0)
        {
            Console.WriteLine("\nAlegeri gresite:");
            foreach (var g in gresite) Console.WriteLine("  - " + g);
        }

        // Pastram rezultatele si intr-un fisier, ca sa le copiem usor in RAPORT.md.
        var fisier = Path.Combine(AppContext.BaseDirectory, "rezultate_eval.txt");
        await File.AppendAllTextAsync(fisier,
            $"{DateTime.Now:yyyy-MM-dd HH:mm} · {model} · {rezumat}{Environment.NewLine}");
        Console.WriteLine($"\nRezultatul a fost adaugat si in {fisier}");
    }

    // Citeste eval_tools.json: fie o lista de obiecte, fie un obiect care contine o lista.
    static List<Caz> Citeste(string cale)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(cale));
        var lista = doc.RootElement;
        if (lista.ValueKind == JsonValueKind.Object)
            lista = lista.EnumerateObject().First(p => p.Value.ValueKind == JsonValueKind.Array).Value;

        var cazuri = new List<Caz>();
        foreach (var el in lista.EnumerateArray())
        {
            var intrebare = Camp(el, CampuriIntrebare);
            if (intrebare is null || intrebare.Value.ValueKind != JsonValueKind.String) continue;

            var tool = Camp(el, CampuriTool);
            var asteptat = new List<string>();
            if (tool is { ValueKind: JsonValueKind.String } s && !string.IsNullOrWhiteSpace(s.GetString()))
                asteptat.Add(s.GetString()!.Trim());
            else if (tool is { ValueKind: JsonValueKind.Array } a)
                asteptat.AddRange(a.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String)
                                   .Select(x => x.GetString()!.Trim()));

            // fara tool asteptat ("niciunul", null, "") = modelul nu trebuie sa apeleze niciun tool
            if (asteptat.Count == 0 || asteptat.All(EsteNiciunul))
                asteptat = [Niciunul];

            cazuri.Add(new Caz(intrebare.Value.GetString()!, asteptat));
        }
        return cazuri;
    }

    static JsonElement? Camp(JsonElement el, string[] nume)
    {
        if (el.ValueKind != JsonValueKind.Object) return null;
        foreach (var p in el.EnumerateObject())
            if (nume.Any(n => string.Equals(n, p.Name, StringComparison.OrdinalIgnoreCase)))
                return p.Value;
        return null;
    }
}
