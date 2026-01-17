public class Rectangle
{
    public  double Width{get;set;} 
        public double Height{get;set;} 
public Rectangle (double width, double height)
    {
        this.Width=width;
        this.Height=height;
    }
    public double GetArea()
    {
        return Width*Height;
    }
    public double GetPerimeter()
    {
        return (Width+Height)*2;
    }
    public bool IsSquare()
    {
        if (Width == Height)
        {
            return true;
        }
        else {return false;}
    }
}