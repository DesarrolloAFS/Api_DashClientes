namespace Api_DashClientes.Models
{
    public class DocumentoReferencia
    {
        public string TipoDocumento { get; set; }

        public string Nombre { get; set; }
        public string Extension { get; set; }
        public string ContenidoBase64 { get; set; } // El archivo convertido a texto
        public string contentType { get; set; } // image/jpeg, application/pdf, etc.
    }
}
