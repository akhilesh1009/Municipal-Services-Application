using Microsoft.AspNetCore.Mvc;
using ST10281011_PROG7312_POE_PART_2.Models;
using ST10281011_PROG7312_POE_PART_2.DataStructures;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ST10281011_PROG7312_POE_PART_2.Controllers
{
    public class EventsController : Controller
    {
        private readonly Custom_LocalEvents_SortedDictionaries _LocalEvents; // Stores and manages all events
        private readonly Custom_Queue _Queue; // Used for event filtering
        private readonly Custom_Category_HashSet _Categories; // Stores unique categories
        private static readonly Custom_Category_Stack _Recommendations = new Custom_Category_Stack(); // Tracks user’s category history (recommendations)

        public EventsController()
        {
            _LocalEvents = new Custom_LocalEvents_SortedDictionaries();
            _Queue = new Custom_Queue();
            _Categories = new Custom_Category_HashSet();

            //SEEDED EVENT DATA
            // TECHNOLOGY 
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Cape Tech Expo 2025",
                Category = "Technology",
                Description = "A showcase of the latest innovations in AI and IoT.",
                Location = "Cape Town",
                StartDate = new DateTime(2025, 11, 20),
                EndDate = new DateTime(2025, 11, 22)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "AI Futures 2026",
                Category = "Technology",
                Description = "Global discussion on machine learning and automation in business.",
                Location = "Pretoria",
                StartDate = new DateTime(2026, 03, 21),
                EndDate = new DateTime(2026, 03, 23)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "National Hackathon Week",
                Category = "Technology",
                Description = "Developers, students, and startups collaborate on innovative software solutions.",
                Location = "Durban",
                StartDate = new DateTime(2025, 11, 25),
                EndDate = new DateTime(2025, 11, 28)
            });

            // ENTERTAINMENT
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Summer Music Bash 2025",
                Category = "Entertainment",
                Description = "Live bands, DJs, and local food stalls along the Durban beachfront.",
                Location = "Durban",
                StartDate = new DateTime(2025, 12, 05),
                EndDate = new DateTime(2025, 12, 07)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Cape Film Week 2026",
                Category = "Entertainment",
                Description = "Film screenings, workshops, and celebrity Q&As across multiple cinemas.",
                Location = "Cape Town",
                StartDate = new DateTime(2026, 02, 12),
                EndDate = new DateTime(2026, 02, 18)
            });

            // COMMUNITY
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Neighborhood Market Day 2025",
                Category = "Community",
                Description = "Local vendors selling crafts, food, and produce in the city square.",
                Location = "Cape Town",
                StartDate = new DateTime(2025, 11, 30),
                EndDate = new DateTime(2025, 11, 30)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Heritage Festival",
                Category = "Community",
                Description = "Celebrating South Africa’s diverse cultures with music, art, and cuisine.",
                Location = "Bloemfontein",
                StartDate = new DateTime(2025, 12, 10),
                EndDate = new DateTime(2025, 12, 12)
            });

            // EDUCATION
            _LocalEvents.Add(new LocalEvents
            {
                Name = "STEM Career Fair 2025",
                Category = "Education",
                Description = "Students explore careers in science and technology with hands-on demos.",
                Location = "Pretoria",
                StartDate = new DateTime(2025, 12, 15),
                EndDate = new DateTime(2025, 12, 16)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Teacher Innovation Conference",
                Category = "Education",
                Description = "Educators share new approaches for integrating digital tools in classrooms.",
                Location = "Johannesburg",
                StartDate = new DateTime(2026, 01, 10),
                EndDate = new DateTime(2026, 01, 12)
            });

            // SPORTS & FITNESS
            _LocalEvents.Add(new LocalEvents
            {
                Name = "City Marathon 2025",
                Category = "Sports & Fitness",
                Description = "Annual marathon through major city routes with charity fundraising.",
                Location = "Cape Town",
                StartDate = new DateTime(2025, 11, 18),
                EndDate = new DateTime(2025, 11, 18)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "National Cycling Challenge",
                Category = "Sports & Fitness",
                Description = "Cyclists from across the country compete in endurance and sprint races.",
                Location = "Durban",
                StartDate = new DateTime(2025, 12, 20),
                EndDate = new DateTime(2025, 12, 21)
            });

            // HEALTH & WELLNESS
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Mental Health Awareness Walk 2025",
                Category = "Health & Wellness",
                Description = "Promoting wellness and community support through a peaceful city walk.",
                Location = "Johannesburg",
                StartDate = new DateTime(2025, 11, 28),
                EndDate = new DateTime(2025, 11, 28)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Wellness Expo South Africa",
                Category = "Health & Wellness",
                Description = "National exhibition featuring nutrition, fitness, and mindfulness experts.",
                Location = "Pretoria",
                StartDate = new DateTime(2026, 01, 15),
                EndDate = new DateTime(2026, 01, 17)
            });

            // GOVERNMENT & CIVIC
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Public Policy Forum 2025",
                Category = "Government & Civic",
                Description = "Leaders and academics discuss governance and policy reform strategies.",
                Location = "Pretoria",
                StartDate = new DateTime(2025, 12, 05),
                EndDate = new DateTime(2025, 12, 06)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Smart City Forum",
                Category = "Government & Civic",
                Description = "Exploring technology-driven solutions for better municipal services.",
                Location = "Cape Town",
                StartDate = new DateTime(2026, 02, 02),
                EndDate = new DateTime(2026, 02, 03)
            });

            // ENVIRONMENT
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Coastal Cleanup 2025",
                Category = "Environment",
                Description = "Volunteers removing plastic waste from beaches and coastal parks.",
                Location = "Cape Town",
                StartDate = new DateTime(2025, 12, 08),
                EndDate = new DateTime(2025, 12, 08)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Green Energy Expo",
                Category = "Environment",
                Description = "Showcasing solar, wind, and renewable technology for sustainable futures.",
                Location = "Johannesburg",
                StartDate = new DateTime(2025, 12, 18),
                EndDate = new DateTime(2025, 12, 20)
            });

            // UTILITIES & INFRASTRUCTURE
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Water Management Summit 2025",
                Category = "Utilities & Infrastructure",
                Description = "Municipal and private sector discussions on sustainable water systems.",
                Location = "Durban",
                StartDate = new DateTime(2025, 12, 12),
                EndDate = new DateTime(2025, 12, 13)
            });
            _LocalEvents.Add(new LocalEvents
            {
                Name = "Smart Infrastructure Expo",
                Category = "Utilities & Infrastructure",
                Description = "Exploring innovative transport, energy, and construction technologies.",
                Location = "Pretoria",
                StartDate = new DateTime(2026, 03, 15),
                EndDate = new DateTime(2026, 03, 17)
            });
        }

        // Generates recommended events based on user’s previously selected categories
        // by uing the Stack to ensures the most recently viewed categories appear first.
        private List<LocalEvents> Recommendations()
        {
            List<LocalEvents> recommended = new();
            var Categories = _Recommendations.GetAll();

            foreach (var cat in Categories)
            {
                var categoryEvents = _LocalEvents.FilterByCategory(cat);
                foreach (var e in categoryEvents)
                {
                    // Prevents duplicate recommendations
                    if (!recommended.Any(r => r.Name == e.Name && r.StartDate == e.StartDate))
                    {
                        recommended.Add(e);
                    }
                }
            }
            return recommended;
        }

        // Displays all local events, filtered by category or date range
        [HttpGet]
        public IActionResult LocalEvents(string category, DateTime? start, DateTime? end)
        {
            var events = _LocalEvents.GetAllEvents();

            if (!string.IsNullOrWhiteSpace(category))
            {
                events = _LocalEvents.FilterByCategory(category);
            }

            if (start.HasValue && end.HasValue)
            {
                events = _LocalEvents.FilterByDateRange(start.Value, end.Value);
            }

            var vm = new LocalEventsViewModel
            {
                Events = events,
                Categories = _Categories.GetCategories(),
                RecommendedEvents = Recommendations()
            };

            return View(vm);
        }

        // Using Queue for managing filtered results
        [HttpGet]
        public IActionResult Filter(string category, DateTime? start, DateTime? end)
        {
            _Queue.Clear();

            if (!string.IsNullOrWhiteSpace(category))
            {
                // Save users preference
                _Recommendations.Push(category);
                _Queue.EnqueueRange(_LocalEvents.FilterByCategory(category));
            }

            if (start.HasValue && end.HasValue)
            {
                var dateFiltered = _LocalEvents.FilterByDateRange(start.Value, end.Value);
                var filtered = !string.IsNullOrWhiteSpace(category)
                    ? _Queue.GetAll().Where(e => dateFiltered.Any(d => d.Name == e.Name && d.StartDate == e.StartDate)).ToList()
                    : dateFiltered;

                _Queue.Clear();
                _Queue.EnqueueRange(filtered);
            }

            var vm = new LocalEventsViewModel
            {
                Events = _Queue.GetAll(),
                Categories = _Categories.GetCategories(),
                RecommendedEvents = Recommendations()
            };

            return View("LocalEvents", vm);
        }
    }
}
