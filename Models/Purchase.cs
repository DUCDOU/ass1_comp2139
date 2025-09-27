namespace assignment_1_comp2139_main.Models
{
    public class Purchase
    {
        public int PurchaseId { get; set; }
        public string GuestName { get; set; }
        public string GuestEmail { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.Now;
        public decimal TotalCost { get; set; }
        public ICollection<PurchaseEvent> PurchaseEvents { get; set; }
    }
}