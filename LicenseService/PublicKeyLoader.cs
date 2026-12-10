namespace FHKT.Lynx.License
{
    public static class PublicKeyLoader
    {
        private static string _cached;

        public static string GetPublicKey()
        {
            if (_cached != null)
                return _cached;

            var assembly = typeof(PublicKeyLoader).Assembly;

            using var stream = assembly.GetManifestResourceStream("FHKT.public.key");

            if (stream == null)
                throw new InvalidOperationException("Embedded public key not found.");

            using var reader = new StreamReader(stream);

            _cached = reader.ReadToEnd();

            return _cached;
        }
    }
}
