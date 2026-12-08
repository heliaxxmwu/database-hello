using Microsoft.Data.Sqlite;
using System;
using System.Xml.Linq;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var connection = new SqliteConnection("Data Source= ukoly.db");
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

            Console.WriteLine("\n===== SPRAVCE UKOLU =====");
            Console.WriteLine("1 - Pridat ukol");
            Console.WriteLine("2 - Vypsat vsechny ukoly");
            Console.WriteLine("3 - Vypsat nesplnene ukoly");
            Console.WriteLine("4 - Vyhledat podle priority");
            Console.WriteLine("5 - Seradit podle priority");
            Console.WriteLine("0 - Konec");
            Console.WriteLine("==========================");

            Console.Write("Vyber moznost: ");
            int moznost = int.Parse(Console.ReadLine());
            if (moznost < 0 || moznost > 5)
            {
                Console.WriteLine("Neplatná volba");
            }
            else{
                while (moznost != 0)
                {
                    if (moznost == 1)
                    {
                        PridejUkol();
                        break;
                    }
                    if (moznost == 2)
                    {
                        ukazUlohy();
                        break;
                    }
                    if (moznost == 3)
                    {
                        ukazNesplneneUlohy();
                            break;
                    }
                    if (moznost == 4)
                    {
                        Console.Write("Zadej prioritu: ");
                        int priorita = int.Parse(Console.ReadLine());
                        ukazeUlohypodlePriority(priorita);
                        break;
                    }
                    if (moznost == 5)
                    {
                        seradPrioritu();
                        break;
                    }
                }
                if (moznost == 0)
                {
                    Console.WriteLine("Konec programu.");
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
            int priorita = int.Parse(Console.ReadLine());
            if (priorita < 1)
            {
                Console.WriteLine("Priorita musi byt cminimalne 1.");
                return;
            }

            vlozUlohu(nazev, priorita);
        }

            static void vlozUlohu(string nazev, int priorita)
            {
                using var connection = new SqliteConnection("Data Source= ukoly.db");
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
                using var connection = new SqliteConnection("Data Source= ukoly.db");
                connection.Open();
                using var selectCommand = connection.CreateCommand();

                selectCommand.CommandText = @"
                Select * from Ukoly";

                using var reader = selectCommand.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string nazev1 = reader.GetString(1);
                    int priorita1 = reader.GetInt32(2);
                    int splneno = reader.GetInt32(3);

                    Console.WriteLine($"{id}, {nazev1}, {priorita1}, {splneno}");
                }

            }

        static void ukazNesplneneUlohy()
        {
            using var connection = new SqliteConnection("Data Source= ukoly.db");
            connection.Open();
            using var selectCommand = connection.CreateCommand();

            selectCommand.CommandText = @"
                Select * from Ukoly WHERE splneno=0;";

            using var reader = selectCommand.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nazev1 = reader.GetString(1);
                int priorita1 = reader.GetInt32(2);
                int splneno = reader.GetInt32(3);

                Console.WriteLine($"{id}, {nazev1}, {priorita1}, {splneno}");
            }

        }
        static void ukazeUlohypodlePriority(int priorita)
        {
            using var connection = new SqliteConnection("Data Source= ukoly.db");
            connection.Open();
            using var selectCommand = connection.CreateCommand();

            selectCommand.CommandText = @"
                Select * from Ukoly WHERE priorita=@priorita;";
            using var insertCommand = connection.CreateCommand();
            insertCommand.Parameters.AddWithValue("$priorita", priorita);


            using var reader = selectCommand.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nazev1 = reader.GetString(1);
                int priorita1 = reader.GetInt32(2);
                int splneno = reader.GetInt32(3);

                Console.WriteLine($"{id}, {nazev1}, {priorita1}, {splneno}");
            }

        }
        static void seradPrioritu()
        {
            using var connection = new SqliteConnection("Data Source= ukoly.db");
            connection.Open();
            using var selectCommand = connection.CreateCommand();

            selectCommand.CommandText = @"
                Select * from Ukoly ORDER BY priorita DESC;";

            using var reader = selectCommand.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nazev1 = reader.GetString(1);
                int splneno = reader.GetInt32(3);

                Console.WriteLine($"{id}, {nazev1}, {splneno}");
            }
        }
    }
}
            