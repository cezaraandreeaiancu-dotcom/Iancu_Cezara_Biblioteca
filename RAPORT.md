## 1\. Întrebarea

7 · Cum influențează descrierea unui tool MCP alegerea corectă? · % alegeri corecte

## 2\. Rezultatele

Datele: `eval_tools.json` (30 de întrebări: 8 pentru `search_books`, 7 pentru `get_book_details`, 7 pentru `recommend_books`, 8 la care nu trebuie apelat niciun tool).

Model: `llama3.2` (Ollama), `Temperature = 0`. Aceleași întrebări, același prompt de sistem, aceleași tool-uri și același cod pentru toate cele 3 configurații. Se schimbă doar textul descrierilor (`[Description]` pe tool-uri și pe parametri), din `Mcp/Descrieri.cs`. Modelului i se oferă cele 3 tool-uri despre care întreabă `eval_tools.json`. Măsura: un răspuns e corect dacă primul tool ales de model este cel așteptat (sau niciun tool, când așa se cere).

* C1 (referința): descrierile din laboratorul Î7.
* C2: aceleași descrieri, traduse în engleză.
* C3: descrierile C1, plus reguli de delimitare („Folosește când... / Nu folosi pentru..., folosește X”, „Nu folosi niciun tool pentru întrebări generale”).

|Configurația|Rezultate|
|-|-|
|C1|19/30 alegeri corecte = 63.3%|
|C2|15/30 alegeri corecte = 50.0%|
|C3|19/30 alegeri corecte = 63.3%|

Pe categorii:

|Tool așteptat|C1|C2|C3|
|-|-|-|-|
|search_books|8/8|8/8|8/8|
|get_book_details|4/7|2/7|4/7|
|recommend_books|7/7|5/7|7/7|
|niciunul|0/8|0/8|0/8|

C1 și C3 au fost rulate de două ori, cu aceleași rezultate.

Alegeri greșite:

* C1 și C3 (aceleași 11 întrebări): „Câte pagini are cartea cu ID-ul 12?”, „În ce an a apărut cartea 25?”, „Spune-mi tot ce știi despre cartea 9.” (a ales `search_books` în loc de `get_book_details`) și toate cele 8 întrebări fără tool (a ales `search_books` sau a scris apelul ca text).
* C2: în plus față de C1, „Ce descriere are cartea 7?”, „Ce gen are cartea 31?” (`search_books` în loc de `get_book_details`), „Ce să citesc mai departe? Sunt cititorul 42.” și „Sunt cititorul 61 și caut ceva nou de citit.” (`search_books` în loc de `recommend_books`).

## 3\. Concluzia și implementarea

* Configurația aleasă: C1 · de ce: C1 și C3 au același scor (63.3%) și greșesc la exact aceleași întrebări, deci regulile de delimitare din C3 nu au schimbat nicio alegere. La scor egal aleg varianta mai simplă: descrierile C1 sunt mai scurte, deci modelul primește mai puțin text la fiecare întrebare. C2 a scăzut cu 13 puncte: cu descrieri în engleză și întrebări în română, modelul nu mai leagă cuvintele din întrebare de cele din descriere („cititorul” cu „cititor”, „cartea” cu „carte”), mai ales la `get_book_details` și `recommend_books`. Deci limba descrierii contează: trebuie să fie aceeași cu limba utilizatorilor.
* Observație: la întrebările fără tool, toate configurațiile au 0/8. Când are tool-uri disponibile, `llama3.2` apelează aproape mereu unul, chiar și cu regula explicită din C3. Această problemă nu se poate rezolva doar prin descrieri; ar trebui tratată în promptul de sistem sau cu un model mai mare.
* Unde este implementată în aplicație:
  * `Biblioteca/Mcp/Descrieri.cs`: descrierile celor 3 configurații; configurația câștigătoare (C1) este selectată cu `#define C1`.
  * `Biblioteca/Mcp/LibraryTools.cs`: tool-urile MCP folosesc descrierile din `Descrieri.cs`.
  * `Biblioteca/Mcp/YearTools.cs`: tool-ul nou `books_by_year` (cărțile apărute între doi ani), descris în același stil ca C1. Am încercat întâi un tool `books_by_genre`, dar la întrebări ca „Ce cărți de poezie aveți?” modelul alegea tot `search_books`, la fel ca în evaluare. De aceea am ales un tool care nu se suprapune cu `search_books`.
  * `Biblioteca.Agent/Evaluare.cs` și opțiunea 4 din `Biblioteca.Agent/Program.cs`: evaluarea care calculează % alegeri corecte pe `eval_tools.json`.

## 4\. Folosirea AI

* Instrumente folosite: Claude (Anthropic)
* La ce pași: scrierea codului de evaluare (`Evaluare.cs`), formularea descrierilor pentru C2 și C3, scrierea tool-ului nou (`books_by_year`) și redactarea raportului. Rularea evaluărilor, verificarea rezultatelor și alegerea configurației le-am făcut eu.
