using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace FHKT.Lynx.License
{
    public sealed class LynxLicense
    {
        public bool IsValid { get; private set; }

        public bool IsExpired { get; private set; }

        public int RemainingDays { get; private set; }

        public int NotifyDays { get; private set; }

        public int GraceDays { get; private set; }

        public LynxLicense(string licenseFile, DateTimeOffset now)
        {
            LoadLicense(licenseFile, now);
        }

        public LynxLicense(string licenseFile)
        {
            LoadLicense(licenseFile, DateTimeOffset.Now);
        }

        private void LoadLicense(string licenseFile, DateTimeOffset currentDate)
        {
            var doc = new XmlDocument { PreserveWhitespace = true };
            doc.Load(licenseFile);

            var publicKey = PublicKeyLoader.GetPublicKey();

            var rsa = RSA.Create();
            rsa.ImportRSAPublicKey(Convert.FromBase64String(publicKey), out _);

            var signedXml = new SignedXml(doc);

            var signatureNode = doc.GetElementsByTagName("Signature", SignedXml.XmlDsigNamespaceUrl)[0] as XmlElement;

            if (signatureNode == null)
                IsValid = false;

            signedXml.LoadXml(signatureNode);

            IsValid = signedXml.CheckSignature(rsa);

            var nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("LIC", "FHKT:LYNX:LICENSE");

            DateTimeOffset expiresOn = DateTimeOffset.Parse(doc.SelectSingleNode("//LIC:ExpiresOn", nsmgr)!.InnerText,
                                       CultureInfo.InvariantCulture,
                                       DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

            var remainingTimespan = expiresOn - currentDate;

            RemainingDays = remainingTimespan.Days;

            if (RemainingDays <= 0)
                IsExpired = true;

            NotifyDays = int.Parse(doc.SelectSingleNode("//LIC:NotifyDays", nsmgr)?.InnerText ?? "0", CultureInfo.InvariantCulture);

            GraceDays = int.Parse(doc.SelectSingleNode("//LIC:GraceDays", nsmgr)?.InnerText ?? "0", CultureInfo.InvariantCulture);
        }
    }
}
