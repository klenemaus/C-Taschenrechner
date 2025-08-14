using System.Collections;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welche zwei Zahlen möchten Sie wählen?");

        Console.Write("Erste Zahl: ");
        string eingabe1 = Console.ReadLine();
        double zahl1 = Convert.ToDouble(eingabe1);

        Console.Write("Zweite Zahl: ");
        string eingabe2 = Console.ReadLine();
        double zahl2 = Convert.ToDouble(eingabe2);
        double ergebnis = 0;

        Console.WriteLine("Welchen Operator möchten Sie verwenden ? (+, -, *, /)");
        string operatorEingabe = Console.ReadLine();
        char op = operatorEingabe[0];


        switch (op)
        {
            case '+':
                ergebnis = zahl1 + zahl2;
                break;

            case '-':
                ergebnis = zahl1 - zahl2;
                break;

            case '*':
                ergebnis = zahl1 * zahl2;
                break;

            case '/':
                ergebnis = zahl1 / zahl2;
                break;

            default:
                Console.WriteLine("Ungültiger Operator. Bitte verwenden Sie +, -, * oder /.");
                return;
        }

        Console.WriteLine("Das Ergebnis ist: " + ergebnis);
        Console.WriteLine("Möchten Sie eine weitere Berechnung durchführen? (j/n)");
        Console.ReadLine();
        string antwort = Console.ReadLine().ToLower();
        if (antwort == "j")
        {
            Main(args); // Rekursiver Aufruf für eine neue Berechnung
        }
        else
        {
            Console.WriteLine("Danke für die Nutzung des Rechners!");
        }
    

    }
}