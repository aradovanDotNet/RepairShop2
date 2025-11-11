using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RepairShop2.Models;
using Microsoft.EntityFrameworkCore;

namespace RepairShop2.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _context;

    public HomeController(ILogger<HomeController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        int totalNumberOfTickets = (await _context.Ticket.ToListAsync()).Count;
        int numberOfCompletedTickets = (await _context.Ticket.Where(t => t.Completed).ToListAsync()).Count;
        int numberOfActiveTickets = totalNumberOfTickets - numberOfCompletedTickets;

        TicketStatisticsViewModel stats = new TicketStatisticsViewModel
        {
            TotalNumberOfTickets = totalNumberOfTickets,
            NumberOfCompletedTickets = numberOfCompletedTickets,
            NumberOfActiveTickets = numberOfActiveTickets
        };

        return View(stats);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
