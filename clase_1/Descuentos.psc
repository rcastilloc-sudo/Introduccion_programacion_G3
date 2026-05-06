Algoritmo Ejemplo3
	//Leer el precio de un producto, calcular el descuento del 10% decir
	//el nuevo precio.
	Definir Precio Como real;
	Definir descuentoporcentaje Como Real;
	definir montodescuento Como Real;
	definir nuevoprecio Como Real;
	
	Escribir "Cual es el precio?";
	Leer Precio;
	
	Escribir "Dime el porcentaje de descuento";
	Leer descuentoporcentaje;
	
	montodescuento = precio*(descuentoporcentaje/100);
	nuevoprecio = precio - montodescuento;
	Escribir "Tu descuento es de ", montodescuento;
	Escribir "El total a pagar es ", nuevoprecio;
	
FinAlgoritmo
