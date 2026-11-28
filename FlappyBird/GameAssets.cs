namespace FlappyBird
{
    // Assets klasöründeki resimleri güvenli şekilde yükleyen yardımcı sınıf
    public static class GameAssets
    {
        private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Assets");

        // Resmi yükler; dosya yoksa ya da bozuksa null döner (program çökmez)
        public static Image? Load(string fileName)
        {
            string path = Path.Combine(Folder, fileName);

            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                using Image image = Image.FromFile(path);
                return new Bitmap(image); // Kopyasını alıyoruz ki dosya kilitli kalmasın
            }
            catch (Exception ex) when (ex is IOException || ex is OutOfMemoryException ||
                                       ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                return null;
            }
        }
    }
}