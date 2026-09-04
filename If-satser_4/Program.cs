// ==============================
// IF / ELSE IF / ELSE
// ==============================

// If-statements används för att köra olika kod
// beroende på om ett villkor är true eller false.

Console.Write("Enter your name: ");
string name = Console.ReadLine();

// Console.WriteLine("Denna rad körs alltid i början!");

if (name == "fredrik")
{
    Console.WriteLine("Du heter Fredrik!");
}
else if (name == "anders")
{
    Console.WriteLine("Du heter Anders!");
}
else if (name == "kalle")
{
    Console.WriteLine("Du heter Kalle!");
}
else
{
    Console.WriteLine("Du heter varken Fredrik eller Anders eller Kalle!");
}

// Console.WriteLine("Denna rad körs alltid på slutet!");


// ==============================
// MULTIPLE IF STATEMENTS
// ==============================

// Det är skillnad på flera separata if-satser
// och en sammanhängande if / else if-kedja.

// if (5 + 2 == 7)
// {
//     Console.WriteLine("Sju");
// }
//
// else if (9 + 2 == 11)
// {
//     Console.WriteLine("Elva");
// }

// Med else if fortsätter programmet bara kontrollera
// nästa villkor om det tidigare villkoret var false.


// ==============================
// SWITCH
// ==============================

// Switch kan användas som ett alternativ till flera
// if / else if när samma variabel jämförs mot flera värden.

// switch (name)
// {
//     case "fredrik":
//         Console.WriteLine("Du heter Fredrik!");
//         break;
//
//     case "anders":
//         Console.WriteLine("Du heter Anders!");
//         break;
//
//     case "kalle":
//         Console.WriteLine("Du heter Kalle!");
//         break;
//
//     default:
//         Console.WriteLine("Du heter varken Fredrik eller Anders eller Kalle!");
//         break;
// }


// ==============================
// TERNARY OPERATOR
// ==============================

// Ternary operator är ett kortare sätt att skriva
// en enkel if / else.
//
// Syntax:
// condition ? valueIfTrue : valueIfFalse

Console.WriteLine("\nTernary operator:");

string lastName;

if (name == "fredrik")
{
    lastName = "johansson";
}
else
{
    lastName = "unknown";
}

// Samma sak hade kunnat skrivas med ternary operator:
//
// string lastName = name == "fredrik" ? "johansson" : "unknown";


// ==============================
// TERNARY OPERATOR EXAMPLES
// ==============================

// Console.WriteLine(lastName);

// Console.WriteLine(2 < 5 ? "yes" : "no");

// int x = -5;
// Console.WriteLine("x är " + (x >= 0 ? "positivt" : "negativt"));


// ==============================
// TERNARY OPERATOR WITH TEXT
// ==============================

// Ternary operator kan också vara användbar när
// text ska ändras beroende på ett värde.

int numberOfCookies = 1;

Console.WriteLine(
    "\nDu har " +
    numberOfCookies +
    (numberOfCookies == 1 ? " kaka" : " kakor")
);