# NSGA-II: cu ce viteză să mergem? (Proiect IA, echipa 12)

Aplicație C# (Windows Forms) care folosește algoritmul **NSGA-II** pentru a alege vitezele pe cele 6 tronsoane ale unui traseu de 155 km, astfel încât să se obțină un echilibru între **timpul de călătorie** și **costul combustibilului**.

## Cum se rulează

1. Se deschide `NSGA2_Viteze.sln` în Visual Studio 2022 (cu .NET 8 și „.NET desktop development”).
2. Se apasă **F5**.
3. Se apasă butonul **„Ruleaza NSGA-II”**; parametrii (populație, generații, pc, pm, seed) se pot schimba din panoul din stânga.

## Structura proiectului

| Fișier | Conținut | Autor |
| --- | --- | --- |
| `NSGA2_Viteze/Traseu.cs` | datele traseului, consumul, timpul și costul | Babalean Teodora-Denisa |
| `NSGA2_Viteze/Individ.cs` | o soluție (6 viteze) și relația de dominanță | Babalean Maria-Delia |
| `NSGA2_Viteze/NSGA2.cs` | algoritmul NSGA-II și alegerea compromisului | Babalean Maria-Delia |
| `NSGA2_Viteze/FormPrincipal.cs` | interfața grafică: parametri, grafic, tabel | Babalean Teodora-Denisa |
| `NSGA2_Viteze/Program.cs` | punctul de intrare al aplicației | Babalean Teodora-Denisa |
| `docs/` | figurile și documentația în format PDF | echipa |

---

# Documentație proiect IA – Optimizarea vitezei pe un traseu cu NSGA-II

**Universitatea Tehnică „Gheorghe Asachi” din Iași, Facultatea de Automatică și Calculatoare**\
**Disciplina:** Inteligență artificială, 2026–2027\
**Echipa 12:** Babalean Maria-Delia (1411A), Babalean Teodora-Denisa (1411A)\
**Titular laborator:** Codruț Artene\
**Algoritmul:** 4, NSGA-II pentru optimizare multi-obiectiv\
**Limbaj:** C# (.NET 8, Windows Forms)

## 1. Descrierea problemei

Se consideră un traseu rutier de 155 km, alcătuit din șase tronsoane cu limite de viteză diferite (Tabelul 1). Pentru fiecare tronson trebuie aleasă o viteză de deplasare constantă, cuprinsă între o valoare minimă și limita legală. Problema are două obiective, ambele de minimizat: durata totală a călătoriei și costul combustibilului consumat. Obiectivele sunt contradictorii, deoarece consumul unui autoturism crește odată cu viteza, în principal din cauza rezistenței aerodinamice, în timp ce o viteză mai mică prelungește deplasarea.

Valorile extreme ilustrează acest conflict. Deplasarea cu viteza maximă pe toate tronsoanele conduce la o durată de 97,4 minute și un cost de 100,84 lei, iar deplasarea cu viteza minimă conduce la 174,4 minute și 62,64 lei. Între aceste extreme se află mulțimea soluțiilor de compromis, numită front Pareto, pe care aplicația o aproximează cu ajutorul algoritmului NSGA-II.

*Tabelul 1. Tronsoanele traseului*

| Tronson | Lungime (km) | Interval de viteză (km/h) |
| --- | --- | --- |
| 1. Ieșire din oraș | 8 | 30–50 |
| 2. Drum național | 40 | 50–90 |
| 3. Traversare localitate | 5 | 30–50 |
| 4. Drum expres | 35 | 60–110 |
| 5. Autostradă | 60 | 70–130 |
| 6. Intrare în oraș | 7 | 30–50 |

## 2. Aspecte teoretice privind algoritmul NSGA-II

Notăm cu M numărul de obiective (în problema noastră M = 2: f1 este timpul, iar f2 este costul) și cu fi(a) valoarea obiectivului i pentru soluția a; de exemplu, f1(a) este timpul soluției a. Soluția a domină soluția b dacă fi(a) ≤ fi(b) pentru toate obiectivele i și fj(a) < fj(b) pentru cel puțin un obiectiv j, adică a nu este mai slabă decât b la niciun obiectiv și este strict mai bună la cel puțin unul. Soluțiile pe care nu le domină nicio altă soluție se numesc Pareto-optime, iar punctele lor (timp, cost) formează frontul Pareto. De exemplu, soluția (110 min, 85 lei) domină soluția (120 min, 90 lei), fiind mai rapidă și mai ieftină, în timp ce soluțiile (100 min, 95 lei) și (140 min, 68 lei) nu se domină reciproc: prima este mai rapidă, iar a doua mai ieftină.

NSGA-II (Non-dominated Sorting Genetic Algorithm II), propus de Deb et al. în 2002, este un algoritm evolutiv elitist pentru optimizarea multi-obiectiv. El se bazează pe trei mecanisme.

**Sortarea rapidă după nedominare.** Notăm cu N numărul de indivizi din populație. Pentru fiecare individ p se numără indivizii care îl domină (numărul np) și se reține lista Sp a indivizilor pe care îi domină el. Indivizii cu np = 0, adică nedominați de nimeni, formează primul front. Apoi, pentru fiecare individ p din frontul curent, fiecare individ q din lista Sp pierde un dominator, deci numărul său nq scade cu 1; indivizii pentru care nq ajunge la 0 formează frontul următor. Deoarece fiecare pereche de indivizi este comparată pe toate cele M obiective, numărul de operații crește proporțional cu M·N², ceea ce se notează O(M·N²).

**Distanța de aglomerare.** Distanța de aglomerare d(i) arată cât de izolat este individul i în frontul său. Frontul se ordonează după fiecare obiectiv m; notăm cu fm(i−1) și fm(i+1) valorile obiectivului m ale celor doi vecini ai lui i, iar cu fm,max și fm,min cea mai mare și cea mai mică valoare a obiectivului m în front. Atunci d(i) = Σm \[fm(i+1) − fm(i−1)\] / (fm,max − fm,min), unde Σm înseamnă suma pe toate obiectivele. Indivizii de la capetele frontului primesc distanța infinită (∞), ca să fie păstrați. O valoare mare înseamnă că individul se află într-o zonă a frontului cu puțini vecini.

**Comparația „crowded” și elitismul.** La selecție se compară doi indivizi: câștigă cel cu rangul mai mic (rangul este numărul frontului din care face parte individul), iar la rang egal cel cu distanța de aglomerare mai mare. Elitismul rezultă din faptul că părinții și descendenții concurează împreună pentru locurile din generația următoare, astfel încât soluțiile nedominate găsite nu se pierd.

Figura 1 prezintă rezultatul sortării pentru populația inițială a aplicației.

![Figura 1](docs/figura1_fronturi_initiale.png)

*Figura 1. Populația inițială (100 de soluții aleatoare, seed 1), sortată pe fronturi de nedominare*

O generație t a algoritmului are trei pași. Din populația curentă, notată Pt (N indivizi), se obțin N descendenți, notați Qt, prin selecție, încrucișare și mutație. Părinții și descendenții sunt reuniți în mulțimea Rt = Pt ∪ Qt, de 2N indivizi (∪ înseamnă reuniune), care se sortează pe fronturi. Populația generației următoare, Pt+1, se completează cu fronturi întregi, începând cu primul, cât timp acestea încap; din primul front care nu mai încape se păstrează indivizii cu distanța de aglomerare cea mai mare. După ultima generație, primul front constituie aproximarea frontului Pareto.

## 3. Modalitatea de rezolvare

### 3.1. Reprezentarea soluțiilor și funcțiile obiectiv

Un individ (o soluție) este un șir de șase numere reale x = (v1, v2, …, v6), unde vi este viteza aleasă pe tronsonul i, iar vmin,i și vmax,i sunt viteza minimă și cea maximă permise pe acel tronson (vmin,i ≤ vi ≤ vmax,i). Vitezele sunt memorate ca valori de tip double și sunt rotunjite doar la afișare.

Consumul autoturismului, notat c(v) și măsurat în litri la 100 km, depinde de viteza v (în km/h) și este aproximat printr-un termen constant și un termen pătratic:

c(v) = 4 + 0,0004 · v²  \[litri / 100 km\]

Modelul dă un consum de 5 litri/100 km la 50 km/h, 7,24 litri/100 km la 90 km/h și 10,76 litri/100 km la 130 km/h. Notăm cu di lungimea tronsonului i (în km) și cu p = 7,5 lei/litru prețul combustibilului. Cele două obiective sunt timpul total f1(x) și costul total f2(x); simbolul Σi înseamnă suma pe cele șase tronsoane:

f1(x) = 60 · Σi (di / vi)  \[minute\]

f2(x) = p · Σi (di / 100) · c(vi)  \[lei\]

Pe tronsonul i, timpul este di / vi ore, înmulțit cu 60 pentru a obține minute, iar combustibilul este (di / 100) · c(vi) litri, înmulțit cu prețul p. Când viteza crește, f1 scade, iar f2 crește, deci obiectivele sunt contradictorii.

Tabelul 2 aplică aceste formule soluției de compromis găsite de aplicație. De exemplu, pe autostradă, la viteza de 83,24 km/h, timpul este 60 · 60 / 83,24 = 43,25 minute, consumul este c(83,24) = 4 + 0,0004 · 83,24² = 6,77 litri/100 km, combustibilul necesar este 0,6 · 6,77 = 4,06 litri, iar costul este 4,06 · 7,5 = 30,47 lei.

*Tabelul 2. Calculul obiectivelor pentru soluția de compromis (totalurile provin din valorile nerotunjite)*

| Tronson | d (km) | v (km/h) | c(v) (l/100 km) | Timp (min) | Combustibil (l) | Cost (lei) |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 8 | 49,74 | 4,99 | 9,65 | 0,40 | 2,99 |
| 2 | 40 | 86,48 | 6,99 | 27,75 | 2,80 | 20,97 |
| 3 | 5 | 49,99 | 5,00 | 6,00 | 0,25 | 1,87 |
| 4 | 35 | 78,09 | 6,44 | 26,89 | 2,25 | 16,90 |
| 5 | 60 | 83,24 | 6,77 | 43,25 | 4,06 | 30,47 |
| 6 | 7 | 49,56 | 4,98 | 8,48 | 0,35 | 2,62 |
| **Total** | **155** |  |  | **122,02** | **10,11** | **75,83** |

### 3.2. Operatorii genetici și parametrii

Selecția se realizează prin turnir binar cu comparația „crowded” descrisă în secțiunea 2. Încrucișarea este aritmetică și se aplică cu probabilitatea pc (probabilitatea de încrucișare): din doi părinți, p1 și p2, se obține un descendent. Gena k a descendentului, adică viteza lui pe tronsonul k, este copil\[k\] = a · p1\[k\] + (1 − a) · p2\[k\], unde a este un număr aleator între 0 și 1, ales separat pentru fiecare genă. Deoarece fiecare genă este o medie ponderată a genelor părinților, descendentul respectă automat limitele de viteză. Dacă încrucișarea nu se aplică, descendentul este o copie a primului părinte.

Mutația se aplică fiecărei gene separat, cu probabilitatea pm (probabilitatea de mutație), și adună la viteză un număr aleator din intervalul \[−0,1 · L, 0,1 · L\], unde L = vmax,i − vmin,i este lățimea intervalului de viteză al tronsonului. Altfel spus, viteza se modifică cu cel mult 10% din lățimea intervalului. Dacă valoarea rezultată iese din interval, este readusă la limita depășită. Valorile implicite ale parametrilor, modificabile din interfață, sunt: N = 100 de indivizi, 200 de generații, pc = 0,9 și pm = 0,1.

### 3.3. Alegerea soluției de compromis

Rezultatul algoritmului este un front de soluții echivalente în sens Pareto. Pentru a recomanda o singură soluție, aplicația aduce timpul t și costul c ale fiecărei soluții pe aceeași scară, de la 0 la 1 (normalizare), și alege soluția cea mai apropiată de punctul ideal. Aici tmin și tmax sunt cel mai mic și cel mai mare timp din front, iar cmin și cmax cel mai mic și cel mai mare cost. Punctul ideal (tmin, cmin) ar fi o soluție care este simultan cea mai rapidă și cea mai ieftină, deci nu există. Valorile normalizate t′ și c′ și distanța d până la punctul ideal sunt:

t′ = (t − tmin) / (tmax − tmin),  c′ = (c − cmin) / (cmax − cmin),  d = √(t′² + c′²)

Normalizarea este necesară deoarece obiectivele au unități și ordine de mărime diferite.

## 4. Părți semnificative din codul sursă

### 4.1. Sortarea pe fronturi

Metoda implementează sortarea rapidă descrisă în secțiunea 2. Relația de dominanță este verificată de metoda Domina a clasei Individ, care compară timpul și costul a doi indivizi. Pentru reuniunea de 2N = 200 de indivizi se efectuează, în fiecare generație, aproximativ 40 000 de comparații, ceea ce face din această etapă partea cea mai costisitoare a algoritmului.

```csharp
foreach (Individ p in pop)
{
    p.Dominati = new List<Individ>();
    p.NrDominatori = 0;
    foreach (Individ q in pop)
    {
        if (p.Domina(q)) p.Dominati.Add(q);
        else if (q.Domina(p)) p.NrDominatori++;
    }
    if (p.NrDominatori == 0)
    {
        p.Rang = 1;
        front.Add(p);
    }
}

while (front.Count > 0)
{
    fronturi.Add(front);
    List<Individ> urmatorul = new List<Individ>();
    foreach (Individ p in front)
    {
        foreach (Individ q in p.Dominati)
        {
            q.NrDominatori--;
            if (q.NrDominatori == 0)
            {
                q.Rang = fronturi.Count + 1;
                urmatorul.Add(q);
            }
        }
    }
    front = urmatorul;
}
```

### 4.2. Selecția noii populații

Pentru fiecare front se calculează întâi distanța de aglomerare. Metoda CalculeazaAglomerare atribuie valoarea double.PositiveInfinity celor doi indivizi extremi, care sunt astfel reținuți întotdeauna când ultimul front este trunchiat; dacă lățimea frontului pe un obiectiv este zero, contribuția acestuia este omisă, pentru a evita împărțirea la zero.

```csharp
populatie = new List<Individ>();
foreach (List<Individ> front in SortareFronturi(toti))
{
    CalculeazaAglomerare(front);

    if (populatie.Count + front.Count <= MarimePopulatie)
    {
        populatie.AddRange(front);
    }
    else
    {
        front.Sort((a, b) => b.Aglomerare.CompareTo(a.Aglomerare));
        int locuriLibere = MarimePopulatie - populatie.Count;
        populatie.AddRange(front.GetRange(0, locuriLibere));
        break;
    }
}
```

### 4.3. Mutația și tratarea limitelor

În metoda Mutatie, fiecare genă selectată cu probabilitatea pm este modificată prin instrucțiunea `v[k] += (rnd.NextDouble() * 2 - 1) * 0.1 * (max - min);`, unde min și max sunt limitele tronsonului k. Valoarea obținută este apoi saturată prin `v[k] = Math.Max(min, Math.Min(max, v[k]));`, ceea ce garantează că toate soluțiile evaluate sunt admisibile.

## 5. Rezultatele obținute

Cu parametrii impliciți, aplicația determină un front Pareto de 98 de soluții distincte într-un timp mediu de 0,11 secunde (media a 10 rulări). Frontul se întinde de la 97,7 minute și 100,41 lei până la 165,8 minute și 63,02 lei, iar soluția de compromis selectată are 122,0 minute și 75,83 lei.

### 5.1. Interfața aplicației

Fereastra aplicației conține un panou pentru parametrii algoritmului, un grafic al spațiului obiectivelor și un tabel cu soluțiile frontului final. Pe grafic sunt reprezentate populația inițială (gri), frontul Pareto final (albastru), soluția de compromis (verde) și soluția selectată în tabel (roșu).

![Figura 2](docs/figura2_fereastra_aplicatiei.png)

*Figura 2. Fereastra aplicației după o rulare cu parametrii impliciți.*

### 5.2. Frontul Pareto final și soluția de compromis

*Tabelul 3. Soluții reprezentative din frontul final (vitezele sunt afișate rotunjite)*

| Soluție | Timp (min) | Cost (lei) | Viteze pe tronsoanele 1–6 (km/h) |
| --- | --- | --- | --- |
| Cea mai rapidă | 97,7 | 100,41 | 50, 90, 50, 110, 129, 50 |
| Intermediară | 110,1 | 84,22 | 49, 88, 50, 101, 95, 50 |
| **Compromis** | **122,0** | **75,83** | 50, 86, 50, 78, 83, 50 |
| Intermediară | 140,1 | 67,84 | 49, 68, 49, 70, 72, 49 |
| Cea mai ieftină | 165,8 | 63,02 | 44, 50, 40, 60, 70, 32 |

Pe tronsoanele urbane, majoritatea soluțiilor folosesc viteze apropiate de limita de 50 km/h. Explicația rezultă din modelul de consum: derivata consumului, c′(v) = 0,0008 · v, care arată cu cât crește consumul când viteza crește cu 1 km/h, are valoarea 0,04 la 50 km/h și 0,104 la 130 km/h, deci reducerea vitezei economisește de aproximativ două ori și jumătate mai puțin combustibil pe km/h în oraș decât pe autostradă. Doar soluțiile de la capătul economic al frontului reduc și vitezele urbane.

Rata de substituție dintre timp și cost scade de-a lungul frontului. Între 99,8 și 110,1 minute, costul scade cu 12,41 lei, adică aproximativ 1,2 lei pe minut suplimentar, în timp ce între 150,2 și 159,7 minute scade cu numai 1,56 lei, adică aproximativ 0,16 lei pe minut. Soluția de compromis se situează între aceste două regimuri.

![Figura 3](docs/figura3_front_final.png)

*Figura 3. Frontul Pareto final (N = 100, 200 de generații, pc = 0,9, pm = 0,1, seed 1)*

### 5.3. Evoluția frontului

Calitatea unui front este măsurată prin hipervolum (HV), adică aria din spațiul obiectivelor dominată de front și mărginită de punctul de referință (180 min, 105 lei). Dacă cele n soluții ale frontului, ordonate crescător după timp, au timpii t1, …, tn și costurile c1, …, cn, hipervolumul este suma ariilor dreptunghiurilor dintre fiecare punct și punctul de referință:

HV = Σi (ti+1 − ti) · (105 − ci),  cu tn+1 = 180

O valoare mai mare indică un front mai apropiat de frontul real și mai bine distribuit; cea mai mare valoare obținută, cu 300 de indivizi și 1000 de generații, este 2710,9. Populația inițială conține 27 de indivizi nedominați, iar după 10 generații toți cei 100 de indivizi aparțin primului front. În 200 de generații, hipervolumul crește de la 2315,2 la 2692,0, adică cu 16,3% (Tabelul 4), iar soluția cea mai rapidă ajunge la 97,7 minute, față de optimul de 97,4 minute.

*Tabelul 4. Evoluția primului front (parametri impliciți, seed 1)*

| Generația | 0 | 10 | 50 | 100 | 200 |
| --- | --- | --- | --- | --- | --- |
| Soluții nedominate | 27 | 100 | 99 | 99 | 98 |
| Hipervolum | 2315,2 | 2506,1 | 2576,9 | 2656,3 | 2692,0 |
| Cea mai rapidă (min) | 109,3 | 107,5 | 106,1 | 101,6 | 97,7 |
| Cea mai ieftină (lei) | 65,76 | 63,66 | 63,36 | 63,10 | 63,02 |

![Figura 4](docs/figura4_evolutia_frontului.png)

*Figura 4. Primul front al populației după 0, 10, 50 și 200 de generații*

### 5.4. Influența parametrilor

Tabelul 5 compară dimensiuni diferite ale populației și efectul mutației, pentru 200 de generații și seed 1; duratele sunt medii a 10 rulări.

Creșterea populației îmbunătățește frontul, dar durata crește aproximativ cu pătratul lui N, în acord cu complexitatea sortării pe fronturi: dublarea populației de la 100 la 200 de indivizi mărește durata de circa patru ori, pentru un câștig de hipervolum de numai 0,3%. În absența mutației, frontul acoperă doar intervalul 107–157 de minute, deoarece încrucișarea aritmetică generează numai combinații convexe ale vitezelor existente și nu poate depăși valorile din populația inițială.

*Tabelul 5. Influența dimensiunii populației și a mutației*

| Configurație | Hipervolum | Soluții în front | Durată medie (s) |
| --- | --- | --- | --- |
| N = 20 | 2479,1 | 19 | 0,008 |
| N = 50 | 2647,7 | 50 | 0,038 |
| **N = 100 (implicit)** | **2692,0** | **98** | **0,110** |
| N = 200 | 2699,5 | 200 | 0,447 |
| N = 100, fără mutație (pm = 0) | 2488,6 | 99 | 0,108 |

Tabelul 6 arată influența probabilității de încrucișare pc, pentru N = 100 și 200 de generații. Durata rulării rămâne practic aceeași pentru toate valorile, deoarece costul principal este sortarea pe fronturi. Diferențele de hipervolum sunt sub 1,5%. Valoarea pc = 1 dă cel mai slab front: descendenții sunt mereu combinații ale părinților, deci se apropie de interiorul intervalului, iar capetele frontului sunt explorate mai puțin.

*Tabelul 6. Influența probabilității de încrucișare*

| pc | Hipervolum (seed 1) | Hipervolum mediu (seed 1–10) | Soluții în front (seed 1) |
| --- | --- | --- | --- |
| 0 (doar mutație) | 2689,5 | 2691,2 | 93 |
| 0,5 | 2693,5 | 2692,8 | 98 |
| 0,7 | 2689,7 | 2691,6 | 98 |
| **0,9 (implicit)** | **2692,0** | **2678,4** | **98** |
| 1,0 | 2661,8 | 2653,9 | 100 |

Pentru a verifica stabilitatea rezultatelor, algoritmul a fost rulat cu parametrii impliciți pentru seed-urile 1–10 (Tabelul 7). Pentru fiecare indicator, notăm cu xi valoarea obținută la rularea i și cu n = 10 numărul de rulări. Media x̄ și abaterea standard s, care arată cât de mult se împrăștie rezultatele în jurul mediei, sunt:

x̄ = (Σ xi) / n,  s = √( Σ (xi − x̄)² / (n − 1) )

Coeficientul de variație, adică abaterea standard raportată la medie, este pentru hipervolum s / x̄ = 12,6 / 2678,4 = 0,47%, iar soluția de compromis variază cu aproximativ ±2,3 minute și ±1,31 lei. Rezultatul nu depinde, așadar, semnificativ de seed.

*Tabelul 7. Statistici pe 10 rulări (seed 1–10, parametri impliciți)*

| Indicator | Medie | Abatere standard | Minim | Maxim |
| --- | --- | --- | --- | --- |
| Hipervolum | 2678,4 | 12,6 | 2652,1 | 2692,0 |
| Soluții în front | 99,0 | 0,7 | 98 | 100 |
| Timp compromis (min) | 120,9 | 2,3 | 117,4 | 125,3 |
| Cost compromis (lei) | 76,41 | 1,31 | 73,96 | 78,50 |

## 6. Concluzii

Algoritmul NSGA-II a aproximat frontul Pareto al problemei cu 98 de soluții distincte, distribuite uniform între deplasarea cea mai rapidă și cea mai economică, într-o rulare de aproximativ o zecime de secundă. Soluția de compromis selectată (122,0 minute, 75,83 lei) reduce costul cu 24,5% față de soluția cea mai rapidă, în schimbul unei creșteri a duratei cu 24,9%.

Pe 10 rulări cu seed-uri diferite, hipervolumul variază cu doar 0,47% în jurul mediei de 2678,4. Experimentele arată, de asemenea, că mutația este esențială pentru explorarea capetelor frontului atunci când se folosește încrucișarea aritmetică, iar dimensiunea populației reprezintă principalul compromis dintre calitatea frontului și timpul de calcul. Practic, economia de combustibil se obține în principal prin reducerea vitezei pe drumurile rapide, nu în interiorul localităților.

Modelul de consum este simplificat și nu ia în considerare accelerațiile, opririle, panta drumului sau traficul; extinderea lui ar necesita modificări doar în clasa Traseu.

## 7. Rolul membrilor echipei

**Babalean Maria-Delia:** implementarea algoritmului NSGA-II (Individ.cs, NSGA2.cs), redactarea secțiunilor 2 și 4 și realizarea experimentelor din secțiunea 5.4.

**Babalean Teodora-Denisa:** modelarea problemei și interfața grafică (Traseu.cs, FormPrincipal.cs), redactarea secțiunilor 1, 3, 5.1–5.3 și 6.
