using System;

namespace FigurasGeometricas
{
    abstract class FiguraGeometrica
    {
        public abstract string Descripcion();
        public abstract double Area();

        // Método auxiliar para leer números de manera segura
        protected static double LeerNumero(string mensaje)
        {
            double valor;
            while (true)
            {
                Console.Write(mensaje);
                if (double.TryParse(Console.ReadLine(), out valor) && valor > 0)
                    return valor;
                Console.WriteLine("Error: Ingresa un número válido y mayor que cero.");
            }
        }
    }

    class Cuadrilatero : FiguraGeometrica
    {
        private double baseCuadrilatero;
        private double altura;

        public Cuadrilatero(double baseCuadrilatero, double altura)
        {
            this.baseCuadrilatero = baseCuadrilatero;
            this.altura = altura;
        }

        public override string Descripcion() => "Figura Geométrica: Cuadrilátero";
        public override double Area() => baseCuadrilatero * altura;
    }

    class Triangulo : FiguraGeometrica
    {
        private double baseTriangulo;
        private double altura;

        public Triangulo(double baseTriangulo, double altura)
        {
            this.baseTriangulo = baseTriangulo;
            this.altura = altura;
        }

        public override string Descripcion() => "Figura Geométrica: Triángulo";
        public override double Area() => (baseTriangulo * altura) / 2;
    }

    class Circulo : FiguraGeometrica
    {
        private double radio;

        public Circulo(double radio)
        {
            this.radio = radio;
        }

        public override string Descripcion() => "Figura Geométrica: Círculo";
        public override double Area() => Math.PI * Math.Pow(radio, 2);
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione una figura geométrica:");
            Console.WriteLine("1. Cuadrilátero");
            Console.WriteLine("2. Triángulo");
            Console.WriteLine("3. Círculo");

            int opcion = LeerOpcion(1, 3);

            FiguraGeometrica figura = opcion switch
            {
                1 => new Cuadrilatero(FiguraGeometrica.LeerNumero("Ingresa la base: "),
                                      FiguraGeometrica.LeerNumero("Ingresa la altura: ")),
                2 => new Triangulo(FiguraGeometrica.LeerNumero("Ingresa la base: "),
                                   FiguraGeometrica.LeerNumero("Ingresa la altura: ")),
                3 => new Circulo(FiguraGeometrica.LeerNumero("Ingresa el radio: ")),
                _ => throw new InvalidOperationException("Opción inválida")
            };

            Console.WriteLine($"\n{figura.Descripcion()}");
            Console.WriteLine($"Área: {figura.Area():F2}");
            Console.ReadKey();
        }

        // Método para leer opción de menú válida
        static int LeerOpcion(int min, int max)
        {
            int opcion;
            while (true)
            {
                Console.Write("Ingrese un número entero: ");
                if (int.TryParse(Console.ReadLine(), out opcion) && opcion >= min && opcion <= max)
                    return opcion;
                Console.WriteLine($"Error: Debe ingresar un número entre {min} y {max}.");
            }
        }
    }
}