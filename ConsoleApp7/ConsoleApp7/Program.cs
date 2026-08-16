using System;
using System.Linq;
using System.Numerics;

class Program
{
    static readonly string[] Hundreds = { "", "сто", "двести", "триста", "четыреста", "пятьсот", "шестьсот", "семьсот", "восемьсот", "девятьсот" };
    static readonly string[] MaleTwo = BuildTwo(new[] { "", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять" });
    static readonly string[] FemaleTwo = BuildTwo(new[] { "", "одна", "две", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять" });
    static readonly (string One, string Few, string Many, bool Female)[] Groups =
    {
        ("миллиард", "миллиарда", "миллиардов", false),
        ("миллион", "миллиона", "миллионов", false),
        ("тысяча", "тысячи", "тысяч", true),
        ("рубль", "рубля", "рублей", false)
    };

    static void Main()
    {
        BigInteger.TryParse((Console.ReadLine() ?? "").Replace(" ", ""), out BigInteger input);
        bool negative = input < 0;
        BigInteger x = BigInteger.Abs(input);
        int tooBig = Convert.ToInt32(x > 999_999_999_999);
        int[] values = { (int)BigInteger.Min(999, x / 1_000_000_000), (int)(x / 1_000_000 % 1000), (int)(x / 1_000 % 1000), (int)(x % 1000) };
        string[] parts = new string[4];
        for (int i = 0; i < 4; i++)
        {
            int visible = Convert.ToInt32(values[i] > 0 || i == 3);
            string words = Group(values[i], Groups[i].Female);
            string unit = Plural(values[i], Groups[i].One, Groups[i].Few, Groups[i].Many);
            parts[i] = new[] { "", (words + " " + unit).Trim() }[visible];
        }
        string sign = new[] { "", "минус " }[Convert.ToInt32(negative)];
        string zero = new[] { "", "ноль " }[Convert.ToInt32(x.IsZero)];
        string body = string.Join(" ", string.Join(" ", parts).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        string normal = sign + zero + body;
        string error = "Поддерживаются числа только до 999 999 999 999";
        Console.WriteLine(new[] { normal, error }[tooBig]);
    }

    static string Group(int value, bool female)
    {
        var two = new[] { MaleTwo, FemaleTwo }[Convert.ToInt32(female)];
        return (Hundreds[value / 100] + " " + two[value % 100]).Trim();
    }

    static string Plural(int value, string one, string few, string many)
    {
        int last = value % 10;
        int lastTwo = value % 100;
        int teen = Convert.ToInt32(lastTwo >= 11 && lastTwo <= 14);
        int oneIndex = Convert.ToInt32(last == 1 && teen == 0);
        int fewIndex = Convert.ToInt32(last >= 2 && last <= 4 && teen == 0);
        return new[] { many, one, few }[oneIndex + fewIndex * 2];
    }

    static string[] BuildTwo(string[] units)
    {
        string[] teens = { "десять", "одиннадцать", "двенадцать", "тринадцать", "четырнадцать", "пятнадцать", "шестнадцать", "семнадцать", "восемнадцать", "девятнадцать" };
        string[] tens = { "", "", "двадцать", "тридцать", "сорок", "пятьдесят", "шестьдесят", "семьдесят", "восемьдесят", "девяносто" };
        return Enumerable.Range(0, 100).Select(i =>
        {
            int t = i / 10;
            int u = i % 10;
            int unitOnly = Convert.ToInt32(i < 10);
            int teen = Convert.ToInt32(i >= 10 && i < 20);
            int tensOnly = Convert.ToInt32(i >= 20);
            string teenWord = teens[Math.Max(0, Math.Min(i - 10, 9))];
            string tensWord = (tens[t] + " " + units[u]).Trim();
            return new[] { "", units[u], teenWord, tensWord }[unitOnly + teen * 2 + tensOnly * 3];
        }).ToArray();
    }
}