# SocialApp — ASP.NET Core Social Network Starter

A Facebook-style social network built with ASP.NET Core MVC (Razor views), EF Core, and ASP.NET Core Identity.

## Features included
- **Auth**: Register/login/logout via ASP.NET Core Identity (email + password), editable profile (display name, bio, picture URL)
- **News feed**: Create posts (text + optional image URL), feed shows your posts + your accepted friends' posts
- **Comments & Likes**: Comment on posts, like/unlike with an AJAX toggle button
- **Friends**: Send/accept/decline friend requests, search for people, "People You May Know" suggestions
- **Messaging**: 1-to-1 conversations with unread counts

## Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- No external database server needed — uses SQLite (a local `app.db` file)

## Setup

```bash
# 1. Restore packages
dotnet restore

# 2. Install the EF Core CLI tool (one-time, if you don't have it)
dotnet tool install --global dotnet-ef

# 3. Create the database schema
dotnet ef migrations add InitialCreate
dotnet ef database update

# 4. Run the app
dotnet run
```

Then open the URL shown in the console (e.g. `https://localhost:5001`).

## How to try it out
1. Register two or three accounts (open separate browser profiles/incognito windows to be logged in as different users at once).
2. Go to **Friends**, search for the other accounts, and send friend requests. Accept them from the other account.
3. Post something from the **Home** feed — it'll show up for you and your accepted friends.
4. Like and comment on posts.
5. Visit a friend's profile and click **Message** to start a conversation.

## Project structure
```
Controllers/     MVC controllers (Home, Posts, Friends, Messages, Profile)
Models/          EF Core entities (ApplicationUser, Post, Comment, Like, Friendship, Message)
Data/            ApplicationDbContext (EF Core + Identity)
Views/           Razor views, organized by controller
wwwroot/         CSS/JS static assets
```

## Notes & next steps
This is a solid functional starter, not a production Facebook clone. Things you'd likely want to add before shipping:
- Real image upload (currently posts/avatars take an image **URL**, not a file upload)
- Real-time updates (SignalR) for messages/notifications instead of page reloads
- Pagination/infinite scroll on the feed instead of loading all posts
- Rate limiting, input sanitization, and stronger password/account policies
- A production database (SQL Server/PostgreSQL) instead of SQLite
- Notifications system, photo albums, groups, etc. — Facebook's actual feature set is enormous

If you want help adding any of the above, just ask.
