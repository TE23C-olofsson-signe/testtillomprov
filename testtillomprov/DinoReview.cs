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
        if (grade>1&&grade<5)
        {
            Grade=grade; 
        }
      
    }
    public void WriteText()
    {
        
    }
    public string GetReview()
    {
        return ReviewText; 
    }
}
