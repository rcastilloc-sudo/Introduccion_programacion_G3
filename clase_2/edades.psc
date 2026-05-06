Algoritmo edades
	// calcular la edad de una persona
	definir edad Como Real;
	definir dia Como Real;
	definir mes Como Real;
	definir anio Como Real;
	definir anioactual, diactual, mesactual Como Real;
	
	anioactual = 2026;
	diactual = 13;
	mesactual = 3;
	
	Escribir "Dime en que año naciste";
	Leer anio;
	
	Escribir "Dime el dia que naciste";
	Leer dia;
	
	Escribir "Dime en que mes naciste (numero)";
	Leer mes;
	
	edad = anioactual - anio;
	
	Si mes > mesactual Entonces
		edad = edad - 1;
	SiNo
		Si mes = mesactual Y dia > diactual Entonces
			edad = edad - 1;
		FinSi
	FinSi
	
	Escribir "Tu edad es: ", edad, " años";
	
FinAlgoritmo
