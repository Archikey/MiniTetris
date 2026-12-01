using System.Diagnostics;

string wall = "#";
string element = "@";

int weight = 16;
int height = 12;
string[,] border = new string[height, weight];

for (int i = 0; i < border.GetLength(0); i++)
{
    for (int j = 0; j < border.GetLength(1); j++)
    {
        string form = "";
        if (j < 1 || j > border.GetLength(1) - 2
        || i == 0 || i == border.GetLength(0) - 1)
        {
            form = wall;
        }
        else
        {
            form = " ";
        }
        border[i, j] = form;
    }
}

int counter = 0;


PrintArray(border);
Console.Clear();
Console.CursorVisible = false;
Console.SetCursorPosition(0, 0);

while (true)
{
    await CreateElement(element, border);
    CheckBottom(border);
    GameOver();


}

void PrintArray(string[,] border)
{
    var frame = new System.Text.StringBuilder();

    frame.AppendLine($"Counter: {counter}");

    for (int i = 0; i < border.GetLength(0); i++)
    {
        for (int j = 0; j < border.GetLength(1); j++)
        {
            frame.Append(border[i, j]);
        }

        if (i < border.GetLength(0) - 1)
            frame.AppendLine();
    }

    Console.SetCursorPosition(0, 0);
    Console.Write(frame.ToString());
}

async Task CreateElement(string element, string[,] border)
{
    int x = Random.Shared.Next(1, border.GetLength(1) - 1);
    int y = 1;

    Stopwatch timer = Stopwatch.StartNew();

    border[y, x] = element;

    while (true)
    {
        int prevX = x;
        int prevY = y;

        while (Console.KeyAvailable)
        {
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.LeftArrow:
                    if (x > 1 && border[y, x - 1] == " ")
                        x--;
                    break;

                case ConsoleKey.RightArrow:
                    if (x < border.GetLength(1) - 2 &&
                        border[y, x + 1] == " ")
                        x++;
                    break;
            }
        }

        if (timer.ElapsedMilliseconds >= 500)
        {
            if (y >= border.GetLength(0) - 2 ||
                border[y + 1, x] != " ")
            {
                border[prevY, prevX] = " ";
                border[y, x] = element;
                Console.SetCursorPosition(0, 0);
                PrintArray(border);
                break;
            }

            y++;
            timer.Restart();
        }

        if (prevX != x || prevY != y)
        {
            border[prevY, prevX] = " ";
            border[y, x] = element;

            Console.SetCursorPosition(0, 0);
            PrintArray(border);
        }

        await Task.Delay(10);
    }
}

void CheckBottom(string[,] border)
{
    int height = border.GetLength(0);
    int width = border.GetLength(1);

    for (int i = height - 2; i > 0; i--)
    {
        bool isFull = true;

        for (int j = 1; j < width - 1; j++)
        {
            if (border[i, j] == " ")
            {
                isFull = false;
                break;
            }
        }

        if (!isFull)
            continue;

        for (int row = i; row > 1; row--)
        {
            for (int j = 1; j < width - 1; j++)
            {
                border[row, j] = border[row - 1, j];
            }
        }

        for (int j = 1; j < width - 1; j++)
        {
            border[1, j] = " ";
        }

        counter++;
        i++;
    }

    PrintArray(border);
}

void GameOver()
{
    for (int j = 1; j < border.GetLength(1) - 1; j++)
    {
        if (border[1, j] != " ")
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("GAME OVER!");

            Console.ResetColor();
            Console.WriteLine($"Final score: {counter}");
            Console.WriteLine("Press any key to exit...");

            Console.CursorVisible = true;

            Console.ReadKey(true);
            Environment.Exit(0);
        }
    }
}