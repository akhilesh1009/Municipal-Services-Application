namespace ST10281011_PROG7312_POE_PART_2.Models
{
    public class LocalEventsViewModel
    {
        public IEnumerable<LocalEvents> Events { get; set; }
        public IEnumerable<string> Categories { get; set; }
        public List<LocalEvents> RecommendedEvents { get; set; }

    }
}
