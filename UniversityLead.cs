public class UniversityLead : Lead
{
    protected bool StudentIdProvider = false;

    public UniversityLead(bool s)
    {
        StudentIdProvider = s;
    }

    public override void AssignOwner(string m)
    {
        System.Console.WriteLine(m);
    }
    public override void MoveNextStatus()
    {
        System.Console.WriteLine("Needs red attestation.");
        StudentIdProvider = true;
    }
}