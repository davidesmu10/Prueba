using Microsoft.Data.SqlClient;
using PruebaSimulacion.Dtos;
using PruebaSimulacion.Helpers;
using PruebaSimulacion.Interfaz;
using PruebaSimulacion.Models;
using System.Security.Cryptography.X509Certificates;

namespace PruebaSimulacion.Data
{
    public class ProductData : Iproduct
    {
        LeerConfiguracion leerConfiguracion = new LeerConfiguracion();
        string conexion = "";

        public ProductData()
        {

            conexion = leerConfiguracion.GetConexion();
        }


        public List<Product> Listar(PropudctFilterDTO DTOS)
        {
            try
            {
                var list = new List<Product>();
                using SqlConnection conexionSQL = new SqlConnection(conexion);
                using SqlCommand cmd = new SqlCommand("SP_ListarProductos", conexionSQL)
                {
                    CommandType = System.Data.CommandType.StoredProcedure,
                    CommandTimeout = 100000
                };

                cmd.Parameters.AddWithValue("@Nombre", DTOS.Nombre ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Descripcion", DTOS.Descripcion ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Precio", DTOS.Precio ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IdCategoria", DTOS.IdCategoria ?? (object)DBNull.Value);
                conexionSQL.Open();

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var product = new Product
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Nombre = reader["Nombre"].ToString(),
                        Descripcion = reader["Descripcion"].ToString(),
                        Precio = Convert.ToDecimal(reader["Precio"]),
                        cantidad = Convert.ToInt32(reader["cantidad"]),
                        CategoriaId = Convert.ToInt32(reader["CategoriaId"])
                    };
                    list.Add(product);
                }

                conexionSQL.Close();


                return list;



            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }


        public bool Crear(CrearProdctoDto Product)
        {
            try
            {

                bool Creacion = false;

                using SqlConnection conexionSQL = new SqlConnection(conexion);
                using SqlCommand cmd = new SqlCommand("Sp_crearProducto", conexionSQL)
                {
                    CommandType = System.Data.CommandType.StoredProcedure,
                    CommandTimeout = 100000
                };

                cmd.Parameters.AddWithValue("@Nombre", Product.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", Product.Descripcion);
                cmd.Parameters.AddWithValue("@Precio", Product.Precio);
                cmd.Parameters.AddWithValue("@cantidad", Product.cantidad);
                cmd.Parameters.AddWithValue("@IdCategoria", Product.CategoriaId);
                conexionSQL.Open();

                int filasAfectadas = cmd.ExecuteNonQuery();
                Creacion = filasAfectadas > 0;

                return Creacion;



            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }
        }


        public  async Task <bool> Actualizar(ActualizarProductoDto Product)
        {
            try
            {
                bool Actualizacion = false;
                using SqlConnection conexionSQL = new SqlConnection(conexion);
                using SqlCommand cmd = new SqlCommand("Sp_ActualizarProducto", conexionSQL)
                {
                    CommandType = System.Data.CommandType.StoredProcedure,
                    CommandTimeout = 100000
                };
                cmd.Parameters.AddWithValue("@Id", Product.Id);
                cmd.Parameters.AddWithValue("@Nombre", Product.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", Product.Descripcion);
                cmd.Parameters.AddWithValue("@Precio", Product.Precio);
                cmd.Parameters.AddWithValue("@cantidad", Product.cantidad);
                cmd.Parameters.AddWithValue("@IdCategoria", Product.CategoriaId);
                conexionSQL.Open();
                cmd.ExecuteNonQuery();
                Actualizacion = true;
                return Actualizacion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }
        }




        public bool Eliminar(int Id)
        {
            try
            {
                bool Eliminacion = false;
                using SqlConnection conexionSQL = new SqlConnection(conexion);
                using SqlCommand cmd = new SqlCommand("Sp_EliminarProducto", conexionSQL)
                {
                    CommandType = System.Data.CommandType.StoredProcedure,
                    CommandTimeout = 100000
                };
                cmd.Parameters.AddWithValue("@Id", Id);
                conexionSQL.Open();
                cmd.ExecuteNonQuery();
                Eliminacion = true;
                return Eliminacion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }



        }

     
    }
}
