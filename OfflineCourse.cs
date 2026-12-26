public class OfflineCourse : Course
{
   public OfflineCourse(string t, decimal bp, int h) : base(t, bp, h) {}
    public override decimal CalculatePrice()
    {
        return BasePrice + (BasePrice * 0.15m);
    }

}