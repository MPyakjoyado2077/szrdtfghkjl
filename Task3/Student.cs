public class Student
{
    public string Name{get;set;}=string.Empty;
    public int Age{get;set;}
    public Student(string name,int age)
    {
        this.Name=name;
        this.Age=age;
    }
    public bool IsAdult()
    {
        if (Age >= 18)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
