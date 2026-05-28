namespace BanqueCentrale
{
    public class Compte
    {
        public int Id { get; set; }
        public int numCpte { get; set; }
        public string typCpte { get; set; }
        public int ClientId { get; set; }
        public Client client { get; set; }
    }
}
