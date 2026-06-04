using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace FunctionDemoHNK.Application
{
    public class EncryptionService
    {

        public static async Task EncryptCsvToStream(Stream csvContent, Stream outputStream, PgpPublicKey publicKey, string nombre)
        {

            PgpEncryptedDataGenerator encGen = new PgpEncryptedDataGenerator(SymmetricKeyAlgorithmTag.Aes256, true, new SecureRandom());
            encGen.AddMethod(publicKey);
            using (Stream encOut = encGen.Open(outputStream, new byte[1 << 16]))
            {
                PgpCompressedDataGenerator comData = new PgpCompressedDataGenerator(CompressionAlgorithmTag.Zip);
                using (Stream cos = comData.Open(encOut))
                {
                    PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
                    using (Stream pOut = lData.Open(cos, PgpLiteralData.Binary, nombre, DateTime.UtcNow, new byte[1 << 16]))
                    {
                        Console.WriteLine($"Posición actual del stream: {csvContent.Position}");
                        Console.WriteLine($"Longitud del stream: {csvContent.Length}");

                        await csvContent.CopyToAsync(pOut);
                        await pOut.FlushAsync();

                    }
                }
            }

        }


        public static PgpPublicKey ReadPublicKey(Stream inputStream)
        {
            PgpPublicKeyRingBundle pgpPub = new PgpPublicKeyRingBundle(PgpUtilities.GetDecoderStream(inputStream));
            foreach (PgpPublicKeyRing keyRing in pgpPub.GetKeyRings())
            {
                foreach (PgpPublicKey key in keyRing.GetPublicKeys())
                {
                    if (key.IsEncryptionKey) return key;
                }
            }
            throw new ArgumentException("No encryption key found in public key ring.");
        }




    }
}
