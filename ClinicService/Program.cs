
using ClinicService.Services;
using ClinicService.Services.Impl;
using Microsoft.Data.Sqlite;

namespace ClinicService
{
    public class Program
    {
        // http://sqlitestudio.pl/
        public static void Main(string[] args)
        {

            //ConfigureSqlLiteConnection();

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<IClientRepository, ClientRepository>();

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(configure =>
            {
                configure.EnableAnnotations();
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }

        private static void ConfigureSqlLiteConnection()
        {
            const string connectionString = "Data Source = clinic.db";
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();
            PrepareSchema(connection);
        }

        private static void PrepareSchema(SqliteConnection connection)
        {
            SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DROP TABLE IF EXISTS Consultations";
            command.ExecuteNonQuery();
            command.CommandText = "DROP TABLE IF EXISTS Pets";
            command.ExecuteNonQuery();
            command.CommandText = "DROP TABLE IF EXISTS Clients";
            command.ExecuteNonQuery();

            command.CommandText =
                @"CREATE TABLE clients(ClientID INTEGER PRIMARY KEY,
                Document TEXT,
                SurName TEXT,
                FirstName TEXT,
                Patronymic TEXT,
                Birthday INTEGER)";
            command.ExecuteNonQuery();
            command.CommandText =
                @"CREATE TABLE pets(PetID INTEGER PRIMARY KEY,
                ClientID INTEGER,
                Name TEXT,
                Birthday INTEGER)";
            command.ExecuteNonQuery();
            command.CommandText =
                @"CREATE TABLE consultations(ConsiltationID INTEGER PRIMARY KEY,
                ClientID INTEGER,
                PetID INTEGER,
                ConsultationDate INTEGER,
                Description TEXT)";
            command.ExecuteNonQuery();
        }
    }
}
