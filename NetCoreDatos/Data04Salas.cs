using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos {
    internal class Data04Salas {
        string connectionString;
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;

        public Data04Salas() {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Encrypt=True;Trust Server Certificate=True";
            this.connection = new SqlConnection(connectionString);
            this.command = new SqlCommand();
        }

        public async Task readSalasAsync() {
            string query = "SELECT DISTINCT * FROM SALA";

            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            await connection.OpenAsync();

            reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync()) {
                Console.WriteLine($"Hospital: {reader["HOSPITAL_COD"]}, Cod sala: {reader["SALA_COD"]}, Nombre: {reader["NOMBRE"]}, Camas: {reader["NUM_CAMA"]}");
            }

            await reader.CloseAsync();
            await connection.CloseAsync();
        }

        public async Task cambiarNombreSala(string nombreAntiguo, string  nuevoNombre, int salaCod) {
            string query = "UPDATE SALA SET NOMBRE = @nuevoNombre WHERE NOMBRE = @nombreAntiguo AND SALA_COD = @salaCod";
            SqlParameter parmNuevoNombre = new SqlParameter("@nuevoNombre", nuevoNombre);
            SqlParameter parmNombreAntiguo = new SqlParameter("@nombreAntiguo", nombreAntiguo);
            SqlParameter parmSalaCod = new SqlParameter("@salaCod", salaCod);

            parmNuevoNombre.SqlDbType = System.Data.SqlDbType.VarChar;
            parmNuevoNombre.Direction = System.Data.ParameterDirection.Input;
            parmNuevoNombre.Value = nuevoNombre;
            command.Parameters.Add(parmNuevoNombre);

            parmNombreAntiguo.SqlDbType = System.Data.SqlDbType.VarChar;
            parmNombreAntiguo.Direction = System.Data.ParameterDirection.Input;
            parmNombreAntiguo.Value = nombreAntiguo;
            command.Parameters.Add(parmNombreAntiguo);

            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            await connection.CloseAsync();
            command.Parameters.Clear();
        }
    }
}
