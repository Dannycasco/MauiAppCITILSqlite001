using Dapper;
using MauiAppCITILSqlite001.Entidades;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppCITILSqlite001.Persistencia
{
    public class Categorias
    {
        private SqliteConnection _conexion;

        public Categorias(string nombreBdd)
        {
            string rutaBdd = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd
            );
            _conexion = new SqliteConnection($"Data Source={rutaBdd}");
            _conexion.Open();

            _conexion.Execute(
                @"CREATE TABLE IF NOT EXISTS Categorias (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre      TEXT NOT NULL,
                    Descripcion TEXT
                )");

        }

        public Categoria Crear(string nombre, string descripcion)
        {
            var nuevoId = _conexion.ExecuteScalar<int>(
               "INSERT INTO Categorias (Nombre, Descripcion) VALUES (@Nombre, @Descripcion);" +
               "SELECT last_insert_rowid();",
               new { Nombre = nombre, Descripcion = descripcion }
           );

            return new Categoria
            {
                Id = nuevoId,
                Nombre = nombre,
                Descripcion = descripcion
            };
        }

        public List<Categoria> Leer()
        {
            return _conexion.Query<Categoria>("SELECT * FROM Categorias").AsList();
        }

        public Categoria LeerPorId(int id)
        {
            return _conexion.QueryFirstOrDefault<Categoria>(
                "SELECT * FROM Categorias WHERE Id = @Id",
                new { Id = id }
            );
        }

        public bool Actualizar(int id, string nombre, string descripcion)
        {
            var afectados = _conexion.Execute(
                "UPDATE Categorias SET Nombre = @Nombre, Descripcion = @Descripcion WHERE Id = @Id",
                new { Id = id, Nombre = nombre, Descripcion = descripcion }
            );
            return afectados > 0;
        }

        public bool Eliminar(int id)
        {
            var afectados = _conexion.Execute(
                "DELETE FROM Categorias WHERE Id = @Id",
                new { Id = id }
            );
            return afectados > 0;
        }
    }
}