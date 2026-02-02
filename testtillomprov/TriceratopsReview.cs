using System;

namespace testtillomprov;

public class TriceratopsReview:DinoReview
{
     public TriceratopsReview()
    {
        DinoName=Console.ReadLine(); 
        Dinoweight=Random.Shared.Next(6000,12000); 
         SetGrade(); 
        WriteText(); 
    }
}
