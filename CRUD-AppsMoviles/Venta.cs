namespace CRUD_AppsMoviles
{
    public class Venta
    {
        public int Id { get; set; }
        public string Producto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Total { get; set; }
        public string Fecha { get; set; } = string.Empty;
    }
}
