using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

//Cambie el nombre de el proyecto, ya no se llama ArtyZen
namespace ArtCollab
{
    class Program
    {
        // Lista que almacena todos los proyectos artisticos creados
        static List<List<string>> proyectos = new List<List<string>>();

        // Lista que almacena los artistas registrados en la plataforma
        static List<string> artistasRegistrados = new List<string>();

        // Diccionario que almacena estadísticas de participacion
        static Dictionary<string, int> estadisticasArtistas = new Dictionary<string, int>();

        //Punto de entrada principal del programa
        static void Main(string[] args)
        {
            //Iniciar datos de ejemplo
            InicializarDatos();

            //Ejecutar el programa principal
            EjecutarPrograma();
        }

        //Inicializar la plataforma con datos de ejemplo
        static void InicializarDatos()
        {
            //Agregar artistas de ejemplo a la plataforma
            //No creo que lo dimos en clase, pero queria hacer esto a si que busque por internet como hacerlo
            //Los nombres son de ejemplo, simplemente los he randomizado, ya que no se me ocurren ninguno
            artistasRegistrados.Add("Carlos Ruiz");
            artistasRegistrados.Add("Ana Martin");
            artistasRegistrados.Add("Luis Fernandez");
            artistasRegistrados.Add("Elena Torres");
            artistasRegistrados.Add("David Sanchez");
            artistasRegistrados.Add("Laura Jimenez");
            artistasRegistrados.Add("Miguel Perez");
            artistasRegistrados.Add("Selene Ramirez");
            artistasRegistrados.Add("Joaco Moreno");
            artistasRegistrados.Add("Isabel Castro");

            //iniciar estadisticas de cero para cada artista
            foreach (var artista in artistasRegistrados)
            {
                estadisticasArtistas[artista] = 0;
            }

            //Crear algunos proyectos de ejemplo Pre-cargados
            CrearProyectoEjemplo("Maria Gonzalez", "Pintura colaborativa", new List<string> { "Carlos Ruiz", "Ana Martin", "Luis Fernandez" });

            CrearProyectoEjemplo("Pedro Jimenez", "Instalacion multimedia", new List<string> { "Elena Torres", "David Sanchez" });
        }

        //Crear otros proectos de ejemplo
        static void CrearProyectoEjemplo(string coordinador, string tipo, List<string> artistas)
        {
            List<string> proyecto = new List<string>();
            proyecto.Add(coordinador);
            proyecto.Add(tipo);
            proyecto.AddRange(artistas);
            proyectos.Add(proyecto);

            //Actualizar las estadisticas de participacion
            foreach (var artista in artistas)
            {
                if (estadisticasArtistas.ContainsKey(artista))
                {
                    estadisticasArtistas[artista]++;
                }
            }
        }

        //Bucle principal del programa que muestra el menu y gestiona las opciones
        static void EjecutarPrograma()
        {
            bool salir = false;

            //Continuar ejecutando hasta que el usuario decida salir

            while (!salir)
            {
                MostrarMenu();
                int opcion = GetEntrada("Selecciona una opcion: ");

                //Evaluar la opcion seleccionada por el usuario
                if (opcion == 1)
                {
                    MostrarInfoCrearProyecto();
                }
                else if (opcion == 2)
                {
                    MostrarProyectos();
                }
                else if (opcion == 3)
                {
                    MostrarArtistasPlataforma();
                }
                else if (opcion == 4)
                {
                    MostrarEstadisticas();
                }
                else if (opcion == 5)
                {
                    MostrarTiposProyecto();
                }
                else if (opcion == 6)
                {
                    BuscarProyectosPorArtista();
                }
                else if (opcion == 7)
                {
                    Console.WriteLine("¡Gracias por usar ArtCollab - Plataforma de Colaboracion Artistica!");
                    salir = true;
                }
                else
                {
                    MostrarMensajeError("Opcion no valida. Porfavor, selecciona una opcion del 1 al 7.");

                }

                //Pausar y limpiar pantalla antes de volver al menu
                if (!salir)
                {
                    PausarYLimpiar();
                }
            }
        }

        // Muestra el menu principal de la aplicacion
        static void MostrarMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║      ArtCollab - Plataforma de Colaboración Artística  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.WriteLine("\n1. Informacion sobre creacion de proyectos");
            Console.WriteLine("2. Ver proyectos registrados");
            Console.WriteLine("3. Ver artistas de la plataforma");
            Console.WriteLine("4. Estadisticas de participacion");
            Console.WriteLine("5. Informacion sobre tipos de proyectos");
            Console.WriteLine("6. Buscar proyectos por artista");
            Console.WriteLine("7. Salir");
            Console.WriteLine();
        }

        //Muestra informacion detallada sobre como crear un proyecto artistico
        static void MostrarInfoCrearProyecto()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     Información: Crear Proyecto Artístico              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝ \n");
            // Explicacion general de la pagina
            Console.WriteLine("ArtCollab es una plataforma que facilita la colaboracion entre artistas");
            Console.WriteLine("de diferentes categorias para crear proyectos artisticos conjuntos.");
            Console.WriteLine("A continuacion se explica el proceso de creacion de un nuevo proyecto. \n");

            //Paso 1: Definir cordinador del proyecto
            Console.WriteLine("─── Paso 1: Nombre del Coordinador ───");
            Console.WriteLine("El coordinador es la persona responsable de organizar y liderar el proyecto.");
            Console.WriteLine("Se encarga de la comunicacion entre artistas y de supervisar el desarrollo.");
            string nombreCoordinador = "Maria Gonzalez";
            Console.WriteLine("-> Ejemplo: " + nombreCoordinador + "\n");

            //Paso 2: Seleccionar tipo de proyecto artistico
            Console.WriteLine("─── Paso 2: Tipo de Proyecto ───");
            Console.WriteLine("Selecciona la categoria artistica que mejor representa tu proyecto.");
            Console.WriteLine("Cada tipo tiene caracteristicas y requisitos especificos de colaboracion. \n");
            Console.WriteLine("Tipos disponibles:");
            Console.WriteLine("  o Pintura colaborativa");
            Console.WriteLine("  o Instalacion multimedia");
            Console.WriteLine("  o Escultura colectiva");
            Console.WriteLine("  o Arte digital colaborativo");
            string tipoProyecto = "Instalacion multimedia";
            Console.WriteLine("\n-> Ejemplo seleccionado: " + tipoProyecto + "\n");

            //Paso 3: Seleccionar artistas colaboradores
            Console.WriteLine("─── Paso 3: Selección de Artistas Colaboradores ───");
            Console.WriteLine("Elige los artistas registrados en la plataforma que participaran en el proyecto.");
            Console.WriteLine("Puedes selecionar desde 2 hasta 10 artistas colaboradores por proyecto. \n");

            //Obtener lista de artistas para el ejemplo

            List<string> artistas = ObtenerArtistasEjemplo();
            Console.WriteLine("Artistas seleccionados para colaborar:");
            MostrarArtistasSeleccionados(artistas);

            //Guardar el proyecto de ejemplo
            GuardarProyecto(nombreCoordinador, tipoProyecto, artistas);

            //Mostrar resumen final del proyecto creado
            Console.WriteLine("\n─── Resumen del Proyecto Creado ───");
            Console.WriteLine("El proyecto ha sido registrado exitosamente en la base de datos de ArtCollab.");
            MsotrarResumenProyecto(nombreCoordinador, tipoProyecto, artistas);

            Console.WriteLine("\n✓ Proyecto registrado exitosamente en la plataforma.");
        }

        //Obtiene una lista de artistas de ejemplo para el proyecto
        static List<string> ObtenerArtistasEjemplo()
        {
            //Seleccionar aleatoriamente entre 2 y 4 artistas
            Random random = new Random();
            int cantidad = random.Next(2, 5);
            List<string> seleccionados = new List<string>();

            //Crear una copia para no modificar la lista original
            List<string> disponibles = new List<String>(artistasRegistrados);

            for (int i = 0; i < cantidad && disponibles.Count > 0; i++)
            {
                int indice = random.Next(disponibles.Count);

                seleccionados.Add(disponibles[indice]);
                disponibles.RemoveAt(indice);
            }

            return seleccionados;
        }

        //Muestra la lista de artistas seleccionados con el formato
        static void MostrarArtistasSeleccionados(List<string> artistas)
        {
            for (int i = 0; i < artistas.Count; i++)
            {
                Console.WriteLine("  " + (i + 1) + "." + artistas[i]);
            }
        }

        //Muestra todos los artistas disponibles en la plataforma
        static void MostrarArtistasPlataforma()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║        Artistas Registrados en la Plataforma           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
            Console.WriteLine("Estos son los artistas actualmente registrados en ArtCollab.");
            Console.WriteLine("Cada artista tiene un perfil verificado y esta disponible para colaborar.\n");

            //Mostrar cada artista con su numero de participaciones
            for (int i = 0; i < artistasRegistrados.Count; i++)
            {
                string artista = artistasRegistrados[i];
                int participaciones = estadisticasArtistas[artista];
                Console.WriteLine((i + 1) + ". " + artista.PadRight(25) + " (Proyectos: " + participaciones + ")");
            }

            Console.WriteLine("\nTotal de artistas registrados: " + artistasRegistrados.Count);
        }

        //Guarda un proyecto nuevo en la lista de proyectos
        static void GuardarProyecto(string coordinador, string tipo, List<string> artistas)
        {
            //Crear la estructura del proyecto
            List<string> proyecto = new List<string>();
            proyecto.Add(coordinador);
            proyecto.Add(tipo);
            proyecto.AddRange(artistas);
            proyecto.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            //Agregar el proyecto a la lista principal
            proyectos.Add(proyecto);

            //Actualizar estadisticas de participacion de cada artista
            foreach (var artista in artistas)
            {
                if (estadisticasArtistas.ContainsKey(artista))
                {
                    estadisticasArtistas[artista]++;
                }
            }
        }

        //Muestra un resumen detallado de un proyecto
        static void MsotrarResumenProyecto(string coordinador, string tipo, List<string> artistas)
        {
            Console.WriteLine("Coordinador del proyecto: " + coordinador);
            Console.WriteLine("Tipo de proyecto: " + tipo);
            Console.WriteLine("Número de colaboradores: " + artistas.Count);
            Console.WriteLine("Artistas colaboradores: " + string.Join(", ", artistas));
        }

        //Muestra todos los proyectos registrados en la plataforma
        static void MostrarProyectos()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          Proyectos Artísticos Registrados              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            Console.WriteLine("Lista completa de proyectos colaborativos registrados en ArtCollab.");
            Console.WriteLine("Cada proyecto muestra su coordinador, tipo y artistas participantes.\n");

            //Verificar si hay proyectos registrados
            if (proyectos.Count == 0)
            {
                Console.WriteLine("ADVERTENCIA: No hay proyectos registrados en la plataforma.");
                return;
            }

            //Mostrar cada proyecto con su informacion completa
            for (int i = 0; i < proyectos.Count; i++)
            {
                var proyecto = proyectos[i];
                string coordinador = proyecto[0];
                string tipo = proyecto[1];
                string fecha = proyecto[proyecto.Count - 1];
                List<string> artistas = proyecto.GetRange(2, proyecto.Count - 3);

                Console.WriteLine("─── Proyecto #" + (i + 1) + " ───");
                Console.WriteLine("Coordinador: " + coordinador);
                Console.WriteLine("Tipo: " + tipo);
                Console.WriteLine("Artistas colaboradores (" + artistas.Count + "): " + string.Join(", ", artistas));
                Console.WriteLine("Fecha de creacion: " + fecha);
                Console.WriteLine();
            }

            Console.WriteLine("Total de proyectos: " + proyectos.Count);
        }

        //Muestra estadisticas de participacion de los artistas
        static void MostrarEstadisticas()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║         Estadísticas de Participación                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");
            Console.WriteLine("Analisis de la actividad de los artistas en la plataforma ArtCollab.\n");

            //Ordenar artistas por numero de participaciones (descendiente)
            var artistasOrdenados = estadisticasArtistas.OrderByDescending(x => x.Value);

            Console.WriteLine("Ranking de artistas mas activos:\n");

            int posicion = 1;
            foreach (var kvp in artistasOrdenados)
            {
                // Mostrar medalla para los 3 primeros
                string medalla = posicion == 1 ? "1" : posicion == 2 ? "2" : posicion == 3 ? "3" : "  ";
                Console.WriteLine(medalla + " " + posicion.ToString().PadLeft(2) + ". " + kvp.Key.PadRight(25) + " → " + kvp.Value + " proyecto(s)");
                posicion++;
            }

            //Calcular y mostrar estadisticas generales
            double promedio = estadisticasArtistas.Values.Average();
            Console.WriteLine("\nPromedio de participacion: " + promedio.ToString("F2") + " proyectos por artista");
            Console.WriteLine("Total de colaboraciones: " + estadisticasArtistas.Values.Sum());

        }

        //Muestra informacion sobre los tipos de proyectos disponibles
        static void MostrarTiposProyecto()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║            Tipos de Proyectos Disponibles              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            //Array, es decir listas con los tipos de proyectos y sus descripciones
            string[,] tipos =
            {
                { "Pintura colaborativa", "Obras pictóricas creadas por múltiples artistas trabajando simultáneamente." },
                { "Instalación multimedia", "Proyectos que combinan arte visual, sonido, video y tecnología interactiva." },
                { "Escultura colectiva", "Obras tridimensionales desarrolladas en equipo con diversos materiales." },
                { "Performance artística", "Actuaciones en vivo donde varios artistas presentan una obra conjunta." },
                { "Arte digital colaborativo", "Creaciones digitales desarrolladas mediante herramientas y software especializados." }
            };

            // Mostrar cada tipo con su descripción
            for (int i = 0; i < tipos.GetLength(0); i++)
            {
                Console.WriteLine("▸ " + tipos[i, 0]);
                Console.WriteLine("  " + tipos[i, 1] + "\n");
            }

        }

        //Busca y muestra proyectos en los que participa un artista especifico
        static void BuscarProyectosPorArtista()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           Buscar Proyectos por Artista                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            //Mostrar lista de artistas disponibles
            Console.WriteLine("Artistas disponibles:\n");
            for (int i = 0; i < artistasRegistrados.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + artistasRegistrados[i]);
            }

            //Solicitar seleccion del artista
            int opcion = GetEntrada("\nSelecciona el número del artista: ");

            // Validar la opción seleccionada
            if (opcion < 1 || opcion > artistasRegistrados.Count)
            {
                MostrarMensajeError("Opción inválida.");
                return;
            }

            string artistaSeleccionado = artistasRegistrados[opcion - 1];
            Console.WriteLine("\n─── Proyectos de " + artistaSeleccionado + " ───\n");

            // Buscar proyectos donde participa el artista
            bool encontrado = false;
            for (int i = 0; i < proyectos.Count; i++)
            {
                var proyecto = proyectos[i];
                List<string> artistas = proyecto.GetRange(2, proyecto.Count - 3);

                //Verificar si el artista participa en este proyecto
                if (artistas.Contains(artistaSeleccionado))
                {
                    encontrado = true;
                    string coordinador = proyecto[0];
                    string tipo = proyecto[1];
                    string fecha = proyecto[proyecto.Count - 1];
                    Console.WriteLine("Proyecto #" + (i + 1) + ":");
                    Console.WriteLine("  Coordinador: " + coordinador);
                    Console.WriteLine("  Tipo: " + tipo);
                    Console.WriteLine("  Fecha: " + fecha + "\n");
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("ADVERTENCIA " + artistaSeleccionado + " no participa en ningún proyecto registrado.");

            }

        }
        
        //Solicita y valida la entrada numerica del usuario
        static int GetEntrada(string mensaje)
        {
            Console.Write(mensaje);
            int resultado;
            while (!int.TryParse(Console.ReadLine(), out resultado))
            {
                Console.Write("Por favor, introduce un número válido: ");
            }
            return resultado;
        }
        static void MostrarMensajeError(string mensaje)
        {
            Console.WriteLine("[X Error] " + mensaje);
        }


        // Pausa la ejecución y limpia la consola antes de continuar
        static void PausarYLimpiar()
        {
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();

        }

    }
}