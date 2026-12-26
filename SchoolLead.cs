public class SchoolLead : Lead
{
    protected bool ParentConsent = false;

    public SchoolLead(bool p)
    {
        ParentConsent = p;
    }

    public override void AssignOwner(string m)
    {
        System.Console.WriteLine(m);
    }
    public override void MoveNextStatus()
    {
        System.Console.WriteLine("Needs a allow of Parents.");
        ParentConsent = true;
    }
}   