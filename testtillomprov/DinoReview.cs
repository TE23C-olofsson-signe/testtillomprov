namespace testtillomprov;

public class DinoReview
{
     public string DinoName; 
    public string Dinodescription; 
    public int Dinoweight; 
    public int Grade; 
    public string ReviewText; 

    public void SetGrade()
    {
        Console.WriteLine("Skriv ett nummer mellan 1-5");
        string set=Console.ReadLine(); 
        int grade=0; 
        int.TryParse(set,out  grade); 
        if (grade>=1&&grade<=5)
        {
            grade=grade; 
        }
        else
        {
            Console.WriteLine("Skriv ett numer mellan 1-5");
        }
      
    }
    public void WriteText()
    {
        Console.WriteLine("Skriv en recesiontext");
        string text=Console.ReadLine(); 

        if (!string.IsNullOrWhiteSpace(text))
        {
            ReviewText=text; 
        }
        else
        {
            Console.WriteLine("Skriv en recesion");
        }

    }
    public string GetReview()
    {
        return $"Betyg;  {Grade}/5-{ReviewText}";  
    }
}
