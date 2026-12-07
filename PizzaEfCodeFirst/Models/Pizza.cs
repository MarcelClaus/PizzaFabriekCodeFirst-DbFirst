namespace PizzaEfCodeFirst.Models
{
    public class Pizza
    {
        // Deze klasse wordt omgezet

        public int PizzaId { get; set; }
        public string PizzaNaam { get; set; } = string.Empty;
        public decimal Verkoopprijs { get; set; }
        public bool Vegetarisch { get; set; }
        public bool Pikant { get; set; }
        public string? Beschrijving { get; set; }
    }

}
