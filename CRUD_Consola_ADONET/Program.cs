// Importa la biblioteca básica de C# para Console, DateTime, etc.
using System;
// Importa System.Data para trabajar con DataTable y DataSet (estructuras de datos)
using System.Data;
// Importa ADO.NET para SQL Server: SqlConnection, SqlCommand, SqlDataAdapter
using System.Data.SqlClient;

class Program
{
    // ===== CADENA DE CONEXIÓN =====
    // Esta variable se comparte en toda la clase, contiene los datos para conectar a SQL Server
    private static string connectionString =
        "Data Source=.\\TERRENAL777;Initial Catalog=CRUDApp;User ID=Arirang;Password=terrenal777;Integrated Security=False;Persist Security Info=False;";
    // Data Source: nombre del servidor SQL (instancia local)
    // Initial Catalog: nombre de la base de datos (CRUDApp)
    // User ID/Password:credenciales de SQL Server

    // ===== MÉTODO PRINCIPAL =====
    static void Main()
    {
        // Bucle infinito para que el menú se repita hasta que el usuario elija salir
        while (true)
        {
            // Limpia la pantalla de la consola para mostrar menú limpio
            Console.Clear();

            // ===== MENÚ PRINCIPAL =====
            Console.WriteLine("=== CRUD Estudiantes ===");
            Console.WriteLine("1. Leer todos");           // Opción 1: SELECT (Leer)
            Console.WriteLine("2. Crear nuevo");          // Opción 2: INSERT (Crear)
            Console.WriteLine("3. Actualizar");           // Opción 3: UPDATE (Actualizar)
            Console.WriteLine("4. Eliminar");             // Opción 4: DELETE (Eliminar)
            Console.WriteLine("5. Salir");                // Opción 5: Terminar programa

            // Lee la opción del usuario (string porque puede tener errores de tipeo)
            Console.Write("Elige opción: ");
            string opcion = Console.ReadLine();

            // ===== SWITCH PARA EJECUTAR OPERACIÓN SEGÚN OPCIÓN =====
            switch (opcion)
            {
                case "1": Leer(); break;        // Llama método Leer si elige 1
                case "2": Crear(); break;       // Llama método Crear si elige 2
                case "3": Actualizar(); break;  // Llama método Actualizar si elige 3
                case "4": Eliminar(); break;    // Llama método Eliminar si elige 4
                case "5": return;               // SALE del programa (termina Main)
                default:                        // Si opción inválida
                    Console.WriteLine("Opción inválida.");
                    Console.ReadKey();          // Pausa para que lea el mensaje
                    break;
            }
        }
    }

    // ===== LEER (SELECT) =====
    static void Leer()
    {
        // Crea conexión usando la cadena de conexión definida arriba
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            // Query SQL simple: trae TODOS los registros de la tabla Estudiantes
            string query = "SELECT * FROM Estudiantes";

            // SqlDataAdapter: ejecuta SELECT y llena DataTable automáticamente
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

            // DataTable: tabla en memoria que contendrá los resultados
            DataTable dt = new DataTable();

            // Llena el DataTable con los datos de la base de datos
            adapter.Fill(dt);

            // ===== MOSTRAR DATOS EN TABLA =====
            Console.WriteLine("\nID | Nombre | Edad");
            // Recorre cada fila del DataTable
            foreach (DataRow row in dt.Rows)
            {
                // Imprime cada campo: Id, Nombre, Edad
                Console.WriteLine($"{row["Id"]} | {row["Nombre"]} | {row["Edad"]}");
            }
        }
        // 'using' cierra la conexión automáticamente aquí
        Console.WriteLine("\nPresiona Enter...");
        Console.ReadLine(); // Pausa para ver resultados
    }

    // ===== CREAR (INSERT) =====
    static void Crear()
    {
        // Pide datos al usuario por consola
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();     // Lee nombre como texto

        Console.Write("Edad: ");
        int edad = int.Parse(Console.ReadLine()); // Convierte texto a entero

        // Crea conexión a la base de datos
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            // Query INSERT con parámetros (@nombre, @edad) para evitar SQL Injection
            string query = "INSERT INTO Estudiantes (Nombre, Edad) VALUES (@nombre, @edad)";

            // SqlCommand: prepara la consulta para ejecutarse
            SqlCommand cmd = new SqlCommand(query, conn);

            // Agrega parámetros con valores seguros (protege contra inyección SQL)
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@edad", edad);

            // Abre la conexión
            conn.Open();

            // Ejecuta INSERT y devuelve número de filas afectadas
            cmd.ExecuteNonQuery();
            // No necesitamos la variable porque solo INSERT
        }
        // Conexión se cierra automáticamente por 'using'
        Console.WriteLine("Creado exitosamente.");
        Console.ReadKey(); // Pausa
    }

    // ===== ACTUALIZAR (UPDATE) =====
    static void Actualizar()
    {
        // Pide ID del registro a modificar
        Console.Write("ID a actualizar: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Nuevo Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Nueva Edad: ");
        int edad = int.Parse(Console.ReadLine());

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            // Query UPDATE con WHERE para modificar registro específico
            string query = "UPDATE Estudiantes SET Nombre=@nombre, Edad=@edad WHERE Id=@id";

            SqlCommand cmd = new SqlCommand(query, conn);

            // Parámetros: nuevos valores + ID del registro a modificar
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@edad", edad);
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();

            // Ejecuta UPDATE, devuelve filas afectadas (1 si se actualizó, 0 si no existe)
            int filas = cmd.ExecuteNonQuery();
            Console.WriteLine($"Actualizado: {filas} fila(s).");
        }
        Console.ReadKey();
    }

    // ===== ELIMINAR (DELETE) =====
    static void Eliminar()
    {
        Console.Write("ID a eliminar: ");
        int id = int.Parse(Console.ReadLine());

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            // Query DELETE con WHERE para eliminar registro específico
            string query = "DELETE FROM Estudiantes WHERE Id=@id";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();

            // Ejecuta DELETE, devuelve filas afectadas
            int filas = cmd.ExecuteNonQuery();
            Console.WriteLine($"Eliminado: {filas} fila(s).");
            // filas=1 si eliminó, 0 si ID no existe
        }
        Console.ReadKey();
    }
}