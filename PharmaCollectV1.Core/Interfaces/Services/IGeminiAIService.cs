namespace PharmaCollectV1.Core.Interfaces.Services
{
    public interface IGeminiAIService
    {
        /// <summary>
        /// Gemini AI ile rota optimizasyonu yapar
        /// </summary>
        Task<string> RotayiOptimizeEtAsync(string prompt);

        /// <summary>
        /// Anlık trafik durumunu Gemini AI ile analiz eder
        /// </summary>
        Task<string> TrafikDurumuAnalizeEtAsync(string prompt);

        /// <summary>
        /// Gemini AI'dan doğal dil açıklaması alır
        /// </summary>
        Task<string> DoğalDilAciklamasiUretAsync(string prompt);

        /// <summary>
        /// Gemini AI ile akıllı sıralama önerisi alır
        /// </summary>
        Task<string> AkilliSiralamaOnerAsync(string prompt);
    }
} 