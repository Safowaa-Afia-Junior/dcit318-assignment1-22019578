Console.Write("Enter your age: ");
int age = Convert.ToInt32(Console.ReadLine());

if (age >= 65 || age <= 12)
{
    Console.WriteLine("Ticket price: GHC 7");
}
else
{
    Console.WriteLine("Ticket price: GHC 10");
}