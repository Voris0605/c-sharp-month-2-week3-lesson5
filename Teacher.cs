public class Teacher : Person
{
    private string? Expertise {get;set;}

    public Teacher(string f, string e, string p, string ex) : base(f, e, p)
    {
        Expertise = ex;
    }
    public override void Notify(string m)
    {
        System.Console.WriteLine($"Your class is expertised.");
    }
    public override string ShortInfo()
    {
        return $"{Expertise}";
    }
}