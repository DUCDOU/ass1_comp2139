using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using assignment_1_comp2139_main.Data;
using assignment_1_comp2139_main.Models;

namespace Assignment_1.Controllers
{
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TicketController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Add Index action for browsing all events
        public async Task<IActionResult> Index(int? categoryId)
        {
            var events = _context.Events.Include(e => e.Category).AsQueryable();

            if (categoryId.HasValue)
            {
                events = events.Where(e => e.CategoryId == categoryId.Value);
            }

            events = events.OrderBy(e => e.EventDate);

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.CurrentCategory = categoryId;

            return View(await events.ToListAsync());
        }

        // Add Create actions for event management
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event eventItem)
        {
            // Remove validation for navigation properties
            ModelState.Remove("Category");
            ModelState.Remove("PurchaseEvents");

            if (ModelState.IsValid)
            {
                try
                {
                    // Fix DateTime timezone issue
                    if (eventItem.EventDate.Kind == DateTimeKind.Unspecified)
                    {
                        eventItem.EventDate = DateTime.SpecifyKind(eventItem.EventDate, DateTimeKind.Local).ToUniversalTime();
                    }

                    eventItem.PurchaseEvents = new List<PurchaseEvent>();
                    _context.Add(eventItem);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error creating event: " + ex.Message);
                }
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(eventItem);
        }

        // Update event
        public async Task<IActionResult> Edit(int id)
        {
            var evt = await _context.Events.FindAsync(id);
            if (evt == null)
                return NotFound();

            ViewBag.Categories = _context.Categories.ToList();
            return View(evt);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event eventItem)
        {
            if (id != eventItem.EventId)
                return NotFound();

            // Remove validation for navigation properties
            ModelState.Remove("Category");
            ModelState.Remove("PurchaseEvents");

            if (ModelState.IsValid)
            {
                try
                {
                    // Fix DateTime timezone issue
                    if (eventItem.EventDate.Kind == DateTimeKind.Unspecified)
                    {
                        eventItem.EventDate = DateTime.SpecifyKind(eventItem.EventDate, DateTimeKind.Local).ToUniversalTime();
                    }

                    _context.Update(eventItem);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Events.Any(e => e.EventId == eventItem.EventId))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(eventItem);
        }

        // Delete event
        public async Task<IActionResult> Delete(int id)
        {
            var evt = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (evt == null)
                return NotFound();

            return View(evt);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evt = await _context.Events.FindAsync(id);
            if (evt == null)
                return NotFound();

            _context.Events.Remove(evt);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // Enhanced Buy action (keep original structure)
        public async Task<IActionResult> Buy(int id)
        {
            var evt = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (evt == null)
                return NotFound();

            return View(evt);
        }

         // Enhanced Search action with all filters from the view
        public async Task<IActionResult> Search(string keyword, int? categoryId, string availability, 
            DateTime? startDate, DateTime? endDate, string sortBy)
        {
            // Pass all filter values to ViewBag for form persistence
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;
            ViewBag.Availability = availability;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.SortBy = sortBy;

            // Only perform search if user submitted at least one filter
            if (!string.IsNullOrEmpty(keyword) || categoryId.HasValue || !string.IsNullOrEmpty(availability) 
                || startDate.HasValue || endDate.HasValue)
            {
                var result = _context.Events.Include(e => e.Category).AsQueryable();

                // Keyword search - search in title and category name
                if (!string.IsNullOrEmpty(keyword))
                {
                    result = result.Where(e => e.Title.Contains(keyword) || e.Category.Name.Contains(keyword));
                }

                // Category filter
                if (categoryId.HasValue)
                {
                    result = result.Where(e => e.CategoryId == categoryId.Value);
                }

                // Availability filter
                if (!string.IsNullOrEmpty(availability))
                {
                    if (availability == "available")
                        result = result.Where(e => e.AvailableTickets > 0);
                    else if (availability == "soldout")
                        result = result.Where(e => e.AvailableTickets == 0);
                }

                // Date range filters
                if (startDate.HasValue)
                {
                    // Convert to UTC for comparison if needed
                    var startDateUtc = startDate.Value.Kind == DateTimeKind.Unspecified 
                        ? DateTime.SpecifyKind(startDate.Value, DateTimeKind.Local).ToUniversalTime()
                        : startDate.Value.ToUniversalTime();
                    
                    result = result.Where(e => e.EventDate >= startDateUtc);
                }

                if (endDate.HasValue)
                {
                    // Convert to UTC and add one day to include events on the end date
                    var endDateUtc = endDate.Value.Kind == DateTimeKind.Unspecified 
                        ? DateTime.SpecifyKind(endDate.Value.AddDays(1), DateTimeKind.Local).ToUniversalTime()
                        : endDate.Value.AddDays(1).ToUniversalTime();
                    
                    result = result.Where(e => e.EventDate < endDateUtc);
                }

                // Apply sorting
                switch (sortBy?.ToLower())
                {
                    case "title":
                        result = result.OrderBy(e => e.Title);
                        break;
                    case "price":
                        result = result.OrderBy(e => e.TicketPrice);
                        break;
                    case "date":
                    default:
                        result = result.OrderBy(e => e.EventDate);
                        break;
                }

                return View(await result.ToListAsync());
            }

            // Return null model 
            return View((IEnumerable<Event>)null);
        }

        // Enhanced ConfirmPurchase (keep original approach, add guest info)
        [HttpPost]
        public async Task<IActionResult> ConfirmPurchase(int id, int quantity, string guestName, string guestEmail)
        {
            var evt = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (evt == null)
                return NotFound();

            // Validate guest information
            if (string.IsNullOrEmpty(guestName) || string.IsNullOrEmpty(guestEmail))
            {
                ModelState.AddModelError("", "Please provide your name and email.");
                return View("Buy", evt);
            }

            // Original quantity validation logic
            if (quantity > evt.AvailableTickets)
            {
                ModelState.AddModelError("", "Not enough tickets available.");
                return View("Buy", evt);
            }

            // Create purchase record (assignment requirement)
            var purchase = new Purchase
            {
                GuestName = guestName,
                GuestEmail = guestEmail,
                PurchaseDate = DateTime.UtcNow, // Use UTC for PostgreSQL
                TotalCost = evt.TicketPrice * quantity
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            // Link purchase to event
            var purchaseEvent = new PurchaseEvent
            {
                PurchaseId = purchase.PurchaseId,
                EventId = id
            };
            _context.PurchaseEvents.Add(purchaseEvent);

            // Original ticket update logic
            evt.AvailableTickets -= quantity;
            await _context.SaveChangesAsync();

            // Enhanced success message with purchase details
            ViewBag.Message = "Purchase successful!";
            ViewBag.Purchase = purchase;
            ViewBag.Event = evt;
            ViewBag.Quantity = quantity;

            return View("Confirmation");
        }
    }
}