namespace testtillomprov;

public class TyrannosaurusReview:DinoReview
{
  public TyrannosaurusReview()
    {
        DinoName=Console.ReadLine(); 
        Dinoweight=Random.Shared.Next(4500,8000); 
        SetGrade(); 
        WriteText(); 
    }
}
