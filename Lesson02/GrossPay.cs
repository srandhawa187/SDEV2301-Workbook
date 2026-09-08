Console.WriteLine($"Hourly Rate: ");
string inputRate = Console.ReadLine() ?? "no input";
decimal rate = decimal.Parse(inputRate); // all returned input is string.
Console.Write($"Hours worked: ");
string inputHours = Console.ReadLine() ?? "no input";
decimal hours = decimal.Parse(inputHours);

Console.Write($"You have worked {hours} hours at ${rate} for total pay of ${hours * rate}"); 
//How to round to 2 decimals. 
// Should you use double or decimal.
// writeline vs write