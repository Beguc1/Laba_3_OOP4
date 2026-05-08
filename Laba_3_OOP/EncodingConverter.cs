using System.Text;

namespace Laba_3_OOP
{
    // Класс отвечает за саму логику перекодировки .txt-файлов из windows-1251 в UTF-8.
    // Отделил от формы, чтобы не мешать GUI с бизнес-логикой (так в методичке советуют).
    public class EncodingConverter
    {
        // Жёстко фиксируем 8 потоков, как требует задание.
        // SemaphoreSlim работает как "пропускной пункт": одновременно внутрь пускает только N задач.
        private const int MaxThreads = 8;

        // Кодировка-источник. Кэшируем чтобы не запрашивать каждый раз.
        private readonly Encoding _sourceEncoding = Encoding.GetEncoding(1251);

        // Кодировка-приёмник. UTF8 без BOM, чтобы файлы выглядели как обычные txt.
        private readonly Encoding _targetEncoding = new UTF8Encoding(false);

        // Результат работы — сколько файлов успешно сконвертили, сколько с ошибкой.
        public class ConvertResult
        {
            public int Success { get; set; }
            public int Failed { get; set; }
            public int Total { get; set; }
            public List<string> Errors { get; } = new();
        }

        /// <summary>
        /// Главный метод: запускает асинхронную обработку всех .txt-файлов в папке.
        /// </summary>
        /// <param name="sourceDir">Откуда брать файлы</param>
        /// <param name="targetDir">Куда складывать. Если null — перезаписываем исходные.</param>
        /// <param name="progress">Прогресс — для обновления ProgressBar и логов в форме</param>
        /// <param name="token">Токен отмены — позволяет прервать работу по кнопке "Отмена"</param>
        public async Task<ConvertResult> ConvertDirectoryAsync(
            string sourceDir,
            string? targetDir,
            IProgress<ProgressInfo> progress,
            CancellationToken token)
        {
            var result = new ConvertResult();

            // Собираем все txt-файлы (без подпапок — для простоты).
            var files = Directory.GetFiles(sourceDir, "*.txt");
            result.Total = files.Length;

            if (files.Length == 0)
            {
                progress.Report(new ProgressInfo { Message = "В папке нет .txt-файлов." });
                return result;
            }

            // Если указана отдельная папка-приёмник — создаём её если её нет.
            if (!string.IsNullOrEmpty(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            // Семафор ограничивает максимум 8 одновременных задач.
            // Остальные будут ждать пока кто-то освободит "слот".
            using var semaphore = new SemaphoreSlim(MaxThreads, MaxThreads);

            // Локальные счётчики — Interlocked не умеет работать со свойствами по ref,
            // поэтому держим обычные поля и в конце переносим значения в result.
            int processed = 0;
            int success = 0;
            int failed = 0;

            // Создаём задачу на каждый файл. Запустятся не все сразу — семафор ограничит до 8.
            var tasks = files.Select(async file =>
            {
                // Ждём свободный слот (или отмены).
                await semaphore.WaitAsync(token);
                try
                {
                    // Если успели нажать "Отмена" пока ждали — выходим.
                    token.ThrowIfCancellationRequested();

                    // Определяем путь куда сохранять результат.
                    string outputPath = string.IsNullOrEmpty(targetDir)
                        ? file
                        : Path.Combine(targetDir, Path.GetFileName(file));

                    await ConvertFileAsync(file, outputPath, token);

                    // Атомарно увеличиваем счётчик успехов.
                    Interlocked.Increment(ref success);

                    progress.Report(new ProgressInfo
                    {
                        Processed = Interlocked.Increment(ref processed),
                        Total = files.Length,
                        Message = $"OK: {Path.GetFileName(file)}"
                    });
                }
                catch (OperationCanceledException)
                {
                    // Отмену не считаем за ошибку, просто пробрасываем дальше.
                    throw;
                }
                catch (Exception ex)
                {
                    Interlocked.Increment(ref failed);
                    lock (result.Errors)
                    {
                        result.Errors.Add($"{Path.GetFileName(file)}: {ex.Message}");
                    }
                    progress.Report(new ProgressInfo
                    {
                        Processed = Interlocked.Increment(ref processed),
                        Total = files.Length,
                        Message = $"ОШИБКА: {Path.GetFileName(file)} — {ex.Message}"
                    });
                }
                finally
                {
                    // Обязательно отпускаем слот, даже если упало с ошибкой.
                    semaphore.Release();
                }
            });

            // Ждём пока все задачи закончатся (или прилетит отмена).
            await Task.WhenAll(tasks);

            // Переносим результаты счётчиков в объект-результат.
            result.Success = success;
            result.Failed = failed;
            return result;
        }

        // Перекодирует один конкретный файл.
        private async Task ConvertFileAsync(string inputPath, string outputPath, CancellationToken token)
        {
            // Читаем сырые байты — иначе .NET сам попробует угадать кодировку.
            byte[] bytes = await File.ReadAllBytesAsync(inputPath, token);

            // Декодируем как windows-1251 → получаем нормальный string в памяти.
            string text = _sourceEncoding.GetString(bytes);

            // Если пишем в тот же файл, делаем небольшую защиту:
            // сначала пишем во временный файл, а потом заменяем оригинал.
            // Так если процесс прервётся, не получим побитый исходник.
            if (string.Equals(inputPath, outputPath, StringComparison.OrdinalIgnoreCase))
            {
                string tempPath = outputPath + ".tmp";
                await File.WriteAllTextAsync(tempPath, text, _targetEncoding, token);
                File.Delete(outputPath);
                File.Move(tempPath, outputPath);
            }
            else
            {
                await File.WriteAllTextAsync(outputPath, text, _targetEncoding, token);
            }
        }
    }

    // Маленькая структурка чтобы передавать прогресс из фоновых задач в форму.
    public class ProgressInfo
    {
        public int Processed { get; set; }
        public int Total { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
