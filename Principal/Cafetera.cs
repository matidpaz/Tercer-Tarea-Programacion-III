using Principal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Principal
{
    class Cafetera
    {
        private int capacidadMl;
        private int nivelMl;

        public int CapacidadMl
        {
            get { return capacidadMl; }
            set
            {
                if (value > 0)
                {
                    this.capacidadMl = value;
                }
                else
                {
                    Console.WriteLine("La capacidad debe ser mayor a 0");
                }
            }
        }
        public int NivelMl
        {
            get { return nivelMl; }
            set
            {
                if (value > 0)
                {
                    this.nivelMl = value;
                }
                else
                {
                    Console.WriteLine("El nivel debe ser mayor a 0");
                }
            }
        }
        public Cafetera()
        {
            this.capacidadMl = 1000;
            this.nivelMl = 0;
        }

        public Cafetera(int capacidad, int nivel)
        {
            this.CapacidadMl = capacidad;
            this.NivelMl = nivel;
        }
        public void cargarAgua(int ml)
        {
            if ((this.capacidadMl - this.nivelMl) > 0)
            {
                int valorVacio = this.capacidadMl - this.nivelMl;
                if (valorVacio >= ml)
                {
                    this.NivelMl = this.nivelMl + ml;
                    Console.WriteLine("Carga de agua finalizada con exito. Nivel actual: " + this.nivelMl);
                }
                else
                {
                    this.nivelMl = this.capacidadMl;
                    Console.WriteLine("Carga completada con exito a su maxima capacidad (" + this.capacidadMl + " Ml). Solo se pudo cargar " + valorVacio + " Ml. de agua. Sobraron " + (ml-valorVacio) + "Ml");
                }
            }
            else
            {
                Console.WriteLine("No se puede cargar mas agua. El nivel ya esta en su maxima Capacidad");
            }
        }

        public void servirTaza()
        {
            if (this.nivelMl >= 200)
            {
                this.nivelMl -= 200;
                Console.WriteLine("Se sirvio una taza de 200 ml con exito. Quedan " + this.nivelMl + " disponibles");
            }
            else
            {
                Console.WriteLine("No hay suficiente café para servir esa cantidad. Disponible " + this.nivelMl + " ml");
            }
        }

        public void servirTaza(int ml)
        {
            if (this.nivelMl >= ml)
            {
                this.nivelMl -= ml;
                Console.WriteLine("Se sirvio una taza de " + ml + " ml con exito. Quedan " + this.nivelMl + " disponibles");
            }
            else
            {
                Console.WriteLine("No se puede servir una taza de " + ml + " ml. Disponible " + this.nivelMl + " ml");
            }
        }
        public void mostrarEstado()
        {
            Console.WriteLine("Capacidad: " + this.capacidadMl + " Ml");
            Console.WriteLine("Nivel: " + this.nivelMl+ " Ml");
        }
    }
}
/*3) Cafetera
Clase: Cafetera
Propiedades: int CapacidadMl, int NivelMl
Constructores:
• Vacío: CapacidadMl = 1000, NivelMl = 0.
• Con capacidadInicial y nivelInicial (validar 0 ≤ nivel ≤ capacidad).
Métodos:
• void CargarAgua(int ml): suma al nivel (sin exceder).
• int ServirTaza(): sirve 200 ml por defecto (si alcanza); devuelve ml realmente servidos.
• Sobrecarga: int ServirTaza(int ml): sirve cantidad pedida si alcanza.
• void MostrarEstado(): “Nivel: X / Y ml”.
Validaciones/mensajes:
• Si no alcanza: “No hay suficiente café para servir esa cantidad.”
• Si al cargar excede: “Capacidad superada. Se cargó hasta el máximo.”
Pruebas mínimas:
• Cargar 500 ml, servir taza default (200), mostrar 300 restantes.
• Intentar servir 400: mensaje de insuficiente, sin cambios.*/