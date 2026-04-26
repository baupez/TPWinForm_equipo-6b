using System.Collections.Generic;
using System.Data.SqlClient;
using CatalogoApp.Data;
using CatalogoApp.Models;

namespace CatalogoApp.Services
{
    public class MarcaService
    {
        public List<Marca> ListarTodas()
        {
            var lista = new List<Marca>();
            string query = "SELECT Id, Descripcion FROM MARCAS ORDER BY Descripcion";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Marca
                        {
                            Id = (int)reader["Id"],
                            Descripcion = reader["Descripcion"]?.ToString()
                        });
                    }
                }
            }
            return lista;
        }
    }
}