namespace RepairShop2.Services
{
    public interface ITicketService
    {
        Task<List<Ticket>> GetAllTicketsAsync();
        Task<List<Ticket>> GetCompletedTicketsAsync();
        Task<List<Ticket>> GetActiveTicketsAsync();
        Task<Ticket> GetTicketByIdAsync(int? id);
        Task CreateTicketAsync(Ticket ticket);
        Task UpdateTicketAsync(Ticket ticket);
        Task DeleteTicketAsync(Ticket ticket);
    }
}