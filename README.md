# HangmanGame

Console-based Hangman with a small built‑in word list, written for .NET 8.

## Prerequisites
- .NET 8 SDK installed (`dotnet --version` should show 8.x).

## Quick start
```bash
# from repo root
dotnet run --project HangmanGame
```

## How to play
- You start with 8 attempts to guess the hidden word.
- Type a single letter and press Enter; input is case-insensitive.
- Correct letters reveal in place; incorrect letters reduce attempts.
- The game ends when you guess the word or run out of attempts.

## Project layout
- `HangmanGame/Program.cs` – entry point that starts the loop.
- `HangmanGame/ManagingWords.cs` – game logic (attempts, guesses, state).
- `HangmanGame/Words.cs` – word list (enum of fruit names).
- `HangmanGame/HangmanGame.csproj` – .NET 8 console project settings.

## Customization tips
- Add more candidate words by appending to the `Words` enum in `HangmanGame/Words.cs`.
- Change starting attempts by updating `Attempts` in `ManagingWords`.
- Replace console prompts/outputs in `Program` and `ManagingWords` to fit a different UI.

## Build options
- Debug build (default): `dotnet build HangmanGame`
- Release build: `dotnet build HangmanGame -c Release`
