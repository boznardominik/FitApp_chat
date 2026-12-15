using FitApp_Test_1.Enums;
using FitApp_Test_1.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Tmds.DBus.Protocol;

namespace FitApp_Test_1.Services;

public sealed class FitAppRepository
{
    private readonly string _connectionString;

    public FitAppRepository()
    {
        var appDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FitApp_Test_1");

        Directory.CreateDirectory(appDataFolder);

        var databasePath = Path.Combine(appDataFolder, "fitapp.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            ForeignKeys = true
        }.ToString();

        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Profile (
                Id                INTEGER PRIMARY KEY AUTOINCREMENT,
                Name              TEXT NOT NULL,
                Gender            INTEGER NOT NULL,
                Weight            REAL NOT NULL,
                Height            REAL NOT NULL,  
                Birth             INTEGER NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Activity (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                ProfileId    INTEGER NOT NULL REFERENCES Profile(Id) ON DELETE CASCADE,
                Title        TEXT NOT NULL,
                Type         INTEGER NOT NULL,
                Distance     REAL NOT NULL,
                Pace         REAL NOT NULL,
                Elevation    REAL NOT NULL,
                Date         TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }
    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }
    public List<Profile> GetProfiles()
    {
        var profiles = new List<Profile>();

        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id,Name, Gender, Weight,Height, Birth
            FROM Profile
            ORDER BY Id;
            """;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            profiles.Add(ReadProfile(reader));
        }
        return profiles;
    }
    public Profile? GetProfile(int id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Gender, Weight, Height, Birth
            FROM Profile
            WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();


        // return reader.Read() ? ReadProfile(reader) : null; // to je kratak verzija kode spodaj
        if (reader.Read())
        {
            return ReadProfile(reader);
        }
        else
        {
            return null; 
        }

    }
    public static Profile ReadProfile(SqliteDataReader reader)
    {
        return new Profile(
             (Gender)reader.GetInt32(2),
             reader.GetDouble(3),
             reader.GetDouble(4),
             reader.GetInt32(5)
             )
        {
            Id   = reader.GetInt32(0),
            Name = reader.GetString(1)
        };

    }
    public int SaveProfile(Profile profile)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();

        if (profile.Id == 0)
        {
            command.CommandText = """
                INSERT INTO Profile (Name, Gender, Weight, Height, Birth)
                VALUES ($name, $gender, $weight,$height, $birth);
                SELECT last_insert_rowid();
                """;
        }
        else
        {
            command.CommandText = """
                UPDATE Profile
                SET Name = $name,
                    Gender = $gender,
                    Weight = $weight,
                    Height = $height, 
                    Birth = $birth
                WHERE Id = $id;
                SELECT Id FROM Profile WHERE Id = $id;
                """;
            command.Parameters.AddWithValue("$id", profile.Id);
        }
        

        command.Parameters.AddWithValue("$name", profile.Name);
        command.Parameters.AddWithValue("$gender", (int)profile.Gender);
        command.Parameters.AddWithValue("$weight", profile.Weight);
        command.Parameters.AddWithValue("$height", profile.Height);
        command.Parameters.AddWithValue("$birth", profile.Birth);


        profile.Id = Convert.ToInt32(command.ExecuteScalar());
        return profile.Id;
    }

    public void DeleteProfile(int profileID)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM Activity
            WHERE ProfileId = $profileId;

            DELETE FROM Profile
            WHERE Id = $profileId;

            """;
        command.Parameters.AddWithValue("$profileId", profileID);
        command.ExecuteNonQuery();
    }

    public List<FitActivity> GetActivities(int profileId)
    {
        var activities = new List<FitActivity>();

        using var connection = OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, Title, Type, Distance, Pace, Elevation, Date
            FROM Activity
            WHERE ProfileId = $profileId
            ORDER BY Id DESC;
            """;
        command.Parameters.AddWithValue("$profileId", profileId);

        using var reader = command.ExecuteReader();
        while(reader.Read())
        {
            var activity = new FitActivity(
                reader.GetString(1),
                (ActivityType)reader.GetInt32(2),
                reader.GetDouble(3),
                reader.GetDouble(4),
                reader.GetDouble(5),
                DateOnly.Parse(reader.GetString(6)))
            {
                Id = reader.GetInt32(0)
            };
            activities.Add(activity);
        }
        return activities;
    }
    public void AddActivity(int profileId, FitActivity activity)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();  // not necessary
        using var command = connection.CreateCommand();

        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Activity (ProfileId,Title,Type,Distance,Pace,Elevation,Date)
            VALUES ($profileId, $title, $type, $distance, $pace, $elevation,$date);
            """;
        command.Parameters.AddWithValue("$profileId", profileId);
        command.Parameters.AddWithValue("$title", activity.Title);
        command.Parameters.AddWithValue("$type", (int)activity.Type);
        command.Parameters.AddWithValue("$distance", activity.Distance);
        command.Parameters.AddWithValue("$pace", activity.Pace);
        command.Parameters.AddWithValue("$elevation", activity.Elevation);
       // command.Parameters.AddWithValue("$date", activity.Date);
        command.Parameters.AddWithValue(
            "$date",
             activity.Date.ToString("yyyy-MM-dd"));   // lahko bi tudi tako naredil, vendar microsoft.data.sqlite ve kako mora obilovati string za v tekstovno obliko

        command.ExecuteNonQuery();
        transaction.Commit();
    }

    public void DeleteActivity(int profileId, FitActivity activity)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM Activity
            WHERE ProfileId = $profileId AND Id = $activityId;
            """;
        command.Parameters.AddWithValue("$profileId", profileId);
        command.Parameters.AddWithValue("$activityId", activity.Id);
        command.ExecuteNonQuery();
    }


    

}
