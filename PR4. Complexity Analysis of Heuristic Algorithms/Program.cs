using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;

int[] seeds = { 11, 22, 33, 44, 55 };
int capacity = 100;
int[] sizes = { 18, 22, 26 };
var store = new Dictionary<(int n, int cap), List<Row>>();

Console.WriteLine("=== ЗАДАНИЯ 1–5, 8: capacity = 100 ===");

foreach (int n in sizes)
{
    var rows = new List<Row>();
    Console.WriteLine($"\n--- n = {n}, capacity = {capacity} ---");
    Console.WriteLine("seed; brute; brute_ms; greedy_ratio; %ratio; greedy_price; %price; greedy_minweight; %minweight");

    foreach (int seed in seeds)
    {
        var (w, p) = Generate(n, seed);

        var sw = Stopwatch.StartNew();
        int best = BestBrute(0, capacity, w, p, n);
        sw.Stop();
        double bruteMs = sw.Elapsed.TotalMilliseconds;

        int gr = Greedy(w, p, capacity, "ratio");
        int gp = Greedy(w, p, capacity, "price");
        int gm = Greedy(w, p, capacity, "weight");
        double greedyMs = TimeGreedyMs(w, p, capacity, "ratio", 1000);

        var row = new Row(n, capacity, seed, best, bruteMs, greedyMs, gr, gp, gm);
        rows.Add(row);

        Console.WriteLine($"{seed}; {best}; {bruteMs:F3}; {gr}; {Pct(gr, best):F1}; {gp}; {Pct(gp, best):F1}; {gm}; {Pct(gm, best):F1}");
    }

    store[(n, capacity)] = rows;
    PrintSummary(rows, n, capacity);
}

var r18 = store[(18, 100)];
var r22 = store[(22, 100)];
var r26 = store[(26, 100)];

double avg18 = r18.Average(r => r.BruteMs);
double avg22 = r22.Average(r => r.BruteMs);
double avg26 = r26.Average(r => r.BruteMs);

Console.WriteLine("\n=== Задание 2: рост времени перебора ===");
Console.WriteLine($"Среднее время: n=18: {avg18:F3} мс; n=22: {avg22:F3} мс; n=26: {avg26:F3} мс.");
Console.WriteLine($"Рост n=18 -> 22: x{SafeDiv(avg22, avg18):F1} (теория x16).");
Console.WriteLine($"Рост n=22 -> 26: x{SafeDiv(avg26, avg22):F1} (теория x16).");

double avgRatio26 = r26.Average(r => Pct(r.Ratio, r.Best));
double avgPrice26 = r26.Average(r => Pct(r.Price, r.Best));
double avgMin26 = r26.Average(r => Pct(r.MinWeight, r.Best));
double avgGreedy26 = r26.Average(r => r.GreedyMs);
double speedup26 = SafeDiv(avg26, avgGreedy26);

Console.WriteLine("\n=== Задание 3: n=26 ===");
Console.WriteLine($"n=26: перебор в среднем {avg26:F1} мс, жадный {avgGreedy26:F4} мс, ускорение ~{speedup26:F0} раз; жадный по кг = {avgRatio26:F1}% от оптимума.");

double avgRatio22 = r22.Average(r => Pct(r.Ratio, r.Best));
double avgPrice22 = r22.Average(r => Pct(r.Price, r.Best));
double avgMin22 = r22.Average(r => Pct(r.MinWeight, r.Best));

Console.WriteLine("\n=== Задание 4: сравнение критериев n=22, cap=100 ===");
Console.WriteLine($"Средний %: по цене за кг = {avgRatio22:F1}%, по максимальной цене = {avgPrice22:F1}%. Лучше критерий: {(avgRatio22 > avgPrice22 ? "цена за кг" : "цена")}.");

Console.WriteLine("\n=== Задание 5: серия и разброс n=22, cap=100 ===");
PrintSeriesLine(r22, r => Pct(r.Ratio, r.Best), "жадный по кг");
PrintSeriesLine(r22, r => Pct(r.Price, r.Best), "жадный по цене");
PrintSeriesLine(r22, r => Pct(r.MinWeight, r.Best), "жадный по мин. весу");

Console.WriteLine("\n=== Задание 6: n=22, capacity=60 (тесный рюкзак) ===");
var r22_60 = new List<Row>();
Console.WriteLine("seed; brute; brute_ms; greedy_ratio; %ratio; greedy_price; %price");

foreach (int seed in seeds)
{
    var (w, p) = Generate(22, seed);

    var sw = Stopwatch.StartNew();
    int best = BestBrute(0, 60, w, p, 22);
    sw.Stop();
    double bruteMs = sw.Elapsed.TotalMilliseconds;

    int gr = Greedy(w, p, 60, "ratio");
    int gp = Greedy(w, p, 60, "price");
    int gm = Greedy(w, p, 60, "weight");

    var row = new Row(22, 60, seed, best, bruteMs, 0, gr, gp, gm);
    r22_60.Add(row);

    Console.WriteLine($"{seed}; {best}; {bruteMs:F3}; {gr}; {Pct(gr, best):F1}; {gp}; {Pct(gp, best):F1}");
}

PrintSummary(r22_60, 22, 60);

double avgRatio22_60 = r22_60.Average(r => Pct(r.Ratio, r.Best));
double avgPrice22_60 = r22_60.Average(r => Pct(r.Price, r.Best));

Console.WriteLine($"Сравнение cap=100 и cap=60: ratio {avgRatio22:F1}% -> {avgRatio22_60:F1}%, price {avgPrice22:F1}% -> {avgPrice22_60:F1}%. Тесный рюкзак {(avgRatio22_60 >= avgRatio22 ? "приближает" : "отдаляет")} жадного по кг к оптимуму.");

Console.WriteLine("\n=== Задание 7: монеты ===");
int[] coins1 = { 1, 3, 4 };
int sum1 = 6;
Console.WriteLine($"Монеты [{string.Join(", ", coins1)}], сумма {sum1}: жадный = {GreedyCoins(coins1, sum1)} монет, оптимум = {OptimalCoins(coins1, sum1)} монет.");

int[] coins2 = { 1, 5, 6, 9 };
int sum2 = 11;
Console.WriteLine($"Свой пример [{string.Join(", ", coins2)}], сумма {sum2}: жадный = {GreedyCoins(coins2, sum2)} монет, оптимум = {OptimalCoins(coins2, sum2)} монет.");

Console.WriteLine("\n=== Задание 8: три критерия n=22, cap=100 ===");
Console.WriteLine($"Средние %: ratio={avgRatio22:F1}, price={avgPrice22:F1}, minweight={avgMin22:F1}.");

string worst = "minweight";
double worstVal = avgMin22;
if (avgRatio22 < worstVal) { worst = "ratio"; worstVal = avgRatio22; }
if (avgPrice22 < worstVal) { worst = "price"; worstVal = avgPrice22; }
Console.WriteLine($"Худший критерий: {worst} ({worstVal:F1}%). Он набивает рюкзак лёгкими/дешёвыми предметами и теряет суммарную ценность.");

Console.WriteLine("\n=== Задание 9: вывод ===");
Console.WriteLine($"На n=26 жадный по кг даёт в среднем {avgRatio26:F1}% оптимума и примерно в {speedup26:F0} раз быстрее полного перебора ({avg26:F1} мс против {avgGreedy26:F4} мс).");
Console.WriteLine($"Качество зависит от критерия (ratio {avgRatio22:F1}%, price {avgPrice22:F1}%, minweight {avgMin22:F1}%), тесноты рюкзака (cap100 {avgRatio22:F1}%, cap60 {avgRatio22_60:F1}%) и набора данных (разброс ratio {r22.Min(r => Pct(r.Ratio, r.Best)):F1}–{r22.Max(r => Pct(r.Ratio, r.Best)):F1}%).");

// ---------- локальные функции ----------

(int[] w, int[] p) Generate(int n, int seed)
{
    var rnd = new Random(seed);
    var w = new int[n];
    var p = new int[n];
    for (int i = 0; i < n; i++)
    {
        w[i] = rnd.Next(5, 30);
        p[i] = rnd.Next(50, 500);
    }
    return (w, p);
}

int BestBrute(int i, int free, int[] w, int[] p, int n)
{
    if (i == n) return 0;

    int skip = BestBrute(i + 1, free, w, p, n);
    int take = 0;
    if (w[i] <= free)
        take = p[i] + BestBrute(i + 1, free - w[i], w, p, n);

    return Math.Max(skip, take);
}

int Greedy(int[] w, int[] p, int cap, string criterion)
{
    int n = w.Length;
    int[] order = Enumerable.Range(0, n).ToArray();

    Array.Sort(order, (a, b) =>
    {
        if (criterion == "ratio")
        {
            double ka = (double)p[a] / w[a];
            double kb = (double)p[b] / w[b];
            return kb.CompareTo(ka); // по убыванию цены за кг
        }

        if (criterion == "price")
            return p[b].CompareTo(p[a]); // по убыванию цены

        return w[a].CompareTo(w[b]); // по возрастанию веса
    });

    int total = 0;
    int free = cap;

    foreach (int idx in order)
    {
        if (w[idx] <= free)
        {
            total += p[idx];
            free -= w[idx];
        }
    }

    return total;
}

double Pct(int value, int best) => best == 0 ? 0 : 100.0 * value / best;
double SafeDiv(double a, double b) => Math.Abs(b) < 1e-12 ? double.PositiveInfinity : a / b;

double TimeGreedyMs(int[] w, int[] p, int cap, string criterion, int repeats)
{
    var sw = Stopwatch.StartNew();
    for (int i = 0; i < repeats; i++)
        Greedy(w, p, cap, criterion);
    sw.Stop();
    return sw.Elapsed.TotalMilliseconds / repeats;
}

void PrintSummary(List<Row> rows, int n, int cap)
{
    Console.WriteLine($"Средние по n={n}, cap={cap}:");
    PrintCriterion(rows, r => Pct(r.Ratio, r.Best), "ratio");
    PrintCriterion(rows, r => Pct(r.Price, r.Best), "price");
    PrintCriterion(rows, r => Pct(r.MinWeight, r.Best), "minweight");
}

void PrintCriterion(List<Row> rows, Func<Row, double> f, string name)
{
    var vals = rows.Select(f).ToList();
    Console.WriteLine($"  {name}: min={vals.Min():F1}%, max={vals.Max():F1}%, avg={vals.Average():F1}%");
}

void PrintSeriesLine(List<Row> rows, Func<Row, double> f, string name)
{
    var vals = rows.Select(f).ToList();
    Console.WriteLine($"  {name}: от {vals.Min():F1}% до {vals.Max():F1}%, в среднем {vals.Average():F1}%.");
}

int GreedyCoins(int[] coins, int sum)
{
    var sorted = coins.OrderByDescending(c => c).ToArray();
    int count = 0;

    foreach (int c in sorted)
    {
        while (sum >= c)
        {
            sum -= c;
            count++;
        }
    }

    return sum == 0 ? count : -1;
}

int OptimalCoins(int[] coins, int sum)
{
    int[] dp = Enumerable.Repeat(int.MaxValue / 2, sum + 1).ToArray();
    dp[0] = 0;

    for (int s = 1; s <= sum; s++)
    {
        foreach (int c in coins)
        {
            if (c <= s)
                dp[s] = Math.Min(dp[s], dp[s - c] + 1);
        }
    }

    return dp[sum];
}

class Row
{
    public int N { get; }
    public int Cap { get; }
    public int Seed { get; }
    public int Best { get; }
    public double BruteMs { get; }
    public double GreedyMs { get; }
    public int Ratio { get; }
    public int Price { get; }
    public int MinWeight { get; }

    public Row(int n, int cap, int seed, int best, double bruteMs, double greedyMs,
               int ratio, int price, int minWeight)
    {
        N = n;
        Cap = cap;
        Seed = seed;
        Best = best;
        BruteMs = bruteMs;
        GreedyMs = greedyMs;
        Ratio = ratio;
        Price = price;
        MinWeight = minWeight;
    }
}