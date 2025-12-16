namespace laboratorium_4.Models
{
    public class CurrentDateTimeProvider : IDateTimeProvider
    {
        public DateTime Now() => DateTime.Now;
    }
}
