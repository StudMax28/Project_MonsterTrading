[readme_md.md](https://github.com/user-attachments/files/36437939/readme_md.md)
# Monster Trading Cards Game (MTCG) – Custom HTTP/REST Server

A backend REST API server for a digital trading card and battle game, built **from scratch without any high-level web frameworks**. Developed as a software engineering project at **FH Technikum Wien**, this application implements a custom HTTP protocol stack over raw TCP sockets, complex domain/battle logic, token-based authentication, and relational database persistence.

> **Key Engineering Highlight:** Rather than relying on frameworks like Spring Boot or ASP.NET Core, the HTTP request parsing, routing, header handling, and response serialization were implemented manually on top of raw TCP sockets.

## Tech Stack & Architecture

* **Language:** `C#`*.NET 8*

* **Networking:** Raw TCP Sockets (`ServerSocket` / `TcpListener`) with a custom HTTP/1.1 parser & router

* **Database:** PostgreSQL (relational schema for users, card stacks, decks, packages, and trading deals)

* **Serialization:** `[Jackson / System.Text.Json / Newtonsoft.Json]` for JSON payload mapping

* **Testing:** `xUnit` (20+ automated unit tests) + cURL integration test suite

* **Architecture:** Layered architecture separating HTTP/Networking, Controllers/Routing, Business/Battle Logic, and Data Access (Repository Pattern)

## Core Features

### 1. Custom HTTP/REST Server

* Parses incoming HTTP methods (`GET`, `POST`, `PUT`, `DELETE`), paths, query parameters, headers, and JSON bodies.

* Handles concurrency to process simultaneous client requests (e.g., matchmaking/battles).

* Maps outcomes strictly to standard HTTP status codes (`2xx` Success, `4xx` Client/Auth errors, `5xx` Server/DB errors).

### 2. User Management & Security

* User registration, login, and editable user profiles.

* **Token-Based Authentication:** Generates session tokens upon login (`Authorization: Bearer <token>`) to authorize protected endpoints and prevent unauthorized actions.

### 3. Card Economy & Deck Building

* **Packages:** Users start with 20 virtual coins and can purchase card packages (5 randomized Monster or Spell cards for 5 coins).

* **Stack & Deck:** All owned cards reside in a user's stack; players select their best 4 cards to form an active battle deck.

### 4. Turn-Based Battle Engine

* Simulates automated 1v1 matches (up to 100 rounds) by randomly drawing cards from each player's deck.

* **Elemental Effectiveness:** Multiplier system (`Water` > `Fire` > `Normal` > `Water`) applied when Spell cards are involved.

* **Special Creature Rules:** Implements specific lore interactions (e.g., *Goblins* fear *Dragons*, *Wizards* control *Orks*, *Knights* drown against *WaterSpells*, *Krakens* are immune to spells, *FireElves* evade *Dragons*).

* **Battle Logs & ELO:** Generates a detailed round-by-round battle log and updates player statistics (`+3` ELO for a win, `-5` ELO for a loss, starting at `100`).

### 5. Player-to-Player Trading System

* Players can list cards (not currently in their active deck) on the marketplace with specific trade requirements (e.g., card type `Monster`/`Spell` and minimum damage threshold).

* Validates ownership, deck locks, and trade conditions atomically before swapping cards.

### 6. Scoreboard & Statistics

* Tracks games played, wins/losses, and calculates a live ELO leaderboard.

## REST API Overview

| Method | Endpoint | Description | Auth Required | 
| ----- | ----- | ----- | ----- | 
| `POST` | `/users` | Register a new player | No | 
| `POST` | `/sessions` | Authenticate user and retrieve Bearer token | No | 
| `GET` / `PUT` | `/users/{username}` | View or update user profile data | Yes | 
| `POST` | `/packages` | Create a new card package (Admin) | Yes | 
| `POST` | `/transactions/packages` | Purchase a card package (costs 5 coins) | Yes | 
| `GET` | `/cards` | Retrieve all cards in the user's stack | Yes | 
| `GET` / `PUT` | `/deck` | View or configure the active 4-card battle deck | Yes | 
| `GET` | `/stats` | Get current user's ELO and match statistics | Yes | 
| `GET` | `/scoreboard` | Retrieve the global ELO ranking | Yes | 
| `POST` | `/battles` | Enter matchmaking / execute a battle | Yes | 
| `GET` / `POST` | `/tradings` | View active trading deals or create a new offer | Yes | 
| `POST` | `/tradings/{id}` | Accept an existing trading deal | Yes | 
| `DELETE` | `/tradings/{id}` | Remove an own trading deal | Yes | 

## Getting Started

### Prerequisites

* `.NET 8 SDK`

* PostgreSQL (`14+`)

### Setup & Run

1. **Clone the repository**

   ```
   git clone https://github.com/StudMax28/Project_MonsterTrading.git
   cd Project_MonsterTrading
   
   ```

2. **Configure the Database**

   * Create a PostgreSQL database (e.g., `mtcg`).

   * Run the provided SQL schema script (`[path/to/schema.sql]`) to create the required tables.

   * Update the database credentials in `[path/to/config or DatabaseConnection.java/.cs]`.

3. **Build & Start the Server**

   ```
   # Example for Maven / .NET:
   # mvn clean compile exec:java   OR   dotnet run
   
   ```

   The server listens on `http://localhost:10001`.

4. **Run Tests**

   ```
   # Unit tests:
   # mvn test   OR   dotnet test
   
   # Integration tests (with server running):
   bash [path/to/curl_script.sh]
   
   ```
