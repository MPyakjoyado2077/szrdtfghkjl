public class Book
{
    public string Title{get;set;}=string.Empty; 
    public string Author {get;set;}=string.Empty;
    public int Year{get;set;}
    public Book (string  title,string author,int year)
    {
        this.Title=title;
        this.Author=author;
        this.Year=year;
    }
    public string ToString()
    {
        return $"Название{Title} Автор:{Author} Год:{Year}"; 
    }
    public bool IsClassic()
    {int a=2026;
    int n=a-Year;
    if (n > 50)
        {
            return true;
        }
        else{return false;}
    }
}