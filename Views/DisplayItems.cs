using System.Data;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using System;
using System.Data.SqlClient;


namespace Views
{
    class DisplayItem  
    {
        private SqliteConnection _connection;
        public DisplayItem(SqliteConnection connection)
        {
            
            _connection = connection;
        }

        public void Display(){

            using SqliteCommand command = new SqliteCommand("SELECT * From Catalog;",_connection);


            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine(reader.GetValue(0));
                Console.WriteLine(reader.GetValue(1));
                Console.WriteLine(reader.GetValue(2));
            }

        }

    }
}