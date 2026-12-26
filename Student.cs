using System.Text.RegularExpressions;

public class Student : Person
{
    private string? GroupName {get;set;}

    public Student(string f, string e, string p, string g) : base(f, e, p)
    {
        GroupName = g;
    }
    public override void Notify(string m)
    {
        System.Console.WriteLine($"You added to the {GroupName} group.");
    }
    public override string ShortInfo()
    {
        return $"{GroupName}";
    }
}