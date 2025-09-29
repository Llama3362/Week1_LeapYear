//Variables
Console.WriteLine("Please enter your name, followed by enter");
string name = Console.ReadLine();

Console.WriteLine("Please enter your age, followed by enter");
int age = Convert.ToInt32(Console.ReadLine());

int ageInFive = (age + 5);
Console.WriteLine($"Hello {name}, you will be {ageInFive} in 5 years");
Console.ReadLine();