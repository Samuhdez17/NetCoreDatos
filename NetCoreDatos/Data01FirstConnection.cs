using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos {
    public class Data01FirstConnection {
        string connectionString;
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;

        public Data01FirstConnection() {
            connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Encrypt=True;Trust Server Certificate=True";
            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            connection.StateChange += connectionStateChanged;
        }

        private void connectionStateChanged(object sender, System.Data.StateChangeEventArgs e) {
            Console.WriteLine($"Estado de la conexión: {e.CurrentState}");
        }

        public void Conectar() {
            if (this.connection.State == System.Data.ConnectionState.Open) {
                Console.WriteLine("La conexión ya está abierta");

            } else {
                this.connection.Open();
            }
        }

        public void Desconectar() {
            this.connection.Close();
        }
        public void leerDatos() {
            string sql = "SELECT * FROM EMP";
            this.command.Connection = this.connection;
            this.command.CommandType= System.Data.CommandType.Text;
            this.command.CommandText = sql;
            this.reader = this.command.ExecuteReader();

            List<string> nombresColumnas = new List<string>();
            for (int i = 0; i < this.reader.FieldCount; i++) {
                nombresColumnas.Add(this.reader.GetName(i));
                // Console.WriteLine($"Columna {i}: {this.reader.GetName(i)}");
            }

            // Escribimos las columnas en una linea
            foreach (string col in nombresColumnas) {
                Console.Write($"    {col}   |");
            }
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            while (reader.Read()) {
                Console.WriteLine($"                {reader["APELLIDO"]}    |");
            }
            reader.Close();
        }
    }
}
