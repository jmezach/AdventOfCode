int min = 0;
int max = 99;
int position = 50;

Console.WriteLine($"Starting Position: {position}");

int numberOfTimesZero = 0;

await foreach (var instruction in File.ReadLinesAsync("input.txt"))
{
    char direction = instruction[0];
    int value = int.Parse(instruction[1..]);

    if (direction == 'L')
    {
        position -= value;
        while (position < min) position = max + 1 - (min - position);
        Console.WriteLine($"Moving Left by {value} to position {position}");
    }
    else if (direction == 'R')
    {
        position += value;
        while (position > max) position = min + (position - (max + 1));
        Console.WriteLine($"Moving Right by {value} to position {position}");
    }

    if (position == 0)
    {
        numberOfTimesZero++;
        Console.WriteLine($"Reached position 0, count: {numberOfTimesZero}");
    }
}

Console.WriteLine($"Final Position: {position}");
Console.WriteLine($"Number of times position 0 was reached: {numberOfTimesZero}");