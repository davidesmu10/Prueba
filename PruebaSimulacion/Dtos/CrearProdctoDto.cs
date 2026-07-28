namespace PruebaSimulacion.Dtos
{
    public class CrearProdctoDto
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set;}
        public decimal Precio { get; set; }
        public int cantidad { get; set; }

        public int CategoriaId { get; set; }

    }
}
