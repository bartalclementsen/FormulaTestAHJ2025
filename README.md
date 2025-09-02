# Project Definition — “Digital Voting System” (.NET 9, Blazor WASM)
This take-home assignment evaluates how much of a full-stack .NET application you can design and implement under a time box.
It will be the basis for a follow-up interview where you demo the app, walk through code, and discuss trade-offs.

## Usage of AI
You may use AI tools (e.g., GitHub Copilot, ChatGPT) to assist in coding, but please ensure you understand and can explain all code submitted.

## Scope & Timebox
We do not expect production polish; we want to see your best effort, judgment, structure, and code.

A simple implementation might be a functional slice end-to-end (happy paths), minimal UI.

You can add as much polish and extra features as you like, but try and show what you are best at.

## Required Tech

- Backend API: ASP.NET Core .NET 9, REST (gRPC also allowed).

- Frontend: Blazor WebAssembly.

- Database: MSSQL via EF Core (preferred). You may use LocalDB or SQLite. 
    - ADO.NET acceptable with rationale if you do not want to use EF Core
    - For ease of startup SQLite is configured in the starter solution, but you are welcome to change this.

- Authentication (optional and is difficult): Microsoft Identity (Individual Accounts).
    - If you do no know how to set this up, then it is recommended to wait with this until last. You can "fake" logging in with hardcoded data

- Template option: You may start from “Blazor Web App” template with:

    - .NET 9.0, Individual Accounts, HTTPS, Interactive render mode WebAssembly, location Global, include sample pages.

## Problem Description (what to build)

You’re asked (by Parliament) to propose a digital voting system to enable all citizens to participate in elections. 
The system should be transparent, easy to use, and show relevant election info.

### Required user flows

1. Register voters

    - Capture: full name, national ID (unique), date of birth, address, email.

    - Prevent duplicates on national ID.

2. Create & manage an election

    - Define election title, description, start/end date-time, and list of candidates.

3. Facilitate voting

    - A registered voter can cast exactly one vote in an open election.

    - Prevent double-voting and voting outside the time window.

4. Display results

    - Show total votes per candidate and simple winner summary.

    - Update in near-real-time (page refresh or simple polling is fine).

### Data that must be stored

- Voters
   
- Candidates

- Elections

- Election Results (Votes)

- (If using Identity authentication) link voter <-> user account sensibly.

## Suggested Architecture & Structure

A start solution is created in the repo.

````
/src
  /EVotingSystem.Api        // ASP.NET Core API (REST or gRPC)
  /EVotingSystem.Client     // Blazor WASM client
````

But you can create your own structure if you prefer.

## Notes
There are a lot of concepts in this assignment, and the probability that you know all of them well is very small. 
If possible it is always recommend to do a bit of everything, but you should try and focus on the things that you know and can learn within the given timeframe.

Examples:

- If interacting with a Database (Server to Database) is to difficult, then you can always use hardcoded data (i.e. data written in code).

- If interacting with a REST api (Client to Server) is to difficult, then you can just use hardcoded data in the client. Then the client could be run without a server as a proof of concept.

- You could focus on HTML + CSS and just write a couple of static webpages showing a hardcoded design.

- You could focus on the Database and write code only for storing and accessing the data described above.

- You could focus on the API and only write endpoints that would support some of the requirements shown above.