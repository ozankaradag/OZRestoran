namespace OZRestoran
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize(); // Yüksek DPI ve görsel Windows Forms ayarlarını başlatır

            try
            {
                Veritabani.VeritabaniHazirla(); // Açılışta RestoranDB.mdf dosyasını ve tabloları hazırlar
            }
            catch (Exception ex)
            {
                // Veritabanı kurulamazsa kullanıcıya hatayı gösterip uygulamayı kapatır
                MessageBox.Show(
                    "Veritabanı hazırlanırken bir hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmHosgeldiniz()); // Müşteri karşılama ekranını ana form olarak başlatır
        }
    }
}
