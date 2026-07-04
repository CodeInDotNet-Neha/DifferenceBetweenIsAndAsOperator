// See https://aka.ms/new-console-template for more information
Console.WriteLine("Difference between is and as operators");

object numbers = "123";
bool checkNumbersIsString = numbers is string; 
if (checkNumbersIsString)
{
    numbers = numbers as string;
    Console.WriteLine("Numbers converted to string");
}
