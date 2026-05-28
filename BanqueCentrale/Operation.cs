namespace BanqueCentrale
{
    public class Operation
    {
        public int Id { get; set; }
        public string design { get; set; } = string.Empty;
        public int NatureId { get; set; }
        public Nature nature { get; set; }
    }
}
