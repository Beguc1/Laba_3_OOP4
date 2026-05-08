using System.Text;

namespace Laba_3_OOP
{
    // Класс генерирует тестовые .txt-файлы в кодировке windows-1251.
    // Нужен чтобы было на чём проверять конвертер — методичка прямо требует
    // "формы для генерации данных".
    public class TestFileGenerator
    {
        private readonly Encoding _cp1251 = Encoding.GetEncoding(1251);

        // Несколько случайных русских предложений для генерации текста.
        // Берём из них слова в случайном порядке — получается похоже на нормальный текст.
        private static readonly string[] Sentences =
        {
            "Привет, это тестовый файл в кодировке windows-1251.",
            "На улице сегодня хорошая погода и светит солнце.",
            "Программирование на C# — это интересно и полезно.",
            "Асинхронные методы позволяют не блокировать главный поток.",
            "Лабораторная работа по объектно-ориентированному программированию.",
            "Студент второго курса изучает многопоточное программирование.",
            "Кодировка влияет на то, как символы превращаются в байты.",
            "Поток выполнения может быть прерван токеном отмены.",
            "Семафор ограничивает количество одновременных задач.",
            "Прогресс выполнения отображается через ProgressBar."
        };

        /// <summary>
        /// Создаёт count файлов в указанной папке. Содержимое — случайные строки на русском в cp1251.
        /// </summary>
        public async Task GenerateAsync(
            string targetDir,
            int count,
            int linesPerFile,
            IProgress<ProgressInfo> progress,
            CancellationToken token)
        {
            Directory.CreateDirectory(targetDir);

            // Генерируем по 8 файлов одновременно — для соответствия общей идее задания.
            using var semaphore = new SemaphoreSlim(8, 8);
            int done = 0;

            var tasks = Enumerable.Range(1, count).Select(async i =>
            {
                await semaphore.WaitAsync(token);
                try
                {
                    token.ThrowIfCancellationRequested();

                    // Имена файлов вида test_001.txt, test_002.txt и т.д.
                    string fileName = $"test_{i:D3}.txt";
                    string fullPath = Path.Combine(targetDir, fileName);

                    // Каждой задаче — свой Random, чтобы они друг другу не мешали.
                    // Хеш номера файла даёт разные seed-ы.
                    var rnd = new Random(i);

                    var sb = new StringBuilder();
                    for (int j = 0; j < linesPerFile; j++)
                    {
                        sb.AppendLine(Sentences[rnd.Next(Sentences.Length)]);
                    }

                    // Пишем именно в windows-1251, чтобы потом было что конвертировать.
                    await File.WriteAllTextAsync(fullPath, sb.ToString(), _cp1251, token);

                    progress.Report(new ProgressInfo
                    {
                        Processed = Interlocked.Increment(ref done),
                        Total = count,
                        Message = $"Создан {fileName}"
                    });
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tasks);
        }
    }
}
