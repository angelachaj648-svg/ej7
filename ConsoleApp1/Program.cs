double precioFinal = Descuento(100, 10);
Console.WriteLine("Precio con descuento: " + precioFinal);
static double Descuento(double precio, double descuento)
{
	return precio - (precio * descuento / 100);
}
