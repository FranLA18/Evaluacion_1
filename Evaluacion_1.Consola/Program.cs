using Evaluacion_1.Back;
Console.WriteLine("Programación II - 2026 - Evaluación 1");

Persona persona = new Persona();
Alumno alumno = new Alumno();
Empleado empleado = new Empleado();

// ASIGNAR DATOS A LAS PROPIEDADES DE CADA INSTANCIA
persona.Id = 1;
persona.DNI = "12345678";
persona.Nombre = "Juan Pérez";

alumno.Id = 2;
alumno.DNI = "87654321";
alumno.Nombre = "María Gómez";
alumno.Materia = "Matemáticas";

empleado.ID = 3;
empleado.DNI = "11223344";
empleado.Nombre = "Carlos López";
empleado.CUIL = 2033344556;

// MOSTRAR INFORMACIÓN

persona.MostrarInformacion();
alumno.MostrarInformacion();
empleado.MostrarInformacion();