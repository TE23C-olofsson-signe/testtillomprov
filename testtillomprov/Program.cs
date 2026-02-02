using System.Net.WebSockets;
using testtillomprov;

Console.WriteLine("Hur många dinosaurer vill du recencera");

bool succes = false;
string stake = "";
int ar = 0;

while (!succes)
{
    stake = Console.ReadLine();
    int.TryParse(stake, out ar);
    if (ar > 0)
    {
        Console.WriteLine($"du skriver {ar} resesioner");
        succes = true;
    }
    else
    {
        Console.WriteLine("Skriv något högre än noll");
    }
}

Random random = new Random();
List<string> review = [];

int a = 0;

while (a != ar)
{

    if (random.Next(2) == 0)
    {
        Console.WriteLine("Du skriver en tyrannosaurusReview");
        TyrannosaurusReview se = new();
        review.Add(se.GetReview());
        a++;
    }
    else
    {
        Console.WriteLine("Du skriver en triceratopsReview");
        TriceratopsReview re = new();
        review.Add(re.GetReview());
        a++;
    }

    

}