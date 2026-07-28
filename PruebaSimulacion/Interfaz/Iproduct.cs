using PruebaSimulacion.Dtos;
using PruebaSimulacion.Models;

namespace PruebaSimulacion.Interfaz
{
    public interface Iproduct
    {

        List<Product> Listar(PropudctFilterDTO? DTOS);
        bool Crear(CrearProdctoDto DTOS);
        Task <bool> Actualizar(ActualizarProductoDto DTOS);
        bool Eliminar(int Id);

    }
}
