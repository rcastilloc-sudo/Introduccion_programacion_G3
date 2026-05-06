Algoritmo Ejemplo4
	//Un trabajador tiene su salario, se desea calcular el monto de SEGURO SOCIAL equivale al 7% de su salario
	//mostrar el nuevo salario.
	Definir salario Como Real;
	Definir neto Como Real;
	Definir seguro Como Real;
	
	Escribir "Dime de cuanto es tu salario";
	Leer salario;
	
	seguro = salario*0.07;
	neto = salario-seguro;
	
	Escribir "Se te descuenta ", seguro;
	Escribir "Tu salario neto es ", neto;
	
FinAlgoritmo
