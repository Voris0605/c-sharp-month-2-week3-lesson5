public abstract class Course : EntityBase
{
    protected string Title {get;set;} = string.Empty;
    protected decimal BasePrice {get;set;}
    protected int Hours {get;set;}
    public Course() {}
    public Course(string t, decimal bp, int h)
    {
        Title = t;
        BasePrice = bp;
        Hours = h;
    }
    public abstract decimal CalculatePrice();
    public override void Validate()
    {
        System.Console.WriteLine("To your wallet added money.");
    }
}