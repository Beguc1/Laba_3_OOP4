using System.Text;

namespace Laba_3_OOP
{
    internal static class Program
    {
        // Точка входа в приложение
        [STAThread]
        static void Main()
        {
            // Регистрируем провайдер кодировок, иначе Encoding.GetEncoding(1251) кинет исключение.
            // В .NET Core / .NET 8 по умолчанию доступны только Unicode-кодировки.
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
