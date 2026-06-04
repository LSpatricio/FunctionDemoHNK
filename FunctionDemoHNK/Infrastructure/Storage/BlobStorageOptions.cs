using System;
using System.Collections.Generic;
using System.Text;

namespace FunctionDemoHNK.Infrastructure.Storage
{ 
    public class BlobStorageOptions
    {
        public const string SectionName = "BlobStorage";

        public string BlobUri { get; set; } = string.Empty;
        public string ContenedorOrigenEncriptacion { get; set; } = string.Empty;

        public string ContenedorDestinoEncriptacion { get; set; } = string.Empty;



    }
}
