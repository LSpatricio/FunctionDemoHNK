using System;
using System.Collections.Generic;
using System.Text;

namespace FunctionDemoHNK.Infrastructure.KeyVault
{
    public class EncryptionOptions
    {
        public const string SectionName = "Encryption";

        public string PrivateKeySecretName { get; set; } = string.Empty;

        public string PublicKeySecretName { get; set; } = string.Empty;
    }
}
