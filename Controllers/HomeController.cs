using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RepairShop2.Models;
using Microsoft.EntityFrameworkCore;

namespace RepairShop2.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly ITicketService _ticketService;

    public HomeController(ILogger<HomeController> logger, ITicketService ticketService)
    {
        _logger = logger;
        _ticketService = ticketService;
    }

    public async Task<IActionResult> Index()
    {
        int totalNumberOfTickets = (await _ticketService.GetAllTicketsAsync()).Count;
        int numberOfCompletedTickets = (await _ticketService.GetCompletedTicketsAsync()).Count;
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
