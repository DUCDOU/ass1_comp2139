using assignment_1_comp2139_main.Models;

    public class PurchaseEvent
    {
        public int PurchaseId { get; set; }
        public Purchase Purchase { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }
    }
