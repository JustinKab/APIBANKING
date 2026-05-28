namespace BanqueCentrale
{
    public class Mouvement
    {
        public int Id { get; set; }
        public double montant { get; set; }
        public string unitMon { get; set; } = string.Empty;
        public DateTime datOp { get; set; } = DateTime.Now;
        public int CompteId { get; set; }
        public int OperationId { get; set; }
        public Compte compte { get; set; }
        public Operation operation { get; set; }
    }
}
