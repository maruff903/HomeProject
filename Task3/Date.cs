namespace Task3;

public class Date
{
    
    private int Day { get; set; }
    private int Month { get; set; }
    private int Year { get; set; }

    
    public Date()
    {
        Day = 1;
        Month = 1;
        Year = 2000;
    }

    
    public Date(int day)
    {
        Day = day;
        Month = 1;
        Year = 2000;
    }

    
    public Date(int day, int month)
    {
        Day = day;
        Month = month;
        Year = 2000;
    }

   
    public Date(int day, int month, int year)
    {
        Day = day;
        Month = month;
        Year = year;
    }

  
    public void SetDate(int day, int month, int year)
    {
        Day = day;
        Month = month;
        Year = year;
    }

    
    public int GetDay()
    {
        return Day;
    }

    public int GetMonth()
    {
        return Month;
    }

    public int GetYear()
    {
        return Year;
    }

    
    public override string ToString()
    {
        return $"{Day:D2}/{Month:D2}/{Year:D4}";
    }
}
