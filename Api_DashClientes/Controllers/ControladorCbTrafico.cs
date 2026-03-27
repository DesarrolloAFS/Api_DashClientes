using Api_DashClientes.Data;
using Api_DashClientes.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api_DashClientes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ControladorCbTrafico : Controller
    {
        private readonly MySqlDbContext _context;

        public ControladorCbTrafico(MySqlDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CbTrafico>>> getTraficos(string cveCliente)
        {
            if (string.IsNullOrEmpty(cveCliente))
            {
                return BadRequest("La clave del cliente es requerida.");
            }
            var Hoy = DateTime.Today;
            var impoExpo = new[] { "I", "E" };
            //var response = _context.CbTraficos.
            //    Where(c => impoExpo.Contains(c.ETipoOperacion) && c.DFechaIngreso.Date == Hoy.Date).
            //    Select(c => new
            //    {
            //        Trafico = c.SCveTrafico,
            //        Documento = c.SCveDocumento,
            //        Aduana = c.SCveAduana,
            //        Patente = c.SNumPatente,
            //        Pedimento = c.SNumPedimento,
            //        FechaLLegadaMercancia = c.DFechaLlegadaMercancia,
            //        FechaPago = c.DFechaPago,
            //        FechaCruce = c.DFechaCruce,
            //        Tipo = c.ETipoOperacion
            //    }).ToList();
            var response = _context.CbTraficos.
               Where(c => impoExpo.Contains(c.ETipoOperacion) && c.DFechaIngreso.Date == Hoy.Date && c.SCveCliente == cveCliente).
               Select(c => new
               {
                   c.SCveTrafico,
                   c.SCveDocumento,
                   c.SCveAduana,
                   c.SNumPatente,
                   c.SNumPedimento,
                   c.DFechaLlegadaMercancia,
                   c.DFechaPago,
                   c.DFechaCruce,
                   c.ETipoOperacion
               }).ToList();
            return Ok(response);
        }
        [HttpGet("obtener-documentos/{referencia}")]
        public async Task<ActionResult<List<DocumentoReferencia>>> GetDocs(string referencia)
        {
            var dictTipo = new Dictionary<string, string>
            {
               { "FDE","Foto de Entrada"},
               { "FDR" , "Foto de Revision"},
                {"PL" , "packing List"},

            };
            // Ruta base donde guardas todo (ajustala a tu carpeta real)
            string rutaBase = @"C:\Users\Desarrollador\Desktop\MisProyectos\DashAFS\afsweb\archivosmonitor\temporal";
            string carpetaReferencia = Path.Combine(rutaBase, referencia);

            if (!Directory.Exists(carpetaReferencia))
                return NotFound("No hay documentos para esta referencia.");

            var listaDocs = new List<DocumentoReferencia>();
            var archivos = Directory.GetFiles(carpetaReferencia);

            foreach (var rutaArchivo in archivos)
            {
                byte[] bytes = await System.IO.File.ReadAllBytesAsync(rutaArchivo);
                string[] nombrePartido = rutaArchivo.Split(".");
                string extension = nombrePartido[1];
                string tipo = nombrePartido[0].Split("@")[1];
                //string extension = Path.GetExtension(rutaArchivo).ToLower();

                listaDocs.Add(new DocumentoReferencia
                {
                    TipoDocumento= dictTipo.ContainsKey(tipo)? dictTipo[nombrePartido[0].Split("@")[1]] :"Documento",
                    Nombre = Path.GetFileName(rutaArchivo),
                    Extension = extension,
                    ContenidoBase64 = Convert.ToBase64String(bytes),
                    contentType = extension == ".pdf" ? "application/pdf" :
                                  extension == ".jpg" || extension == ".jpeg" ? "image/jpeg" : "application/octet-stream"
                });
            }

            return Ok(listaDocs);
        }
        [HttpGet("descargar-archivo")]
        public async Task<IActionResult> DescargarArchivo(string referencia, string nombreArchivo)
        {
            // 1. Ruta local de tus archivos
            string rutaBase = @"C:\ArchivosRaze\Documentos";
            string rutaCompleta = Path.Combine(rutaBase, referencia, nombreArchivo);

            if (!System.IO.File.Exists(rutaCompleta))
                return NotFound("Archivo no encontrado");

            // 2. Leer los bytes
            var bytes = await System.IO.File.ReadAllBytesAsync(rutaCompleta);

            // 3. Obtener el MIME Type (PDF, JPG, etc.)
            string extension = Path.GetExtension(nombreArchivo).ToLower();
            string contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";

            // 4. ESTA ES LA MAGIA: Regresa el archivo con su nombre original
            return File(bytes, contentType, nombreArchivo);
        }

    }
}
