/*using System;

class Program
{
    static void Main()
    {
        int cantidadNotas;

        // Solicitar cantidad de calificaciones
        while (true)
        {
            Console.Write("Ingrese la cantidad de calificaciones a procesar: ");
            if (int.TryParse(Console.ReadLine(), out cantidadNotas) && cantidadNotas > 0)
            {
                break; // entrada válida
            }
            Console.WriteLine("❌ Error: Debe ingresar un número entero positivo.");
        }

        // Crear array para almacenar calificaciones
        double[] notas = new double[cantidadNotas];

        // Ingreso de calificaciones
        for (int i = 0; i < cantidadNotas; i++)
        {
            while (true)
            {
                Console.Write($"Ingrese la calificación #{i + 1} (0 a 10): ");
                if (double.TryParse(Console.ReadLine(), out double nota) && nota >= 0 && nota <= 10)
                {
                    notas[i] = nota;
                    break;
                }
                Console.WriteLine("❌ Error: La calificación debe estar entre 0 y 10.");
            }
        }

        // Calcular promedio
        double suma = 0;
        foreach (var nota in notas)
        {
            suma += nota;
        }
        double promedio = suma / cantidadNotas;

        // Calificación máxima y mínima
        double max = notas[0], min = notas[0];
        foreach (var nota in notas)
        {
            if (nota > max) max = nota;
            if (nota < min) min = nota;
        }

        // Mostrar resultados
        Console.WriteLine("\n📊 Resultados:");
        Console.WriteLine($"Promedio: {promedio:F2}");
        Console.WriteLine($"Estado: {(promedio >= 7 ? "Aprobado ✅" : "Reprobado ❌")}");
        Console.WriteLine($"Nota más alta: {max}");
        Console.WriteLine($"Nota más baja: {min}");
    }
// int.Parse(string):
// Convierte una cadena a entero. Si el valor NO es válido (ej: "abc"), lanza una excepción (error).
// Ejemplo: int n = int.Parse("123"); // 123
// Ejemplo: int n = int.Parse("abc"); // FormatException

// int.TryParse(string, out int resultado):
// Intenta convertir la cadena a entero. Si es válido, devuelve true y asigna el valor a 'resultado'.
// Si NO es válido, devuelve false y evita la excepción.
// Ejemplo: if (int.TryParse("123", out int n)) Console.WriteLine(n); // 123
// Ejemplo: if (int.TryParse("abc", out int n)) Console.WriteLine(n); // devuelve false, no se rompe el programa

// TryParse():
// No es un método independiente, existe en distintos tipos (int.TryParse, double.TryParse, DateTime.TryParse, etc.)
// Sirve para validar entradas sin riesgo de excepciones.

// Recomendación: Usar siempre TryParse() en entradas de usuario porque evita que el programa se detenga si ingresan valores inválidos.

}*/

/*using System;
using System.Collections.Generic;
using System.Linq;

// Clase Producto representa un producto del inventario
class Producto
{
    // Propiedades automáticas: no necesitan un campo privado; el compilador crea el almacenamiento
    public string Nombre { get; set; } = string.Empty;
    public double Precio { get; set; }
    public int Cantidad { get; set; }

    // Propiedad calculada ValorTotal => Precio * Cantidad:
    // Se calcula dinámicamente cada vez que se consulta y siempre refleja el estado actual de Precio y Cantidad
    public double ValorTotal => Precio * Cantidad;
}

class Program
{
    static void Main()
    {
        List<Producto> inventario = new List<Producto>();
        int opcion;

        do
        {
            Console.WriteLine("\n===== Menú Inventario =====");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Buscar producto por nombre");
            Console.WriteLine("3. Mostrar todos los productos");
            Console.WriteLine("4. Calcular valor total del inventario");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            // Validación de entrada de opción con TryParse()
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1: // Agregar producto
                    string nombre;
                    while (true)
                    {
                        Console.Write("Ingrese el nombre del producto: ");
                        nombre = Console.ReadLine() ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(nombre))
                            break;
                        Console.WriteLine("El nombre no puede estar vacío.");
                    }

                    double precio;
                    while (true)
                    {
                        Console.Write("Ingrese el precio: ");
                        if (double.TryParse(Console.ReadLine(), out precio) && precio > 0)
                            break;
                        Console.WriteLine("Precio inválido. Debe ser mayor a 0.");
                    }

                    int cantidad;
                    while (true)
                    {
                        Console.Write("Ingrese la cantidad: ");
                        if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 0)
                            break;
                        Console.WriteLine("Cantidad inválida. Debe ser un número entero >= 0.");
                    }

                    // Se crea un nuevo Producto usando las propiedades automáticas
                    inventario.Add(new Producto { Nombre = nombre, Precio = precio, Cantidad = cantidad });
                    Console.WriteLine("Producto agregado con éxito.");
                    break;

                case 2: // Buscar producto
                    Console.Write("Ingrese el nombre a buscar: ");
                    string buscar = Console.ReadLine() ?? string.Empty;

                    // Usando LINQ Where y Any
                    var resultados = inventario.Where(p => p.Nombre.Equals(buscar, StringComparison.OrdinalIgnoreCase));
                    if (resultados.Any())
                    {
                        foreach (var p in resultados)
                        {
                            // ValorTotal es calculado dinámicamente
                            Console.WriteLine($"{p.Nombre} | Precio: {p.Precio} | Cantidad: {p.Cantidad} | ValorTotal: {p.ValorTotal}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Producto no encontrado.");
                    }
                    break;

                case 3: // Mostrar todos los productos
                    if (inventario.Any())
                    {
                        Console.WriteLine("\nInventario actual:");
                        foreach (var p in inventario)
                        {
                            Console.WriteLine($"{p.Nombre} | Precio: {p.Precio} | Cantidad: {p.Cantidad} | ValorTotal: {p.ValorTotal}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Inventario vacío.");
                    }
                    break;

                case 4: // Calcular valor total del inventario
                    double total = inventario.Sum(p => p.ValorTotal);
                    Console.WriteLine($"Valor total del inventario: {total}");
                    break;

                case 5:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 5);
    }
}*/

// Explicación de conceptos clave para comentarios:
// Propiedades automáticas: permiten definir propiedades sin un campo privado explícito.
// Campo vs propiedad: un campo es una variable; una propiedad controla el acceso con get y set.
// Ventajas de get/set: permiten validar y controlar valores, haciendo el código más seguro.
// Propiedad calculada ValorTotal => Precio * Cantidad: 
//     se calcula dinámicamente cada vez que se consulta y refleja el estado actual de Precio y Cantidad.

/*using System;

// Clase para convertir números a palabras en español
class NumeroAPalabra
{
    // Arrays estáticos para unidades, decenas, centenas y casos especiales
    private static readonly string[] unidades = { "", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve" };
    private static readonly string[] especiales = { "diez", "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete", "dieciocho", "diecinueve" };
    private static readonly string[] decenas = { "", "", "veinte", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa" };
    private static readonly string[] centenas = { "", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos", "seiscientos", "setecientos", "ochocientos", "novecientos" };

    // Método principal para convertir un número en palabras
    public static string Convertir(int numero)
    {
        // Validación de rango
        if (numero < 1 || numero > 999)
            return "Número fuera de rango";

        // Casos especiales
        if (numero == 100) return "cien";
        if (numero >= 10 && numero < 20) return especiales[numero - 10];

        int centena = numero / 100;       // Aritmética modular: división entera para obtener centenas
        int resto = numero % 100;         // Operador módulo % devuelve el resto
        int decena = resto / 10;
        int unidad = resto % 10;

        string resultado = "";

        // Centenas
        if (centena > 0)
            resultado += centenas[centena] + " ";

        // Decenas y unidades
        if (decena == 2) // 20-29
        {
            resultado += unidad == 0 ? "veinte" : "veinti" + unidades[unidad];
        }
        else if (decena >= 3) // 30-99
        {
            resultado += decenas[decena];
            if (unidad > 0)
                resultado += " y " + unidades[unidad];
        }
        else if (decena == 1) // 10-19 ya cubierto por especiales, pero para seguridad
        {
            resultado += especiales[unidad];
        }
        else // 0-9
        {
            resultado += unidades[unidad];
        }

        return resultado.Trim();
    }
}

class Program
{
    static void Main()
    {
        int numero;

        do
        {
            Console.Write("Ingrese un número del 1 al 999 (0 para salir): ");
            if (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Entrada inválida. Intente nuevamente.");
                continue;
            }

            if (numero == 0) break;

            if (numero < 1 || numero > 999)
            {
                Console.WriteLine("Número fuera de rango.");
                continue;
            }

            string enPalabras = NumeroAPalabra.Convertir(numero);
            Console.WriteLine($"{numero} = {enPalabras}");

        } while (numero != 0);
    }
}*/

// Comentarios explicativos:

// Operador módulo %:
// Devuelve el resto de una división entera.
// Es útil para separar unidades, decenas y centenas:
//   centena = numero / 100
//   resto = numero % 100
//   decena = resto / 10
//   unidad = resto % 10

// Algoritmo para convertir 157 a "ciento cincuenta y siete":
// 1. centena = 157 / 100 = 1 -> "ciento"
// 2. resto = 157 % 100 = 57
// 3. decena = 57 / 10 = 5 -> "cincuenta"
// 4. unidad = 57 % 10 = 7 -> "siete"
// 5. Combinar: "ciento cincuenta y siete"

// Otros problemas que se pueden resolver con aritmética modular:
// - Obtener dígitos de un número
// - Verificar si un número es par o impar (n % 2)
// - Problemas de calendario (días de la semana)
// - Rotaciones circulares y patrones cíclicos

using System;
using System.Linq;
using System.Text.RegularExpressions;

/*class AnalizadorTexto
{
    public static void Analizar(string texto)
    {
        // Número total de caracteres
        int totalCaracteres = texto.Length;
        int totalSinEspacios = texto.Replace(" ", "").Length;

        // Separar palabras usando expresiones regulares para manejar puntuación
        string[] palabras = Regex.Split(texto.Trim(), @"\W+");
        palabras = palabras.Where(p => !string.IsNullOrEmpty(p)).ToArray();
        int totalPalabras = palabras.Length;

        // Contar oraciones (considerando '.', '!', '?')
        string[] oraciones = Regex.Split(texto, @"[.!?]+");
        int totalOraciones = oraciones.Count(o => !string.IsNullOrWhiteSpace(o));

        // Palabra más larga y más corta
        string palabraMasLarga = palabras.OrderByDescending(p => p.Length).FirstOrDefault() ?? "";
        string palabraMasCorta = palabras.OrderBy(p => p.Length).FirstOrDefault() ?? "";

        // Frecuencia de vocales
        var vocales = "aeiou";
        var frecuenciaVocales = vocales.ToDictionary(v => v, v => texto.ToLower().Count(c => c == v));

        // Conteo de palabras que comienzan con cada letra
        var conteoPorLetra = palabras
            .GroupBy(p => char.ToLower(p[0]))
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.Count());

        // Mostrar resultados
        Console.WriteLine($"\nTotal caracteres (con espacios): {totalCaracteres}");
        Console.WriteLine($"Total caracteres (sin espacios): {totalSinEspacios}");
        Console.WriteLine($"Total palabras: {totalPalabras}");
        Console.WriteLine($"Total oraciones: {totalOraciones}");
        Console.WriteLine($"Palabra más larga: {palabraMasLarga}");
        Console.WriteLine($"Palabra más corta: {palabraMasCorta}");
        Console.WriteLine("Frecuencia de vocales:");
        foreach (var kvp in frecuenciaVocales)
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        Console.WriteLine("Conteo de palabras por letra inicial:");
        foreach (var kvp in conteoPorLetra)
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese un texto para analizar (o vacío para salir):");
        string texto;
        while (true)
        {
            texto = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(texto))
                break;

            AnalizadorTexto.Analizar(texto);
            Console.WriteLine("\nIngrese otro texto o presione Enter para salir:");
        }
    }
}*/

// Comentarios explicativos resumidos para el código:

// Tipos por valor vs tipos por referencia:
// Tipos por valor (int, double, bool) almacenan directamente el dato.
// Tipos por referencia (string, arrays, objetos) almacenan la dirección de memoria donde se guarda el dato.

// Uso de decimal vs double:
// Decimal es más preciso para cálculos financieros (evita errores de redondeo).
// Double es más rápido pero puede perder precisión con números decimales.

// Memoria al crear un array de 1000 elementos:
// Se reserva espacio contiguo en el heap si es un tipo por referencia o stack si es tipo por valor.
// Los elementos se inicializan con valores por defecto.

// Liberación de memoria de variables locales:
// Variables locales en stack se liberan automáticamente al salir del bloque/función.
// Objetos en heap se liberan por el Garbage Collector cuando no hay referencias activas.

// Puntos clave implementados:
// - Uso de System.Text.RegularExpressions para separar palabras y oraciones
// - Métodos LINQ: Count, Where, GroupBy, OrderBy
// - Manipulación de strings: ToLower(), ToUpper()
// - Construcción de diccionarios para conteos

using System;
using System.Collections.Generic;
using System.Linq;

// Enumeración para niveles de dificultad
enum Dificultad
{
    Facil,      // 1-50
    Normal,     // 1-100
    Dificil     // 1-200
}

/*class JuegoAdivinanza
{
    private Random random = new Random();
    private List<int> mejoresPuntuaciones = new List<int>();

    public void Jugar()
    {
        Console.WriteLine("Seleccione nivel de dificultad: 1. Fácil 2. Normal 3. Difícil");
        if (!int.TryParse(Console.ReadLine(), out int opcion) || opcion < 1 || opcion > 3)
        {
            Console.WriteLine("Opción inválida. Se selecciona Normal por defecto.");
            opcion = 2;
        }

        // Convertir opción a enum usando switch expression
        Dificultad nivel = opcion switch
        {
            1 => Dificultad.Facil,
            2 => Dificultad.Normal,
            3 => Dificultad.Dificil,
            _ => Dificultad.Normal
        };

        int max = nivel switch
        {
            Dificultad.Facil => 50,
            Dificultad.Normal => 100,
            Dificultad.Dificil => 200,
            _ => 100
        };

        int numeroSecreto = random.Next(1, max + 1);
        int intentos = 0;
        int adivinanza;

        Console.WriteLine($"Adivina el número entre 1 y {max}:");

        do
        {
            intentos++;
            if (!int.TryParse(Console.ReadLine(), out adivinanza))
            {
                Console.WriteLine("Entrada inválida. Intente nuevamente.");
                continue;
            }

            // Dar pistas según la cercanía
            int diferencia = Math.Abs(adivinanza - numeroSecreto);
            if (adivinanza > numeroSecreto)
            {
                Console.WriteLine(diferencia > 10 ? "Muy alto" : "Alto");
            }
            else if (adivinanza < numeroSecreto)
            {
                Console.WriteLine(diferencia > 10 ? "Muy bajo" : "Bajo");
            }

        } while (adivinanza != numeroSecreto);

        Console.WriteLine($"¡Correcto! Número de intentos: {intentos}");
        mejoresPuntuaciones.Add(intentos);
    }

    public void MostrarEstadisticas()
    {
        if (!mejoresPuntuaciones.Any())
        {
            Console.WriteLine("No hay partidas jugadas.");
            return;
        }

        Console.WriteLine("\nEstadísticas de todas las partidas:");
        Console.WriteLine($"Mejor puntuación (menos intentos): {mejoresPuntuaciones.Min()}");
        Console.WriteLine($"Promedio de intentos: {mejoresPuntuaciones.Average():0.##}");
        Console.WriteLine("Puntuaciones ordenadas: " + string.Join(", ", mejoresPuntuaciones.OrderBy(p => p)));
    }
}

class Program
{
    static void Main()
    {
        var juego = new JuegoAdivinanza();
        string respuesta;

        do
        {
            juego.Jugar();
            Console.WriteLine("¿Desea jugar otra partida? (s/n)");
            respuesta = Console.ReadLine() ?? "n";
        } while (respuesta.ToLower() == "s");

        juego.MostrarEstadisticas();
    }
}*/

// Comentarios explicativos:

// Enumeraciones (enum):
// Son tipos de datos que representan un conjunto de valores constantes con nombre.
// Útiles para niveles, opciones de menú, estados o categorías, mejorando legibilidad y seguridad.

// Switch statement tradicional vs switch expression:
// switch statement: se usa con bloques de código y requiere 'break'.
// switch expression: devuelve un valor directamente, más conciso, ideal para asignaciones.

// Ejemplo switch expression:
// Dificultad nivel = opcion switch { 1 => Dificultad.Facil, 2 => Dificultad.Normal, 3 => Dificultad.Dificil, _ => Dificultad.Normal };

// Uso de Random.Next(): genera números aleatorios dentro de un rango.
// List<int> almacena puntuaciones de partidas.
// LINQ se usa para calcular Min, Average y OrderBy de las puntuaciones.


// Tipos por valor vs tipos por referencia:
// ¿Cuál es la diferencia entre tipos por valor y tipos por referencia?
// Tipos por valor (int, double, bool) almacenan directamente el dato en la pila (stack).
// Tipos por referencia (string, arrays, objetos) almacenan la dirección en memoria; el dato real está en el heap.

// ¿Por qué usar decimal para precios en lugar de double?
// Decimal es más preciso para cálculos financieros y evita errores de redondeo.
// Double puede perder precisión en números decimales.

// ¿Qué sucede en memoria al crear un array de 1000 elementos?
// Se reserva espacio contiguo en el heap si es un tipo por referencia.
// Los elementos se inicializan con valores por defecto según su tipo.

// ¿Cuándo se libera la memoria de variables locales?
// Variables locales en stack se liberan automáticamente al salir del bloque o función.
// Objetos en heap se liberan por el Garbage Collector cuando no hay referencias activas.

// ¿Qué significa que un método sea estático?
// Pertenece a la clase, no a una instancia, y se puede llamar sin crear un objeto.

// ¿Cuándo es apropiado usar métodos estáticos vs de instancia?
// Estático: operaciones generales que no dependen de datos específicos de un objeto.
// Instancia: operaciones que usan o modifican los datos de un objeto concreto.

// ¿Por qué Main() debe ser estático?
// El runtime necesita llamar a Main() sin crear una instancia de la clase principal.

// ¿Qué limitaciones tienen los métodos estáticos?
// No pueden acceder directamente a miembros de instancia (campos o propiedades no estáticos).
// No pueden usar 'this' dentro del método.
