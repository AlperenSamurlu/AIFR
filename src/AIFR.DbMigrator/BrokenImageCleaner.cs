using AIFR.Recipes;
using Volo.Abp.Domain.Repositories;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading;
using AIFR.Food;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Uow;

namespace AIFR.DbMigrator
{
    public class BrokenImageCleaner
    {
        private readonly IRepository<RecipeImage, int> _imageRepo;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public BrokenImageCleaner(
            IRepository<RecipeImage, int> imageRepo,
            IHttpClientFactory httpClientFactory,
            IUnitOfWorkManager unitOfWorkManager)
        {
            _imageRepo = imageRepo;
            _httpClientFactory = httpClientFactory;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task CleanAsync()
        {
            // Aynı anda çok fazla thread açılmasın diye limit belirliyoruz
            //ThreadPool.SetMinThreads(5000, 5000);

            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(3);

            var globalSemaphore = new SemaphoreSlim(5000);
            int lastLoggedStep = 0;
            int pageSize = 5000;
            int page = 0;
            int totalDeleted = 0;
            int totalTested = 0;
            int reportThreshold = 5000;
            string logPath = "image-clean-report.txt";

            // Modem kesintisi olacak zaman dilimi
           // var start = new TimeSpan(4, 8, 0);
           // var end = new TimeSpan(4, 20, 0);

            while (true)
            {
               

                // Yeni bir UoW açıyoruz (tek transaction içinde silme+güncelleme)
                using (var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
                {
                    // Henüz kontrol edilmemiş görselleri sayfa sayfa çek
                    var queryable = await _imageRepo.GetQueryableAsync();
                    var batch = await queryable
                        .Where(x => !x.IsChecked)
                        .OrderBy(x => x.Id)
                        .Skip(page * pageSize)
                        .Take(pageSize)
                        .ToListAsync();

                    if (!batch.Any())
                        break;

                    Console.WriteLine($"📦 Sayfa {page + 1} ({batch.Count} görsel)...");

                    var deletedIds = new List<int>();
                    var toCheckAgain = new List<RecipeImage>();

                    // RecipeId bazında grupla
                    var groupedByRecipe = batch.GroupBy(img => img.RecipeId);
                    foreach (var group in groupedByRecipe)
                    {
                        var validImages = new List<RecipeImage>();
                        var invalidImages = new List<RecipeImage>();

                        // Her bir görseli eş zamanlı HEAD isteği ile test et
                        var tasks = group.Select(async img =>
                        {
                            Interlocked.Increment(ref totalTested);
                            await globalSemaphore.WaitAsync();
                            try
                            {
                                if (string.IsNullOrWhiteSpace(img.ImageUrl))
                                {
                                    lock (invalidImages) invalidImages.Add(img);
                                    return;
                                }

                                try
                                {
                                    var resp = await httpClient.SendAsync(
                                        new HttpRequestMessage(HttpMethod.Head, img.ImageUrl));
                                    int code = (int)resp.StatusCode;

                                    // Hata sayısı içeren durum kodları
                                    if (new[] { 400, 404, 410, 422, 451, 500, 502, 503, 504, 505, 506, 521, 530 }
                                        .Contains(code))
                                    {
                                        lock (invalidImages) invalidImages.Add(img);
                                    }
                                    else
                                    {
                                        lock (validImages) validImages.Add(img);
                                    }
                                }
                                catch
                                {
                                    // Timeout veya başka hata -> kırık kabul et
                                    lock (invalidImages) invalidImages.Add(img);
                                }
                            }
                            finally
                            {
                                globalSemaphore.Release();
                            }
                        });

                        await Task.WhenAll(tasks);

                        // Eğer grup içinde en az bir geçerli varsa sadece invalid'leri sil
                        var toDelete = validImages.Any()
                            ? invalidImages
                            : group.ToList();

                        deletedIds.AddRange(toDelete.Select(x => x.Id));
                        // Silinmeyenleri işaretlemek için toCheckAgain'e ekle
                        toCheckAgain.AddRange(group.Except(toDelete));
                    }

                    // ➊ Silinecekleri topluca sil
                    if (deletedIds.Any())
                    {
                        await _imageRepo.DeleteManyAsync(deletedIds);
                        totalDeleted += deletedIds.Count;
                    }

                    // ➋ Kalan kayıtları işaretle ve güncelle
                    foreach (var img in toCheckAgain)
                        img.IsChecked = true;

                    await _imageRepo.UpdateManyAsync(toCheckAgain);

                    // Rapor kaydı
                    if ((totalTested / reportThreshold) > lastLoggedStep)
                    {
                        lastLoggedStep++;
                        var reportLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ✅ {totalTested} test | {totalDeleted} silindi. Sayfa: {page + 1}\n";
                        await File.AppendAllTextAsync(logPath, reportLine);
                    }

                    await uow.CompleteAsync();
                    page++;
                }

                Console.WriteLine($"🔍 Toplam test edilen: {totalTested}");
                Console.WriteLine($"✅ Toplam silinen: {totalDeleted}");
            }

            Console.WriteLine("🎉 Temizleme işlemi tamamlandı!");
        }
    }
}
