using System;
using System.Collections.Generic;
using System.Text;

namespace Evaluacion_1.Back
{
    public class Empleado : IPersona
    {
        public int ID { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }

        public int CUIL { get; set; }


        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {ID}, CUIL: {CUIL}, Nombre: {Nombre}");
        }


    }
}
