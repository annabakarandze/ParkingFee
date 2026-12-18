Console.OutputEncoding = System.Text.Encoding.UTF8;

const int FreeMinutes = 15;
const int NightMinutes = 720;
const int WeekendDiscount = 50;
const int RegularDiscount = 10;
const int ElectricDiscount = 15;
const int MaxDiscount = 70;
const decimal MaxDailyFee = 20m;
const decimal NightFee = 3m;

Console.Write("vehicle type (1-4): ");
if (!int.TryParse(Console.ReadLine(), out int vehicleType))
{
    Console.WriteLine("all inputs must be integers");
    return;
}
if (vehicleType < 1 || vehicleType > 4)
{
    Console.WriteLine("vehicle type must be between 1 and 4");
    return;
}

Console.Write("weekday (1-7): ");
if (!int.TryParse(Console.ReadLine(), out int weekday))
{
    Console.WriteLine("all inputs must be integers");
    return;
}
if (weekday < 1 || weekday > 7)
{
    Console.WriteLine("weekday must be between 1 and 7");
    return;
}

Console.Write("parking duration (minutes): ");
if (!int.TryParse(Console.ReadLine(), out int minutes))
{
    Console.WriteLine("all inputs must be integers");
    return;
}
if (minutes < 1 || minutes > 1440)
{
    Console.WriteLine("parking duration must be between 1 and 1440 minutes");
    return;
}

Console.Write("regular customer (1-yes, 0-no): ");
if (!int.TryParse(Console.ReadLine(), out int regular))
{
    Console.WriteLine("all inputs must be integers");
    return;
}
if (regular != 0 && regular != 1)
{
    Console.WriteLine("regular customer value must be 1 or 0");
    return;
}

Console.Write("electric vehicle (1-yes, 0-no): ");
if (!int.TryParse(Console.ReadLine(), out int electric))
{
    Console.WriteLine("All inputs must be integers");
    return;
}
if (electric != 0 && electric != 1)
{
    Console.WriteLine("electric vehicle value must be 1 or 0");
    return;
}

string vehicleName = vehicleType switch
{
    1 => "Car",
    2 => "Motorcycle",
    3 => "Bus",
    4 => "Truck",
    _ => "Unknown"
};

decimal hourlyRate = vehicleType switch
{
    1 => 2.00m,
    2 => 1.00m,
    3 => 5.00m,
    4 => 7.00m,
    _ => 0m
};

int chargedHours = 0;
if (minutes > FreeMinutes)
{
    chargedHours = minutes / 60;
    if (minutes % 60 != 0)
    {
        chargedHours++;
    }
}

decimal basePrice = chargedHours * hourlyRate;

decimal nightFee = 0m;
if (minutes > NightMinutes)
{
    nightFee = NightFee;
}

bool isWeekend = weekday is 6 or 7;

int totalDiscount = 0;
if (isWeekend)
{
    totalDiscount += WeekendDiscount;
}
if (regular == 1)
{
    totalDiscount += RegularDiscount;
}
if (electric == 1 && vehicleType is 1 or 2)
{
    totalDiscount += ElectricDiscount;
}
if (totalDiscount > MaxDiscount)
{
    totalDiscount = MaxDiscount;
}

decimal finalPrice = (basePrice + nightFee) * (100 - totalDiscount) / 100m;
if (finalPrice > MaxDailyFee)
{
    finalPrice = MaxDailyFee;
}

Console.WriteLine();
Console.WriteLine($"vehicle: {vehicleName}");
Console.WriteLine($"day Type: {(isWeekend ? "Weekend" : "Weekday")}");
Console.WriteLine($"charged hours: {chargedHours}");
Console.WriteLine();
Console.WriteLine($"base price: {basePrice:F2} ₾");
Console.WriteLine($"night service fee: {nightFee:F2} ₾");
Console.WriteLine($"total discount: {totalDiscount}%");
Console.WriteLine();
Console.WriteLine($"final price: {finalPrice:F2} ₾");