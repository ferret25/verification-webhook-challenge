# Verification Webhook Ingestion — Live Coding Challenge

## Scenario

You're building the backend that receives verification-result webhooks from a third-party
provider (identity, merchant, or vehicle verification — pick whichever mental model you're used
to). Each webhook says "verification request X is now in status Y as of time T." **The service
must end up with the correct, final status for every request, no matter how many times any
single webhook gets redelivered or what order they physically arrive in.**

## Format

This is a **live coding session** — you'll clone this repo now and code with your screen shared
while we watch, for 20–30 minutes. Think and talk out loud as you go: how you reason through the
problem matters as much as the working code. Working code that handles the core rule correctly
matters more than covering every edge case — but be ready to explain what you didn't get to and
how you'd finish it.

Ask us anything you'd normally ask a teammate or PM before starting — nothing here is a trick,
but not every detail is spelled out on purpose.

## What's already here

A minimal ASP.NET Core Web API is scaffolded so you don't burn time on boilerplate:

- `Program.cs` — app entry point, already wired up
- `Data/Verifications.cs` — a small in-memory seed of verification requests (id + current status
  + last-applied timestamp), already seeded
- `Endpoints/VerificationEndpoints.cs` — **this is what you need to implement.** It currently
  returns `501 Not Implemented` for everything.

## Setup

```
dotnet restore
dotnet run
```

Server runs at `http://localhost:5000` (or whatever port the console output shows).

## Requirements

Implement these endpoints in `Endpoints/VerificationEndpoints.cs`:

- `GET /verifications` — list all verification requests and their current status
- `POST /webhooks/verification-result` — body:
  `{ "eventId": string, "requestId": string, "status": string, "timestamp": number }`
  - Applies the result to the given verification request
  - Return whatever status code and body you think is correct when it's newly applied
  - Return whatever status code and body you think is correct when it isn't (you decide what
    "isn't" means here)
- `GET /webhooks` — list all webhook deliveries received so far, in the order they were received

You can use in-memory storage (a `Dictionary`/`List` is fine) — you don't need a real database
for this, but feel free to mention how you'd change things if you had one (e.g. EF Core + SQL
Server, which is on your resume).

## Constraints

- No AI coding assistants (Copilot, ChatGPT, etc.) — talk through your reasoning out loud instead.
- You may add NuGet packages if you want them.
- You may restructure the provided files however you like — the scaffold is a starting point,
  not a fixed shape.

## What we're evaluating

Not just "does it run." Be ready to explain your reasoning, especially:

- What happens if this endpoint gets hit hard and fast, with a mix of new and duplicate webhooks?
- What assumptions did you make that weren't spelled out above?
- What would you change if this needed to run across multiple service instances, or persist to a
  real database?

## At the end

No need to commit or push anything. When time's up (or you're done early), walk us through your
solution: what you built, why, and what you'd do differently with more time.
