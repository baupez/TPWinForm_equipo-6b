using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CatalogoApp.Data;
using CatalogoApp.Models;

namespace CatalogoApp.Services
{
    public class ArticuloService
    {
        // ==================== LISTAR TODOS ====================
        public List<Articulo> ListarTodos()
        {
            var lista = new List<Articulo>();
            string query = @"
                SELECT a.Id, a.Codigo, a.Nombre, a.Descripcion, a.Precio,
                       a.IdMarca, a.IdCategoria,
                       m.Descripcion AS MarcaDescripcion,
                       c.Descripcion AS CategoriaDescripcion
                FROM ARTICULOS a
                LEFT JOIN MARCAS m ON a.IdMarca = m.Id
                LEFT JOIN CATEGORIAS c ON a.IdCategoria = c.Id
                ORDER BY a.Id DESC";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Articulo
                        {
                            Id = (int)reader["Id"],
                            Codigo = reader["Codigo"]?.ToString(),
                            Nombre = reader["Nombre"]?.ToString(),
                            Descripcion = reader["Descripcion"]?.ToString(),
                            Precio = (decimal)reader["Precio"],
                            IdMarca = reader["IdMarca"] as int? ?? 0,
                            IdCategoria = reader["IdCategoria"] as int? ?? 0,
                            MarcaDescripcion = reader["MarcaDescripcion"]?.ToString(),
                            CategoriaDescripcion = reader["CategoriaDescripcion"]?.ToString()
                        });
                    }
                }
            }
            return lista;
        }

        // ==================== OBTENER POR ID ====================
        public Articulo ObtenerPorId(int id)
        {
            Articulo articulo = null;
            string query = @"
                SELECT a.Id, a.Codigo, a.Nombre, a.Descripcion, a.Precio,
                       a.IdMarca, a.IdCategoria,
                       m.Descripcion AS MarcaDescripcion,
                       c.Descripcion AS CategoriaDescripcion
                FROM ARTICULOS a
                LEFT JOIN MARCAS m ON a.IdMarca = m.Id
                LEFT JOIN CATEGORIAS c ON a.IdCategoria = c.Id
                WHERE a.Id = @Id";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            articulo = new Articulo
                            {
                                Id = (int)reader["Id"],
                                Codigo = reader["Codigo"]?.ToString(),
                                Nombre = reader["Nombre"]?.ToString(),
                                Descripcion = reader["Descripcion"]?.ToString(),
                                Precio = (decimal)reader["Precio"],
                                IdMarca = reader["IdMarca"] as int? ?? 0,
                                IdCategoria = reader["IdCategoria"] as int? ?? 0,
                                MarcaDescripcion = reader["MarcaDescripcion"]?.ToString(),
                                CategoriaDescripcion = reader["CategoriaDescripcion"]?.ToString()
                            };
                        }
                    }
                }
            }

            // Cargar imágenes del artículo
            if (articulo != null)
            {
                articulo.Imagenes = ObtenerImagenesPorArticulo(id);
            }

            return articulo;
        }

        // ==================== OBTENER IMÁGENES ====================
        private List<Imagen> ObtenerImagenesPorArticulo(int idArticulo)
        {
            var imagenes = new List<Imagen>();
            string query = "SELECT Id, IdArticulo, ImagenUrl FROM IMAGENES WHERE IdArticulo = @IdArticulo";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IdArticulo", idArticulo);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            imagenes.Add(new Imagen
                            {
                                Id = (int)reader["Id"],
                                IdArticulo = (int)reader["IdArticulo"],
                                ImagenUrl = reader["ImagenUrl"]?.ToString()
                            });
                        }
                    }
                }
            }
            return imagenes;
        }

        // ==================== INSERTAR ====================
        public void Insertar(Articulo articulo, List<string> imagenesUrls)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // Insertar artículo
                string insertArticulo = @"
                    INSERT INTO ARTICULOS (Codigo, Nombre, Descripcion, IdMarca, IdCategoria, Precio)
                    VALUES (@Codigo, @Nombre, @Descripcion, @IdMarca, @IdCategoria, @Precio);
                    SELECT SCOPE_IDENTITY();";

                int idArticulo;
                using (var cmd = new SqlCommand(insertArticulo, conn))
                {
                    cmd.Parameters.AddWithValue("@Codigo", articulo.Codigo);
                    cmd.Parameters.AddWithValue("@Nombre", articulo.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", (object)articulo.Descripcion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdMarca", articulo.IdMarca);
                    cmd.Parameters.AddWithValue("@IdCategoria", articulo.IdCategoria);
                    cmd.Parameters.AddWithValue("@Precio", articulo.Precio);

                    idArticulo = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Insertar imágenes
                InsertarImagenes(idArticulo, imagenesUrls, conn);
            }
        }

        // ==================== ACTUALIZAR ====================
        public void Actualizar(Articulo articulo, List<string> imagenesUrls)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // Actualizar artículo
                string updateArticulo = @"
                    UPDATE ARTICULOS 
                    SET Codigo = @Codigo,
                        Nombre = @Nombre,
                        Descripcion = @Descripcion,
                        IdMarca = @IdMarca,
                        IdCategoria = @IdCategoria,
                        Precio = @Precio
                    WHERE Id = @Id";

                using (var cmd = new SqlCommand(updateArticulo, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", articulo.Id);
                    cmd.Parameters.AddWithValue("@Codigo", articulo.Codigo);
                    cmd.Parameters.AddWithValue("@Nombre", articulo.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", (object)articulo.Descripcion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdMarca", articulo.IdMarca);
                    cmd.Parameters.AddWithValue("@IdCategoria", articulo.IdCategoria);
                    cmd.Parameters.AddWithValue("@Precio", articulo.Precio);
                    cmd.ExecuteNonQuery();
                }

                // Eliminar imágenes viejas
                string deleteImagenes = "DELETE FROM IMAGENES WHERE IdArticulo = @IdArticulo";
                using (var cmd = new SqlCommand(deleteImagenes, conn))
                {
                    cmd.Parameters.AddWithValue("@IdArticulo", articulo.Id);
                    cmd.ExecuteNonQuery();
                }

                // Insertar nuevas imágenes
                InsertarImagenes(articulo.Id, imagenesUrls, conn);
            }
        }

        // ==================== ELIMINAR ====================
        public void Eliminar(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // Primero eliminar imágenes relacionadas
                string deleteImagenes = "DELETE FROM IMAGENES WHERE IdArticulo = @Id";
                using (var cmd = new SqlCommand(deleteImagenes, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }

                // Luego eliminar artículo
                string deleteArticulo = "DELETE FROM ARTICULOS WHERE Id = @Id";
                using (var cmd = new SqlCommand(deleteArticulo, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==================== BUSCAR ====================
        public List<Articulo> Buscar(string texto, int? idMarca, int? idCategoria)
        {
            var lista = new List<Articulo>();
            string query = @"
                SELECT a.Id, a.Codigo, a.Nombre, a.Descripcion, a.Precio,
                       a.IdMarca, a.IdCategoria,
                       m.Descripcion AS MarcaDescripcion,
                       c.Descripcion AS CategoriaDescripcion
                FROM ARTICULOS a
                LEFT JOIN MARCAS m ON a.IdMarca = m.Id
                LEFT JOIN CATEGORIAS c ON a.IdCategoria = c.Id
                WHERE 1=1";

            if (!string.IsNullOrEmpty(texto))
                query += " AND (a.Codigo LIKE @texto OR a.Nombre LIKE @texto OR a.Descripcion LIKE @texto)";
            if (idMarca.HasValue)
                query += " AND a.IdMarca = @idMarca";
            if (idCategoria.HasValue)
                query += " AND a.IdCategoria = @idCategoria";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(texto))
                        cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");
                    if (idMarca.HasValue)
                        cmd.Parameters.AddWithValue("@idMarca", idMarca.Value);
                    if (idCategoria.HasValue)
                        cmd.Parameters.AddWithValue("@idCategoria", idCategoria.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Articulo
                            {
                                Id = (int)reader["Id"],
                                Codigo = reader["Codigo"]?.ToString(),
                                Nombre = reader["Nombre"]?.ToString(),
                                Descripcion = reader["Descripcion"]?.ToString(),
                                Precio = (decimal)reader["Precio"],
                                IdMarca = reader["IdMarca"] as int? ?? 0,
                                IdCategoria = reader["IdCategoria"] as int? ?? 0,
                                MarcaDescripcion = reader["MarcaDescripcion"]?.ToString(),
                                CategoriaDescripcion = reader["CategoriaDescripcion"]?.ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        // ==================== MÉTODO PRIVADO PARA INSERTAR IMÁGENES ====================
        private void InsertarImagenes(int idArticulo, List<string> urls, SqlConnection conn)
        {
            string insertImagen = "INSERT INTO IMAGENES (IdArticulo, ImagenUrl) VALUES (@IdArticulo, @ImagenUrl)";

            foreach (string url in urls)
            {
                using (var cmd = new SqlCommand(insertImagen, conn))
                {
                    cmd.Parameters.AddWithValue("@IdArticulo", idArticulo);
                    cmd.Parameters.AddWithValue("@ImagenUrl", url);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}