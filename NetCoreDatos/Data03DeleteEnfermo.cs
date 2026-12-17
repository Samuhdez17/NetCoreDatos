using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos {
    public class Data03DeleteEnfermo {
        string connectionString;
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;

        public Data03DeleteEnfermo() {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Encrypt=True;Trust Server Certificate=True";
            this.connection = new SqlConnection(connectionString);
            this.command = new SqlCommand();
        }

        public async Task EliminarEnfermoAsync(int inscripcion)
        {
            string query = "DELETE FROM ENFERMO WHERE INSCRIPCION = @inscripcion";
            SqlParameter parm = new SqlParameter("@inscripcion", inscripcion);

            command.Parameters.Add(parm);
            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();
            if (rowsAffected > 0) {
                Console.WriteLine($"Se ha eliminado el enfermo con inscripción {inscripcion}.");
            } else {
                Console.WriteLine($"No se encontró ningún enfermo con inscripción {inscripcion}.");
            }

            command.Parameters.Clear();
            await connection.CloseAsync();
        }

        public async Task readEnfermosAsync() {
            string query = "SELECT * FROM ENFERMO";
            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            await connection.OpenAsync();

            reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync()) {
                Console.WriteLine($"Inscripción: {reader["INSCRIPCION"]}, Apellido: {reader["APELLIDO"]}");
            }

            await reader.CloseAsync();
            await connection.CloseAsync();
        }
    }
}
