using Microsoft.Data.Sqlite;
using System;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var connection = new SqliteConnection("Data Source=ukoly.db");
            connection.Open();
            Console.WriteLine(connection.State);

            using var command = connection.CreateCommand();

            command.CommandText = @"
                create table if not exists Ukoly
                (
                    Id integer primary key autoincrement,
                    Nazev text not null,
                    Priorita integer not null,
                    Splneno integer default 0
                )
                ";
            command.ExecuteNonQuery();

            int moznost = -1;

            while (moznost != 0)
            {
                Console.WriteLine("\n===== SPRAVCE UKOLU =====");
                Console.WriteLine("1 - Pridat ukol");
                Console.WriteLine("2 - Vypsat vsechny ukoly");
                Console.WriteLine("3 - Vypsat nesplnene ukoly");
                Console.WriteLine("4 - Vyhledat podle priority");
                Console.WriteLine("5 - Seradit podle priority");
                Console.WriteLine("0 - Konec");
                Console.WriteLine("==========================");

                Console.Write("Vyber moznost: ");

                if (!int.TryParse(Console.ReadLine(), out moznost))
                {
                    Console.WriteLine("Zadej číslo nabídky.");
                    moznost = -1;
                    continue;
                }

                if (moznost < 0 || moznost > 5)
                {
                    Console.WriteLine("Neplatna volba");
                }
                else
                {
                    if (moznost == 1)
                    {
                        PridejUkol();
                    }
                    if (moznost == 2)
                    {
                        ukazUlohy();
                    }
                    if (moznost == 3)
                    {
                        ukazNesplneneUlohy();
                    }
                    if (moznost == 4)
                    {
                        Console.Write("Zadej prioritu: ");

                        if (int.TryParse(Console.ReadLine(), out int priorita)
                            && priorita >= 1 && priorita <= 3)
                        {
                            ukazeUlohypodlePriority(priorita);
                        }
                        else
                        {
                            Console.WriteLine("Neplatna priorita!");
                        }
                    }
                    if (moznost == 5)
                    {
                        seradPrioritu();
                    }
                    if (moznost == 0)
                    {
                        Console.WriteLine("Konec programu.");
                    }
                }
            }
        }

        static void PridejUkol()
        {
            Console.Write("Zadej název úkolu: ");
            string nazev = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nazev))
            {
                Console.WriteLine("Nazev nesmi byt prazdny!");
                return;
            }

            Console.Write("Zadej prioritu: ");

            if (!int.TryParse(Console.ReadLine(), out int priorita))
            {
                Console.WriteLine("Priorita musi byt cislo!");
                return;
            }

            if (priorita < 1 || priorita > 3)
            {
                Console.WriteLine("Priorita musi byt od 1 do 3.");
                return;
            }

            vlozUlohu(nazev, priorita);
            Console.WriteLine("Ukol byl pridan.");
        }

        static void vlozUlohu(string nazev, int priorita)
        {
            using var connection = new SqliteConnection("Data Source=ukoly.db");
            connection.Open();

            using var insertCommand = connection.CreateCommand();

            insertCommand.CommandText = @"
                Insert into Ukoly(Nazev, Priorita, Splneno)
                values($nazev, $priorita, 0);";

            insertCommand.Parameters.AddWithValue("$nazev", nazev);
            insertCommand.Parameters.AddWithValue("$priorita", priorita);

            insertCommand.ExecuteNonQuery();
        }

        static void ukazUlohy()
        {
            using var connection = new SqliteConnection("Data Source=ukoly.db");
            connection.Open();

            using var selectCommand = connection.CreateCommand();

            selectCommand.CommandText = @"
                Select * from Ukoly";

            using var reader = selectCommand.ExecuteReader();

            bool nalezeno = false;

            while (reader.Read())
            {
                nalezeno = true;

                int id = reader.GetInt32(0);
                string nazev1 = reader.GetString(1);
                int priorita1 = reader.GetInt32(2);
                int splneno = reader.GetInt32(3);

                Console.WriteLine($"{id}, {nazev1}, {priorita1}, {splneno}");
            }

            if (!nalezeno)
            {
                Console.WriteLine("Zadne ukoly nebyly nalezeny.");
            }
        }

        static void ukazNesplneneUlohy()
        {
            using var connection = new SqliteConnection("Data Source=ukoly.db");
            connection.Open();

            using var selectCommand = connection.CreateCommand();

            selectCommand.CommandText = @"
                Select * from Ukoly WHERE splneno=0;";

            using var reader = selectCommand.ExecuteReader();

            bool nalezeno = false;

            while (reader.Read())
            {
                nalezeno = true;

                int id = reader.GetInt32(0);
                string nazev1 = reader.GetString(1);
                int priorita1 = reader.GetInt32(2);
                int splneno = reader.GetInt32(3);

                Console.WriteLine($"{id}, {nazev1}, {priorita1}, {splneno}");
            }

            if (!nalezeno)
            {
                Console.WriteLine("Zadne nesplnene ukoly nebyly nalezeny.");
            }
        }

        static void ukazeUlohypodlePriority(int priorita)
        {
            using var connection = new SqliteConnection("Data Source=ukoly.db");
            connection.Open();

            using var selectCommand = connection.CreateCommand();

            selectCommand.CommandText = @"
                Select * from Ukoly WHERE priorita=@priorita;";

            selectCommand.Parameters.AddWithValue("@priorita", priorita);

            using var reader = selectCommand.ExecuteReader();

            bool nalezeno = false;

            while (reader.Read())
            {
                nalezeno = true;

                int id = reader.GetInt32(0);
                string nazev1 = reader.GetString(1);
                int priorita1 = reader.GetInt32(2);
                int splneno = reader.GetInt32(3);

                Console.WriteLine($"{id}, {nazev1}, {priorita1}, {splneno}");
            }

            if (!nalezeno)
            {
                Console.WriteLine("Zadne ukoly s touto prioritou nebyly nalezeny.");
            }
        }

        static void seradPrioritu()
        {
            using var connection = new SqliteConnection("Data Source=ukoly.db");
            connection.Open();

            using var selectCommand = connection.CreateCommand();

            selectCommand.CommandText = @"
                Select * from Ukoly ORDER BY priorita DESC;";

            using var reader = selectCommand.ExecuteReader();

            bool nalezeno = false;

            while (reader.Read())
            {
                nalezeno = true;

                int id = reader.GetInt32(0);
                string nazev1 = reader.GetString(1);
                int priorita1 = reader.GetInt32(2);
                int splneno = reader.GetInt32(3);

                Console.WriteLine($"{id}, {nazev1}, {priorita1}, {splneno}");
            }

            if (!nalezeno)
            {
                Console.WriteLine("Zadne ukoly nebyly nalezeny.");
            }
        }
    }
}
