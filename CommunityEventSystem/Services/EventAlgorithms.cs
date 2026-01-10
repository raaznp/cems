using CommunityEventSystem.Models;

namespace CommunityEventSystem.Services
{
    public static class EventAlgorithms
    {
        // Custom Merge Sort implementation (LO3: Data Structures & Algorithms)
        // Sorts events by Date. Default is Ascending (Oldest -> Newest).
        public static List<Event> SortEventsByDate(List<Event> events, bool descending = false)
        {
            if (events.Count <= 1) return events;
            
            var mid = events.Count / 2;
            var left = SortEventsByDate(events.Take(mid).ToList(), descending);
            var right = SortEventsByDate(events.Skip(mid).ToList(), descending);
            
            return Merge(left, right, descending);
        }

        private static List<Event> Merge(List<Event> left, List<Event> right, bool descending)
        {
            var result = new List<Event>();
            int i = 0, j = 0;
            while (i < left.Count && j < right.Count)
            {
                bool condition = descending 
                    ? left[i].StartDate >= right[j].StartDate 
                    : left[i].StartDate <= right[j].StartDate;

                if (condition)
                    result.Add(left[i++]);
                else
                    result.Add(right[j++]);
            }
            result.AddRange(left.Skip(i));
            result.AddRange(right.Skip(j));
            return result;
        }

        // Weighted Search Algorithm
        // Priorities: Title > Category > Activity > Venue > Description
        public static List<Event> SearchEvents(List<Event> events, string query, List<Venue> allVenues)
        {
            if (string.IsNullOrWhiteSpace(query)) return events;

            var terms = query.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var scoredEvents = new List<(Event Evt, int Score)>();

            foreach (var evt in events)
            {
                int score = 0;

                foreach (var term in terms)
                {
                    // 1. Title (Highest Priority)
                    if (evt.Title.Contains(term, StringComparison.OrdinalIgnoreCase)) score += 10;

                    // 2. Category
                    if (evt.Category.Contains(term, StringComparison.OrdinalIgnoreCase)) score += 8;

                    // 3. Activity
                    if (evt.Activities.Any(a => a.Name.Contains(term, StringComparison.OrdinalIgnoreCase))) score += 6;

                    // 4. Venue
                    // Find venue names for this event
                    foreach (var venueId in evt.VenueIds)
                    {
                        var venueName = allVenues.FirstOrDefault(v => v.Id == venueId)?.Name;
                        if (!string.IsNullOrEmpty(venueName) && venueName.Contains(term, StringComparison.OrdinalIgnoreCase))
                        {
                            score += 4;
                            break; // Count once per term
                        }
                    }

                    // 5. Description (Lowest Priority)
                    if (evt.Description.Contains(term, StringComparison.OrdinalIgnoreCase)) score += 2;
                }

                if (score > 0)
                {
                    scoredEvents.Add((evt, score));
                }
            }

            // Return events sorted by score descending
            return scoredEvents.OrderByDescending(x => x.Score).Select(x => x.Evt).ToList();
        }
    }
}
