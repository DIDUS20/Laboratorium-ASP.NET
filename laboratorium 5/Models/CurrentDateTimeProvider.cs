namespace laboratorium_5.Models
{
    public class CurrentDateTimeProvider : IDateTimeProvider
    {
        public DateTime Now() => DateTime.Now;
    }
}
