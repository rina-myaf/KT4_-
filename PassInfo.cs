namespace AirlineTicketsApp
{
    public class PassengerInfo
    {
        public string PassengerName { get; set; }
        public string FlightNumber { get; set; }
        public string DepartureTime { get; set; }
        public string TicketClass { get; set; }

        public override string ToString()
        {
            return $"{PassengerName} | Рейс: {FlightNumber} | {DepartureTime} | {TicketClass}";
        }
    }
}