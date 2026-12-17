using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos.Repositories {
    internal class SalasRepository {
        string connectionString;
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;

        public SalasRepository() {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Encrypt=True;Trust Server Certificate=True";
            this.connection = new SqlConnection(connectionString);
            this.command = new SqlCommand();
        }

        public async Task<List<string>> readSalasAsync() {
            string query = "SELECT DISTINCT * FROM SALA";

            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            await connection.OpenAsync();

            reader = await command.ExecuteReaderAsync();
            List<string> salas = new List<string>();
            while (await reader.ReadAsync())
            {
                salas.Add($"Hospital: {reader["HOSPITAL_COD"]}, Cod sala: {reader["SALA_COD"]}, Nombre: {reader["NOMBRE"]}, Camas: {reader["NUM_CAMA"]}");
            }

            await reader.CloseAsync();
            await connection.CloseAsync();

            return salas;
        }

        public async Task<int> cambiarNombreSalaAsync(string nombreAntiguo, string nuevoNombre, int hospCod) {
            string query = "UPDATE SALA SET NOMBRE = @nuevoNombre WHERE NOMBRE = @nombreAntiguo AND HOSPITAL_COD = @salaCod";
            SqlParameter parmNuevoNombre = new SqlParameter("@nuevoNombre", nuevoNombre);
            SqlParameter parmNombreAntiguo = new SqlParameter("@nombreAntiguo", nombreAntiguo);
            SqlParameter parmSalaCod = new SqlParameter("@salaCod", hospCod);

            command.Parameters.AddWithValue("@nuevoNombre", nuevoNombre);
            command.Parameters.AddWithValue("@nombreAntiguo", nombreAntiguo);
            command.Parameters.AddWithValue("@salaCod", hospCod);

            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            await connection.OpenAsync();
            int afectados = await command.ExecuteNonQueryAsync();
            await connection.CloseAsync();
            command.Parameters.Clear();

            return afectados;
        }
    }
}
