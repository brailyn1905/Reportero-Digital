using System;
namespace ReporteroDigital
{
    
    // Excepción personalizada
    // Esta clase define un tipo de excepción que se lanzará cuando el servidor no esté disponible.
    public class ServidorNoDisponibleException : Exception
    {
        public ServidorNoDisponibleException(string mensaje) : base(mensaje) { }
    }

    
    // Clase Reportero
    public class Reportero
    {
        // Evento que se dispara cuando el artículo está listo
        public event Action<string> ReporteListo;

        // Evento que notifica progreso de descargas
        public event Action<string> ProgresoDescarga;
        // Método que simula la descarga de texto
        public async Task<string> DownloadArticleTextAsync(bool falla = false)
        {
            // Simula progreso de descarga en 4 pasos de 25%
            for (int i = 1; i <= 4; i++)
            {
                await Task.Delay(500); // Espera 0.5 segundos simulando tiempo de descarga
                ProgresoDescarga?.Invoke($"Descargando texto... {i * 25}%");
            }

            // Simula fallo aleatorio según el parámetro 'falla'
            if (falla)
                throw new ServidorNoDisponibleException("El servidor de artículos principal no responde.");

            // Retorna un texto de ejemplo si todo va bien
            return "Los avances recientes en medicina han permitido mejorar los tratamientos para enfermedades crónicas.\n" +
                   "La telemedicina se ha convertido en una herramienta clave para llegar a pacientes en zonas remotas.\n" +
                   "La investigación en genética está abriendo nuevas oportunidades para terapias personalizadas.\n" +
                   "El desarrollo de vacunas innovadoras sigue siendo una prioridad global para la salud pública.\n" +
                   "La inteligencia artificial se utiliza para diagnosticar con mayor precisión y rapidez diversas patologías.";
        }

       
        // Método que simula la descarga de imágenes
        public async Task<List<string>> DownloadImageUrlsAsync()
        {
            // Simula progreso de descarga en 3 pasos de 33%
            for (int i = 1; i <= 3; i++)
            {
                await Task.Delay(1000); // Espera 1 segundo por cada paso
                ProgresoDescarga?.Invoke($"Descargando imágenes... {i * 33}%");
            }

            // Retorna una lista de URLs de imágenes de ejemplo
            return new List<string> { "foto1.jpg", "grafico.png", "imagen3.jpg" };
        }

       
        // Método que simula análisis de palabra clave
        public async Task<string> AnalyzeKeywordAsync(string articleText)
        {
            await Task.Delay(1500); // Simula trabajo de CPU
            return "Medicina"; // Retorna una palabra clave de ejemplo
        }

        
        // Método para publicar el artículo
        // Llama al evento ReporteListo para notificar que el artículo está listo
        public void PublicarReporte(string titulo)
        {
            ReporteListo?.Invoke($"El reporte '{titulo}' está listo para publicar.");
        }
    }

   
    // Programa principal
    class Program
    {
        static async Task Main(string[] args)
        {
            // Crear instancia de Reportero
            Reportero reportero = new Reportero();

            // Suscribirse a eventos
            // Muestra mensaje cuando el artículo esté listo
            reportero.ReporteListo += mensaje => Console.WriteLine(mensaje);
            // Muestra progreso de descargas
            reportero.ProgresoDescarga += progreso => Console.WriteLine(progreso);

            try
            {
                Console.WriteLine("Iniciando descarga de artículo e imágenes...\n");

                // =========================
                // Iniciar descargas en paralelo
                // =========================
                var tareaTexto = reportero.DownloadArticleTextAsync(falla: false); // Cambiar a true para probar excepción
                var tareaImagenes = reportero.DownloadImageUrlsAsync();

                // Espera a que ambas descargas terminen
                await Task.WhenAll(tareaTexto, tareaImagenes);

                // Obtener resultados
                string texto = tareaTexto.Result;
                List<string> imagenes = tareaImagenes.Result;

               
                // Analizar palabra clave (después de tener el texto)
                string keyword = await reportero.AnalyzeKeywordAsync(texto);

             
                // Mostrar artículo ensamblad
                Console.WriteLine("\n=== Artículo Final ===");
                Console.WriteLine("");
                Console.WriteLine($"Texto: {texto}");
                Console.WriteLine("");
                Console.WriteLine($"Palabra clave: {keyword}");
                Console.WriteLine("Imágenes: " + string.Join(", ", imagenes));

             
                // Notificar que el artículo está listo
                reportero.PublicarReporte("Avances en Medicina");
            }
            catch (ServidorNoDisponibleException ex)
            {
                // Captura la excepción personalizada y muestra un mensaje amigable
                Console.WriteLine($"No se pudo generar el reporte porque los indios no quieren trabajar 😂 . {ex.Message}");
            }
        }
    }
}
