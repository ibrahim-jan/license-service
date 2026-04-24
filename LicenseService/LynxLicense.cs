using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace FHKT.Lynx.License
{
    public sealed class LynxLicense 
    {
        private bool _isValid;
        private bool _isExpired;
        private int _remainingDays;
        private int _notifyDays;
        private int _graceDays;

        public bool IsValid() => _isValid;

        public bool IsExpired() => _isExpired;

        public int RemainingDays() => _remainingDays;

        public int NotifyDays() => _notifyDays;

        public int GraceDays() => _graceDays;

        public LynxLicense(string licenseFile, DateTimeOffset now)
        {
            LoadLicense(licenseFile, now);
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
                _isValid = false;

            signedXml.LoadXml(signatureNode);

            _isValid = signedXml.CheckSignature(rsa);

            var nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("LIC", "FHKT:LYNX:LICENSE");

            DateTimeOffset expiresOn = DateTimeOffset.Parse(doc.SelectSingleNode("//LIC:ExpiresOn", nsmgr)!.InnerText,
                                       CultureInfo.InvariantCulture,
                                       DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

            var remainingTimespan = expiresOn - currentDate;

            var remainingDays = remainingTimespan.Days;

            _remainingDays = remainingDays;

            if (remainingDays <= 0)
                _isExpired = true;

            _notifyDays = int.Parse(doc.SelectSingleNode("//LIC:NotifyDays", nsmgr)?.InnerText ?? "0", CultureInfo.InvariantCulture);

            _graceDays = int.Parse(doc.SelectSingleNode("//LIC:GraceDays", nsmgr)?.InnerText ?? "0", CultureInfo.InvariantCulture);
        }

    }
}