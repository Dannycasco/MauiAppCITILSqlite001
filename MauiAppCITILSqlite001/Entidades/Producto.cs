using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppCITILSqlite001.Entidades
{
    public class Producto
    {
        public int Id { get; set; }                 // PK
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }            // FK
    }
}