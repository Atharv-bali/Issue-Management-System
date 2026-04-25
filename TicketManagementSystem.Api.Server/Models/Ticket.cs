namespace TicketManagementSystem.Api.Server.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public TicketPriority Priority { get; set; } =  TicketPriority.Low;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public enum TicketStatus 
        {
            Open,
            InProgress,
            Resolved
        }
        public enum TicketPriority
        {
            Low,
            Medium, 
            High
        }
    }
}
