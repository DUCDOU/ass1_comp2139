using System;
using System.Collections.Generic;
using assignment_1_comp2139_main.Models;

public class Event
{
    public int EventId { get; set; }
    public string Title { get; set; }
    public DateTime EventDate { get; set; }
    public decimal TicketPrice { get; set; }
    public int AvailableTickets { get; set; }
    public int CategoryId { get; set; }
    
    // Make these optional for model binding
    public Category? Category { get; set; }
    public ICollection<PurchaseEvent>? PurchaseEvents { get; set; }
}