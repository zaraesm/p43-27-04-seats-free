class Program
{
    // Размеры двумерного массива: plan.GetLength(0) — сколько рядов, plan.GetLength(1) — сколько мест в ряду.
    // Индексы идут с 0, а ряды и места для людей нумеруются с 1.

    // 1) Сколько свободных мест ('.') в ряду с индексом row.
    // Пример: ряд "XX.#X.X" → 2
    static int FreeInRow(char[,] plan, int row)
    {
       if (plan == null || row < 0 || row >= plan.GetLength(0))
        return 0;
        int count = 0;
        int cols = plan.GetLength(1);

        for (int c = 0; c < cols; c++)
        {
            if (plan[row, c] == '.')
                count++;
        }

        return count;
    }

    // 2) Сколько свободных мест во всём классе.
    static int FreeTotal(char[,] plan)
    {
       if (plan == null)
        return 0;
        int rows = plan.GetLength(0);
        int total = 0;

        for (int r = 0; r < rows; r++)
            total += FreeInRow(plan, r);

        return total;
    }

    // 3) Первые два свободных места рядом в одном ряду, чтобы команда села вместе.
    //    Ряды просматриваются по порядку, в ряду — слева направо. Через проход '#' места не рядом.
    // Пример: "ряд 3, места 6 и 7"; если таких мест нет — "нет"
    static string FindPair(char[,] plan)
    {
      if (plan == null)
            return "нет";

        int rows = plan.GetLength(0);
        int cols = plan.GetLength(1);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols - 1; c++)
            {
                if (plan[r, c] == '.' && plan[r, c + 1] == '.')
                    return $"ряд {r + 1}, места {c + 1} и {c + 2}";
            }
        }
        return "нет";
    }

    // 4) Ряд с индексом row для печати: номер ряда, " | " и клетки через пробел.
    // Пример: PlanLine(plan, 0) → "1 | X X . # X . X"
    static string PlanLine(char[,] plan, int row)
    {
        if (plan == null || row < 0 || row >= plan.GetLength(0))
        return "";
        int cols = plan.GetLength(1);
        string[] cells = new string[cols];

        for (int c = 0; c < cols; c++)
            cells[c] = plan[row, c].ToString();

        return $"{row + 1} | {string.Join(" ", cells)}";
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        char[,] plan = ClassRoom.Plan;

        Check("FreeInRow(ряд 1)", FreeInRow(plan, 0), 2);
        Check("FreeInRow(ряд 4)", FreeInRow(plan, 3), 4);
        Check("FreeInRow(\"XX#X\")", FreeInRow(ClassRoom.FromRows("XX#X"), 0), 0);

        Check("FreeTotal(класс)", FreeTotal(plan), 14);
        Check("FreeTotal(\"..\", \"X.\", \"#.\")", FreeTotal(ClassRoom.FromRows("..", "X.", "#.")), 4);

        Check("FindPair(класс)", FindPair(plan), "ряд 3, места 6 и 7");
        Check("FindPair(\"X..\")", FindPair(ClassRoom.FromRows("X..")), "ряд 1, места 2 и 3");
        Check("FindPair(\".#.\")", FindPair(ClassRoom.FromRows(".#.")), "нет");
        Check("FindPair(\"X.\", \".X\")", FindPair(ClassRoom.FromRows("X.", ".X")), "нет");
        Check("FindPair(\".X\", \".X\")", FindPair(ClassRoom.FromRows(".X", ".X")), "нет");

        Check("PlanLine(ряд 1)", PlanLine(plan, 0), "1 | X X . # X . X");
        Check("PlanLine(ряд 5)", PlanLine(plan, 4), "5 | . . X # X . .");

        Console.WriteLine();
        Console.WriteLine("Схема класса:");
        for (int r = 0; r < plan.GetLength(0); r++)
            Console.WriteLine($"{PlanLine(plan, r)}   свободно {FreeInRow(plan, r)}");
        Console.WriteLine($"Всего свободно: {FreeTotal(plan)}");
        Console.WriteLine($"Команде сесть вместе: {FindPair(plan)}");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
