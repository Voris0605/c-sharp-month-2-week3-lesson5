public abstract class Person : EntityBase
{
    private string FullName {get;set;} = string.Empty;
    private string Email {get;set;} = string.Empty;
    private string Phone {get;set;} = string.Empty;

    public Person(string f, string e, string p)
    {
        FullName = f;
        Email = e;
        Phone = p;
    }

    public abstract void Notify(string m);
    public override void Validate()
    {
        System.Console.WriteLine($"Email: {Email} - Fullname: {FullName}.");
        IsActive = true;
    }
    public virtual string ShortInfo()
    {
        return $"{FullName} \n{Email} \n{Phone}";
    }
}