# ♟️ ChessCoach

**An interactive chess analysis application powered by Stockfish.**

ChessCoach is a full-stack web application designed to help chess players analyze their games, evaluate board positions, and explore engine-recommended moves. The application integrates a Vue.js frontend with an ASP.NET Core Web API backend and the Stockfish chess engine to provide position-by-position game analysis.

## Application Screenshots
<img width="1461" height="912" alt="image" src="https://github.com/user-attachments/assets/06b108e7-df42-493a-afbb-22787ba85998" />
<img width="962" height="496" alt="image" src="https://github.com/user-attachments/assets/1dc44b23-fc15-406c-85e6-6662b94e0c26" />

## Features

- **Blunder Analysis:** Analyze the biggest mistakes in a game using the Stockfish chess engine.
- **Best Move Analysis:** Identify the engine's recommended move for a given position.
- **Move-by-Move Analysis:** Compare the board before and after a move.
- **RESTful API:** Communication occurs between the frontend and backend through HTTP endpoints.

## Tech Stack

| Technology | Purpose |
|---|---|
| C# | Backend development |
| ASP.NET Core Web API | REST API and application services |
| Vue.js | Frontend development |
| TypeScript / JavaScript | Frontend logic |
| Stockfish | Chess engine and position evaluation |
| Dependency Injection | Backend service architecture |
| Git / GitHub | Version control |

## Architecture

ChessCoach follows a service-oriented backend architecture, separating HTTP request handling, game parsing, and chess engine analysis.

```text
Vue.js Frontend
      |
      | HTTP Requests
      v
ASP.NET Core Web API
      |
      v
ChessController
      |
      v
GameAnalysisService
      |
      +------------------+
      |                  |
      v                  v
 ParseService      StockfishService
                         |
                         v
                  Stockfish Engine
```

### Backend Services

- **ChessController:** Handles incoming API requests and returns analysis results.
- **GameAnalysisService:** Coordinates the game analysis workflow.
- **ParseService:** Parses chess game data and extracts position information.
- **StockfishService:** Communicates with the Stockfish engine using the Universal Chess Interface (UCI) protocol.

## Getting Started

### Prerequisites

- .NET SDK (compatible with the backend project)
- Node.js and npm
- Stockfish chess engine
- Git

### Installation

1. Clone the repository:

   ```bash
   git clone <repository-url>
   cd ChessCoach
   ```

2. Configure the Stockfish executable path in `StockfishService.cs` to point to your local Stockfish installation.

3. Navigate to the backend directory and run the API:

   ```bash
   dotnet restore
   dotnet run
   ```

4. Navigate to the frontend directory and install dependencies:

   ```bash
   npm install
   ```

5. Start the Vue development server:

   ```bash
   npm run dev
   ```

6. Open the frontend in your browser at:

   ```text
   http://localhost:5173
   ```

> Ensure that the frontend is configured to communicate with the ASP.NET Core API's running address.

## API

The application exposes REST API endpoints through its ASP.NET Core controllers.

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Chess/analyze` | Analyze a chess game |
| POST | `/api/Chess/display` | Display the board before and after a move |

## Future Improvements

- Add customizable depth configuration.
- Add pictorial board GUI.
- Add display of board before and after best move.
- Add hanging piece blunder analysis logic and classification.
- Add weakened king blunder analysis logic and classification.
- Improve style.
