using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Dapper;
using FootballShared;
using Microsoft.Data.SqlClient;

namespace FootballServer
{
    class Program
    {
        static string connectionString = "Server=localhost;Database=FootballDB3;Trusted_Connection=True;TrustServerCertificate=True;";

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            UploadLogosToDatabase();
            Console.WriteLine("Сервер запущено...");
            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine("Підключився клієнт.");
                NetworkStream stream = client.GetStream();
                StreamReader reader = new StreamReader(stream);
                StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };
                string request = reader.ReadLine();
                Console.WriteLine($"Запит: {request}");
                if (request == "ALL")
                {
                    var teams = LoadTeams();
                    string json = JsonSerializer.Serialize(teams);
                    writer.WriteLine(json);
                }
                else if (request.StartsWith("PLAYER:"))
                {
                    string player = request.Substring(7).Trim();
                    var team = FindTeamByPlayer(player);
                    string json = JsonSerializer.Serialize(team);
                    writer.WriteLine(json);
                }
                else if (request.StartsWith("TEAM:"))
                {
                    string teamName = request.Substring(5).Trim();
                    var team = FindTeamByName(teamName);
                    string json = JsonSerializer.Serialize(team);
                    writer.WriteLine(json);
                }
                client.Close();
            }
        }

        static void UploadLogosToDatabase()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                var logos = new Dictionary<string, string>
                {
                    { "Barcelona", "Logos/Barcelona.png" },
                    { "Liverpool", "Logos/Liverpool.png" },
                    { "Real Madrid", "Logos/FC_Real_Madrid_Logo.png" },
                    { "Bayern Munich", "Logos/BayernMunchen.png" },
                    { "Manchester City", "Logos/ManchesterCity.png" }
                };

                foreach (var kv in logos)
                {
                    if (File.Exists(kv.Value))
                    {
                        byte[] imageBytes = File.ReadAllBytes(kv.Value);
                        string sql = "UPDATE Teams SET Logo = @Logo WHERE Name = @Name";
                        conn.Execute(sql, new { Logo = imageBytes, Name = kv.Key });
                        Console.WriteLine($"Емблему {kv.Key} завантажено у базу.");
                    }
                    else
                    {
                        Console.WriteLine($"Не знайдено файл: {kv.Value}");
                    }
                }
            }
        }

        static List<FootballTeam> LoadTeams()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                var teams = conn.Query("SELECT Id, Name, Country, Logo FROM Teams").ToList();
                var result = new List<FootballTeam>();
                foreach (var t in teams)
                {
                    var players = conn.Query<string>("SELECT Name FROM Players WHERE TeamId = @Id", new { Id = t.Id }).ToArray();
                    result.Add(new FootballTeam
                    {
                        Name = t.Name,
                        Country = t.Country,
                        Logo = t.Logo == null ? null : (byte[])t.Logo,
                        Players = players
                    });
                }
                return result;
            }
        }

        static FootballTeam FindTeamByPlayer(string player)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                var team = conn.QueryFirstOrDefault("SELECT t.Id, t.Name, t.Country, t.Logo FROM Teams t " + "JOIN Players p ON p.TeamId = t.Id WHERE p.Name = @Name", new { Name = player });
                if (team == null)
                {
                    return null;
                }
                var players = conn.Query<string>("SELECT Name FROM Players WHERE TeamId = @Id", new { Id = team.Id }).ToArray();
                return new FootballTeam
                {
                    Name = team.Name,
                    Country = team.Country,
                    Logo = team.Logo == null ? null : (byte[])team.Logo,
                    Players = players
                };
            }
        }

        static FootballTeam FindTeamByName(string name)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                var team = conn.QueryFirstOrDefault("SELECT Id, Name, Country, Logo FROM Teams WHERE Name = @Name", new { Name = name });
                if (team == null)
                {
                    return null;
                }
                var players = conn.Query<string>("SELECT Name FROM Players WHERE TeamId = @Id", new { Id = team.Id }).ToArray();
                return new FootballTeam
                {
                    Name = team.Name,
                    Country = team.Country,
                    Logo = team.Logo == null ? null : (byte[])team.Logo,
                    Players = players
                };
            }
        }
    }
}
