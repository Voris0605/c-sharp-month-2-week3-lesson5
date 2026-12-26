public enum LeadStatus
{
    New,
    Contacted,
    Qualified,
    Rejected
}


public abstract class Lead : EntityBase
{
    protected string Source {get;set;} = string.Empty;

    protected LeadStatus Status {get;set;}

    public Lead() {}

    public Lead(string s)
    {
        Source = s;
    } 
    public virtual void MoveNextStatus()
    {
        System.Console.WriteLine("Status");
    }
    public abstract void AssignOwner(string m);

    public override void Validate()
    {
        IsActive = true;
    }
}