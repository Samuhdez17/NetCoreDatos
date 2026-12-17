using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos
{
    public class Data02Parametros {
        string connectionString;
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;

        public Data02Parametros() {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Encrypt=True;Trust Server Certificate=True";
            this.connection = new SqlConnection(connectionString);
            this.command = new SqlCommand();
        }

        public void BuscarEmpleadosDepa(string depa) {
            string query = $"SELECT * FROM EMP WHERE DEPT_NO = {depa}";
            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            connection.Open();
            reader = command.ExecuteReader();

            while (reader.Read()) {
                Console.WriteLine($"Empleado: {reader["APELLIDO"]}, Departamento: {reader["DEPT_NO"]}");
            }
            reader.Close();
            connection.Close();
        }

        public void BuscarEmpleadosDepaParameter(string depa) {
            string query = "SELECT * FROM EMP WHERE DEPT_NO = @depa";
            SqlParameter parm = new SqlParameter("@depa", depa);
            // parm.SqlDbType = System.Data.SqlDbType.Int;
            // parm.Direction = System.Data.ParameterDirection.Input;
            // parm.Value = depa;

            command.Parameters.Add(parm);
            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            connection.Open();
            reader = command.ExecuteReader();

            while (reader.Read()) {
                Console.WriteLine($"Empleado: {reader["APELLIDO"]}, Departamento: {reader["DEPT_NO"]}");
            }
            command.Parameters.Clear();
            reader.Close();
            connection.Close();
        }

        public async Task BuscarEmpleadosDepaAsync(int depa) {
            string query = "SELECT * FROM EMP WHERE DEPT_NO = @depa";
            SqlParameter parm = new SqlParameter("@depa", depa);

            command.Parameters.Add(parm);
            command.Connection = connection;
            command.CommandType = System.Data.CommandType.Text;
            command.CommandText = query;

            await connection.OpenAsync();
            reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync()) {
                Console.WriteLine($"Empleado: {reader["APELLIDO"]}, Departamento: {reader["DEPT_NO"]}");
            }
            command.Parameters.Clear();
            await reader.CloseAsync();
            await connection.CloseAsync();
        }
    }
}
