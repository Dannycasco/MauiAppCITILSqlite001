using Dapper;
using MauiAppCITILSqlite001.Entidades;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppCITILSqlite001.Persistencia
{
    public class Productos
    {
        private SqliteConnection _conexion;

        public Productos(string nombreBdd)
        {
            string rutaBdd = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd
            );
            _conexion = new SqliteConnection($"Data Source={rutaBdd}");
            _conexion.Open();

            _conexion.Execute(
                @"CREATE TABLE IF NOT EXISTS Productos (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre      TEXT NOT NULL,
                    Descripcion TEXT,
                    Precio      REAL NOT NULL,
                    Stock       INTEGER NOT NULL,
                    CategoriaId INTEGER NOT NULL
                )");
        }

        public Producto Crear(string nombre, string descripcion, double precio, int stock, int categoriaId)
        {
            int nuevoId = _conexion.ExecuteScalar<int>(
                "INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, CategoriaId) " +
                "VALUES (@Nombre, @Descripcion, @Precio, @Stock, @CategoriaId);" +
                "SELECT last_insert_rowid();",
                new
                {
                    Nombre = nombre,
                    Descripcion = descripcion,
                    Precio = precio,
                    Stock = stock,
                    CategoriaId = categoriaId
                }
            );
            return new Producto
            {
                Id = nuevoId,
                Nombre = nombre,
                Descripcion = descripcion,
                Precio = precio,
                Stock = stock,
                CategoriaId = categoriaId
            };
        }

        public List<Producto> Leer()
        {
            return _conexion.Query<Producto>("SELECT * FROM Productos").AsList();
        }

        public Producto LeerPorId(int id)
        {
            return _conexion.QueryFirstOrDefault<Producto>(
                "SELECT * FROM Productos WHERE Id = @Id",
                new { Id = id }
            );
        }

        public List<Producto> LeerPorCategoria(int categoriaId)
        {
            return _conexion.Query<Producto>(
                "SELECT * FROM Productos WHERE CategoriaId = @CategoriaId",
                new { CategoriaId = categoriaId }
            ).AsList();
        }

        public bool Actualizar(int id, string nombre, string descripcion, double precio, int stock, int categoriaId)
        {
            var afectados = _conexion.Execute(
                "UPDATE Productos SET " +
                "Nombre = @Nombre, " +
                "Descripcion = @Descripcion, " +
                "Precio = @Precio, " +
                "Stock = @Stock, " +
                "CategoriaId = @CategoriaId " +
                "WHERE Id = @Id",
                new
                {
                    Id = id,
                    Nombre = nombre,
                    Descripcion = descripcion,
                    Precio = precio,
                    Stock = stock,
                    CategoriaId = categoriaId
                }
            );
            return afectados > 0;
        }

        public bool Eliminar(int id)
        {
            var afectados = _conexion.Execute(
                "DELETE FROM Productos WHERE Id = @Id",
                new { Id = id }
            );
            return afectados > 0;
        }
    }
}