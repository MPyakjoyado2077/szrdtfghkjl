using System;
public class Car
{
    public string Mark{get;set;}=string.Empty;
    public int PublYear{get;set;}
    public double Probeg{get;set;}
    public Car(string mark,int publYear,double probeg)
    {
        this.Mark=mark;
        this.PublYear=publYear;
        this.Probeg=probeg;

    }
    public void ShowInfo()
    {
        System.Console.WriteLine($"марка:{Mark} год:{PublYear} пробег:{Probeg}");
    }
    public bool IsOld()
    {int n=2026;
    int b=n-PublYear;
        if (b > 10)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}