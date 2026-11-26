using System;
using System.Collections.Generic;

public class Team
{
    public string Name { get; }
    public int Players { get; }

    public Team(string name, int players)
    {
        Name = name;
        Players = players;
    }
}

public interface IGame
{
    string Name { get; }
    void Play(Team team);
}

public class Beach : IGame
{
    public string Name
    {
        get { return "Пляж"; }
    }

    public void Play(Team team)
    {
        Console.WriteLine($"[Пляж] Команда {team.Name} ({team.Players} чел.) бегает по песку.");
    }
}

public class Mousetrap : IGame
{
    public string Name
    {
        get { return "Мышеловка"; }
    }

    public void Play(Team team)
    {
        Console.WriteLine($"[Мышеловка] Команда {team.Name} проходит лабиринт.");
    }
}

public class Sea : IGame
{
    public string Name
    {
        get { return "Море"; }
    }

    public void Play(Team team)
    {
        Console.WriteLine($"[Море] Команда {team.Name} плывёт к финишу.");
    }
}

public class Fishing : IGame
{
    public string Name
    {
        get { return "Рыбалка"; }
    }

    public void Play(Team team)
    {
        Console.WriteLine($"[Рыбалка] Команда {team.Name} ловит рыбу.");
    }
}

public class Postmen : IGame
{
    public string Name
    {
        get { return "Почтальоны"; }
    }

    public void Play(Team team)
    {
        Console.WriteLine($"[Почтальоны] Команда {team.Name} разносит письма.");
    }
}

public class Slide : IGame
{
    public string Name
    {
        get { return "Горка"; }
    }

    public void Play(Team team)
    {
        Console.WriteLine($"[Горка] Команда {team.Name} съезжает с горки.");
    }
}

public class Labyrinth : IGame
{
    public string Name
    {
        get { return "Лабиринт"; }
    }

    public void Play(Team team)
    {
        Console.WriteLine($"[Лабиринт] Команда {team.Name} ищет выход из лабиринта.");
    }
}

public class BigRace
{
    private List<IGame> games = new List<IGame>();
    private List<Team> teams = new List<Team>();

    public void AddGame(IGame game)
    {
        games.Add(game);
    }

    public void AddTeam(Team team)
    {
        teams.Add(team);
    }

    public void Start()
    {
        Console.WriteLine("БОЛЬШИЕ ГОНКИ НАЧИНАЮТСЯ");
        Console.WriteLine();

        foreach (IGame game in games)
        {
            Console.WriteLine($"Испытание: {game.Name}");

            foreach (Team team in teams)
            {
                game.Play(team);
            }

            Console.WriteLine();
        }

        Console.WriteLine("ИГРА ОКОНЧЕНА");
    }
}