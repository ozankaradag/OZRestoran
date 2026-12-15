namespace OZRestoran
{
    internal static class Program
    {
        [STAThread]
        static void Main() // Program çalıştığında ilk burası başlar
        {
            ApplicationConfiguration.Initialize(); // Yüksek DPI ve görsel Windows Forms ayarlarını başlatır

            try
            {
                Veritabani.VeritabaniHazirla(); // Açılışta RestoranDB.mdf dosyasını ve tabloları hazırlar
            }
            catch (Exception ex) // Veritabanı kurulamazsa hatayı yakalayıp kullanıcıya gösterir
            {
                MessageBox.Show(
                    "Veritabanı hazırlanırken bir hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return; // Hata varsa ana ekranı açmadan çıkar
            }

            Application.Run(new FrmHosgeldiniz()); // Müşteri karşılama ekranını ana form olarak başlatır
        }
    }
}
