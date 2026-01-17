public class Employee
{
    public string Name{get;set;}=string.Empty;
    public double Zarpl{get;set;}
    public Employee(string name,double zarp)
    {
        this.Name=name;
        this.Zarpl=zarp;
    }
    public void IncreaseSalary(double percent)
    { double ll=Zarpl*percent/100;
    Zarpl+=ll;

    }
    public void ShowInfo()
    {
        System.Console.WriteLine($"Имя:{Name}.Зарплата:{Zarpl}");
    }
}