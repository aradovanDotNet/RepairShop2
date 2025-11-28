using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace RepairShop2.Services
{
    public class TicketService : ITicketService
    {
        private readonly AppDbContext _context;

        public TicketService(AppDbContext context)
        {
            _context = context;
        }
        public Task<List<Ticket>> GetAllTicketsAsync()
        {
            return _context.Ticket.ToListAsync();
        }
        
        public Task<List<Ticket>> GetCompletedTicketsAsync()
        {
            return _context.Ticket.Where(t => t.Completed).ToListAsync();
        }
        
        public Task<List<Ticket>> GetActiveTicketsAsync()
        {
            return _context.Ticket.Where(t => !t.Completed).ToListAsync();
        }
        public Task<Ticket> GetTicketByIdAsync(int? id)
        {
            return _context.Ticket.FirstOrDefaultAsync(m => m.Id == id);
        }
        
        public Task CreateTicketAsync(Ticket ticket)
        {
            _context.Add(ticket);
            return _context.SaveChangesAsync();
        }

        public async Task UpdateTicketAsync(Ticket ticket)
        {
            _context.Update(ticket); 
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTicketAsync(Ticket ticket)
        {
            _context.Ticket.Remove(ticket);
            await _context.SaveChangesAsync();
        }
    }
}                   