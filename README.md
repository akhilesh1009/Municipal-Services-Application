# Municipal Services Application

## Introduction
The Municipal Services Application is a C# .NET Framework MVC application designed to improve communication between residents and local municipalities. It provides an intuitive and interactive way for residents to report issues, view local events, and track service request statuses — all from a single, user-friendly application.

## Features Overview
### Main Menu
- Startup menu with three options:
	- **Report Issues** 
	- **Local Events and Announcements**
	- **Service Request Status**


## PART 1
### Report Issues Form
- **Location Input**: Users can specify the location of a reported issue.
- **Category Selection**: Dropdown for selecting issue type (Water, Electricity, Sanitation, Roads, etc.).  
- **Description Box**: Text Box for detailed issue information.
- **Media Attachment**: Attach files such as images or documents.
- **Progress Bar**: Displays user engagement progress as the report form is completed.
- **Submit Button**: Saves issue details into a linked list for storage.


### Feedback Form
- **Category Suggestions**: Users can suggest new categories.
- **Satisfaction Rating**: 5-point Likert scale allowing users to rate their experience.  
- **Additional Suggestions**: Optional Text Box for additional Suggestions.  
- **Submit Button**: Saves the user's feedback into a linked list for storage.
- **Skip Button** Allows the user to continue without providing feedback.  

**User Engagement Strategy:**  
The Feedback Form serves as the application’s user engagement stratagy.  
It encourages citizens to share their experiences after reporting an issue, promoting continuous improvement and stronger community participation.  
All feedback is stored in a separate linked list, allowing easy retrieval and analysis to identify trends or recurring suggestions.


## PART 2
### Local Events and Announcements
- **Event Listings**: Displays upcoming local events and municipal announcements.
- **Search Functionality**: Filter events by category or date range using queues.
- **Recommendations**: A stack-based recommendation system suggests related events based on user searches.
- **Efficient Data Management**: A sorted dictionary structures all event data for quick retrieval and sorting.

## PART 3
### Service Request Status
- **AVL Tree Integration**: Organises and retrieves requests by their unique ID (GUID) for optimal performance.
- **Priority Sorting**: Heaps and graphs efficiently manage and visualise service request priority and relationships.
- **Real-Time Status Updates**: Issues automatically update through a timed graph traversal (e.g., from Submitted → In Review → Completed).
- **Service Tracking**: Displays all reported issues with their current progress.


## Setup Instructions

### Prerequisites
Before setting up, ensure you have the following installed:
- [.NET 8 SDK](https://dotnet.microsoft.com/)
- [Visual Studio 2022 or later](https://visualstudio.microsoft.com/) 
- Windows 10 or later

### Installation Steps
1. Clone or download the project repository.  
2. Open the solution in **Visual Studio**.  
3. Build the project (`Ctrl + Shift + B`).  
4. Run the application (click **Run** OR press `F5`).  



## System Walkthrough

### Main Menu
- Opens automatically on startup.
- Displays navigation buttons for:
	- **Report Issues** 
	- **Local Events and Announcements**
	- **Service Request Status**

**Main Menu Page**
![Main Menu](Images/menu.jpg)

### Report Issues From
- Enter the **location** of the issue
- Choose a **category** 
- Provide a **description** 
- Attach **Upload File** for context.
- Observe the **progress bar** filling as fields are completed.
- **Submit** to save the report & triggering feedback form

**Report Issues Form**
![Report Issues](Images/report1.jpg)
![Report Issues](Images/report2.jpg)

---
### Feedback Form
- After submitting an issue, the **Feedback Form** will appear.
- Enter **category suggestions**
- Rate your experience using the **Rating System**.
- Optionally, P\provide a **suggestions** 
- Click **Submit** to save your feedback, or **Skip** to continue without submitting.


**Feedback Form**
![Feedback](Images/feedback1.jpg)
![Feedback](Images/feedback2.jpg)

---
### Local Events And Announcements
- Displays municipal events in a visually structured layout.  
- ses queues to filter events by **Category** and **Date Range**.
- The application will find **Recommended events** based on prior searches.


**Local Events Page**
![Events](Images/events1.jpg)
**Filter by Date Range**
![Events](Images/eventsdatefilter.jpg)
**Filter by Category**
![Events](Images/eventscategoryfilter.jpg)
**Recommended events**
![Events](Images/eventsreccomed.jpg)

### Service Request Status
- Displays all reported service requests.  
- Uses an AVL tree, heap, and graphs to optimise data management and display.  
- Automatically updates request status using a timer and graph traversal logic.

**Service Requests Page**
![Status](Images/status1.jpg)
**Order by date (newest to oldest**
![Status](Images/statusdateorder.jpg)
**Order by priority (high to low**
![Status](Images/statuspriorityorder.jpg)
**filter by status (Pending)**
![Status](Images/statusstatus.jpg)
**filter by status (In Review)**
![Status](Images/statusstatusreview.jpg)

## Data Structures and Algorithms (In-Depth Explanations)

This section details each implemented data structure, its purpose, and its contribution to the system’s performance and efficiency — satisfying the rubric’s requirement for in-depth, example-based explanations.

**Issue List (LinkedList<Issue>)**
- **Purpose:** Stores all reported issues sequentially in memory.  
- **Why:** A linked list allows dynamic addition of new issues without resizing.  
- **Example:** When a user reports a new issue, a new node is appended to the linked list, enabling smooth storage and traversal when retrieving reports.  
- **Efficiency Contribution:** O(1) insertion and easy iteration through all issues for display.  

**Feedback List (LinkedList<Feedback>)**
- **Purpose:** Stores all user feedback submissions.  
- **Why:** The linked list efficiently handles multiple feedback entries submitted after reports.  
- **Example:** When users rate their experience, each feedback entry is added to a node, ensuring chronological tracking.  
- **Efficiency Contribution:** Allows simple traversal for analytics (e.g., average satisfaction calculation).  

---

### Part 2 – Advanced Structures

**SortedDictionary<DateTime, Event>**
- **Purpose:** Organises events and announcements by date.  
- **Why:** Provides O(log n) lookup and automatic chronological sorting.  
- **Example:** When new events are added, they’re automatically ordered by date, ensuring recent announcements appear first.  

**Queue<Event>**
- **Purpose:** Used for filtering events by date and category.  
- **Why:** The first-in, first-out (FIFO) nature matches how users process search results.  
- **Example:** When a user filters by “Community Events,” results enter the queue in order and are dequeued sequentially for display.  

**HashSet<string>**
- **Purpose:** Stores unique event categories.  
- **Why:** Prevents duplicate categories and ensures fast membership checks.  
- **Example:** When adding events, the system checks `if (!hashSet.Contains(category))` before adding new ones.  

**Stack<Event>**
- **Purpose:** Generates event recommendations based on user searches.  
- **Why:** The last searched category is likely the user’s most recent interest.  
- **Example:** If a user filters “Sports Events,” it’s pushed onto the stack. The top of the stack becomes the next recommendation.

---

### Part 3 – Service Request Status (Advanced Data Structures)

**AVL Tree**
- **Purpose:** Stores reported issues by unique ID (GUID).  
- **Why:** Provides O(log n) insertions and lookups, ensuring efficient retrieval of requests by ID.  
- **Example:** When searching for a specific report, the AVL tree quickly locates the node containing that ID.  

**Heap**
- **Purpose:** Organises reported issues by submission date (newest to oldest / oldest to newest).  
- **Why:** Efficiently retrieves the highest (most recent) or lowest (oldest) priority issue.  
- **Example:** A max-heap displays the most recent issues first, while a min-heap reverses the order.  

**Graph (Priority Management)**
- **Purpose:** Represents relationships between issues based on urgency (High → Medium → Low).  
- **Why:** Allows traversal for priority grouping.  
- **Example:** The adjacency list structure connects issues of similar priority for quick sorting.  

**Graph (Status Tracking)**
- **Purpose:** Tracks and filters issues by status (Submitted → In Review → Completed).  
- **Why:** Graph traversal simulates real-world workflow transitions.  
- **Example:** A timer triggers traversal updates, automatically moving nodes between status states.  

**Efficiency Contribution:**  
These structures enable the Service Request Status feature to handle large data efficiently while simulating realistic municipal processes.

---

## Youtube Link
https://www.youtube.com/watch?v=fhavk3cCIyQ
---

## References

- Coding Ideas, 2023. Step-by-Step Guide to Building a Smooth and Stylish Sidebar in Windows Form using C# [Video Online]
    Available at: <https://www.youtube.com/watch?v=Ns0pBlbBZmE&ab_channel=CodingIdeas> [Accessed 10 August 2025].
- GeeksforGeeks, 2025. AVL Tree Data Structure [Online]
  	Available at: <https://www.geeksforgeeks.org/dsa/introduction-to-avl-tree/> [Accessed 05 November 2025].
- GeekForGeeks, 2025. C# Dictionary [online] Available at:
	 <https://www.geeksforgeeks.org/c-sharp/c-sharp-dictionary-with-examples/> [Accessed 29 August 2025].
- GeeksforGeeks, 2025. Heap Data Structure [Online] Available at: <https://www.geeksforgeeks.org/dsa/heap-data-structure/>[Accessed 05 November 2025]. 
- GeeksforGeeks, 2025. Representation of Graph [Online] 
	Available at: <https://www.geeksforgeeks.org/dsa/graph-and-its-representations/> [Accessed 05 November 2025].
- GeeksforGeeks, 2025. Stack Class in C# [Online].  Available at:
- <https://www.geeksforgeeks.org/c-sharp/stack-class-in-c-sharp/> [Accessed 12 October 2025].
- GeeksforGeeks, 2025. Queue Class in C# [Online] Available at:
  <https://www.geeksforgeeks.org/c-sharp/queue-class-in-c-sharp/> [Accessed 11 October 2025].
- Microsoft Learn, 2025. SortedDictionary<TKey, TValue> Class [Online].
- Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sorteddictionary-2?view=net-9.0>  [Accessed 11 October 2025].
- RJ Code Advance, 2021. Create Smooth Rounded Corners Form | Border Radius - C# & WinForms [Video Online]
     Available at: <https://www.youtube.com/watch?v=oa_zpVv_Tqk&t=1s&ab_channel=RJCodeAdvance> [Accessed 13 August 2025].


