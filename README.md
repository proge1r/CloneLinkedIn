# CloneLinkedIn — Full-Stack Professional Networking Platform

A full-stack LinkedIn clone built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, **SignalR**, **Tailwind CSS**, and **Alpine.js**. The application replicates core LinkedIn workflows, including multi-step user onboarding, an interactive social feed, professional networking, a job board with Easy Apply, real-time messaging, notifications, and customizable user profiles.

---

## Tech Stack

### Backend
- **Framework:** ASP.NET Core MVC (.NET 10)
- **Database & ORM:** Entity Framework Core (Code First) with SQLite
- **Authentication & Authorization:** ASP.NET Core Identity (`ApplicationUser`, cookie-based auth, Anti-Forgery protection)
- **Real-Time Communication:** ASP.NET Core SignalR (`ChatHub`)
- **Architecture:** Modular separation into `Backend/` (`Controllers`, `Data`, `Hubs`, `Models`, `ViewModels`) and `Frontend/` (`Views`)

### Frontend
- **Templating:** Razor Views (`.cshtml`) with custom view engine location mapping
- **Styling:** Tailwind CSS
- **Client Interactivity:** Alpine.js (modals, dropdowns, live filtering, AJAX actions without full page reloads)
- **Real-Time Client:** `@microsoft/signalr`

---

## Key Features

### 1. Authentication & Multi-Step Onboarding (`/Account`)
- User registration and guided onboarding flow (location, employment/student status, profile photo upload, email verification step, and job preferences).
- Account Switcher (`LoginAccountSwitcher`), standard login form, and password recovery flow.

### 2. Interactive Home Feed (`/Feed`)
- Create posts with text and image uploads.
- Like/unlike posts and add comments asynchronously.
- Feed sorting (`Top` and `Recent`), left profile summary card, and company follow recommendations.

### 3. My Network (`/Network`)
- **Grow:** Accept or ignore incoming connection requests with real-time counter updates, send/withdraw connection invitations (`Connect` / `Pending`), and follow/unfollow companies.
- **Catch up:** Filter network milestones and send congratulatory messages (`Say congrats`) directly into the chat history.

### 4. Jobs Portal (`/Jobs`)
- Search jobs by title, skill, company, or location, and filter by workplace format (`All`, `Remote`, `Hybrid`, `On-site`).
- Split-view job browser, bookmark jobs (`Save` / `My jobs`), one-click **Easy Apply** (automatically triggers a job notification), and **Post a free job** modal.

### 5. Real-Time Messaging (`/Messaging` & SignalR)
- Instant peer-to-peer messaging powered by **SignalR** (`ChatHub`) with SQLite persistence.
- Conversation list with online status indicators, unread counters, search, `Focused` / `Unread` filters, emoji picker, and a global floating chat widget.

### 6. Notifications Center (`/Notifications`)
- Filter notifications by category (`All`, `Jobs`, `Posts`, `Mentions`).
- Mark individual items or all notifications as read, or delete notifications.

### 7. User Profiles (`/Profile`)
- View own and other users' profiles via custom slugs (`/Profile?slug=...`).
- Edit personal info, headline, location, industry, and **About** summary.
- Upload custom profile avatars and cover banners, toggle the `#OpenToWork` badge, and view user activity/posts.

---

## Project Structure

```text
CloneLinkedIn/
├── Backend/
│   ├── Controllers/       # MVC & AJAX controllers (Home, Account, Feed, Network, Jobs, Messaging, Notifications, Profile)
│   ├── Data/              # ApplicationDbContext & DbSeeder (automatic demo data seeding)
│   ├── Hubs/              # SignalR ChatHub for real-time messaging
│   ├── Models/            # EF Core entities (ApplicationUser, Post, Connection, JobPosting, ChatMessage, Notification, etc.)
│   └── ViewModels/        # Strongly-typed view models for each module
├── Frontend/
│   └── Views/             # Razor views (.cshtml) and shared partial components (_AppNavbar, _LeftProfileCard, etc.)
├── wwwroot/               # Static assets and uploaded user media (/uploads)
└── Program.cs             # Service registration, custom Razor view paths, Identity, and SignalR hub mapping
