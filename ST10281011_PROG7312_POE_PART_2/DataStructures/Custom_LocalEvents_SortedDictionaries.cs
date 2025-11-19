using ST10281011_PROG7312_POE_PART_2.Models;
using System;
using System.Collections;
using System.Collections.Generic;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{
    //Custom  Sorted Dictionary to store LocalEvents.
    public class Custom_LocalEvents_SortedDictionaries
    {
        // Stores events by their start date
        private SortedList<DateTime, List<LocalEvents>> LocalEvents;

        public Custom_LocalEvents_SortedDictionaries()
        {
            LocalEvents = new SortedList<DateTime, List<LocalEvents>>();
        }

        // Add a new event to the collection
        public void Add(LocalEvents events)
        {
            if (LocalEvents.ContainsKey(events.StartDate))
            {
                LocalEvents[events.StartDate].Add(events);
            }
            else
            {
                LocalEvents.Add(events.StartDate, new List<LocalEvents> { events });
            }
        }

        // Clear all events
        public void Clear()
        {
            LocalEvents.Clear();
        }

        // Get all event categories from the list
        public HashSet<string> GetCategories()
        {
            HashSet<string> categories = new HashSet<string>();

            foreach (var lEvent in LocalEvents)
            {
                foreach (var events in lEvent.Value)
                {
                    categories.Add(events.Category);
                }
            }
            return categories;
        }

        // Return a list of events matching a given category
        public List<LocalEvents> FilterByCategory(string category)
        {
            List<LocalEvents> result = new List<LocalEvents>();
            foreach (var entry in LocalEvents)
            {
                foreach (var lEvent in entry.Value)
                {
                    if (lEvent.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(lEvent);
                    }
                }
            }
            return result;
        }


        // Return events that fall within a specific date range
        public List<LocalEvents> FilterByDateRange(DateTime start, DateTime end)
        {
            List<LocalEvents> result = new List<LocalEvents>();
            foreach (var lEvent in LocalEvents)
            {
                if (lEvent.Key >= start && lEvent.Key <= end)
                {
                    result.AddRange(lEvent.Value);
                }
            }
            return result;
        }

        // Get a list of all events 
        public List<LocalEvents> GetAllEvents()
        {
            List<LocalEvents> allEvents = new List<LocalEvents>();

            foreach (var lEvent in LocalEvents)
            {
                allEvents.AddRange(lEvent.Value);
            }
            return allEvents;
        }
    }
}


//References
//Microsoft Learn, 2025. SortedDictionary<TKey, TValue> Class [Online]. 
//Available at: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sorteddictionary-2?view=net-9.0 
//[Accessed: 11 October 2025].
