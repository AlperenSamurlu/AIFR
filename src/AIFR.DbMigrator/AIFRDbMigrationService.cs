using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AIFR.Data;
using AIFR.DbMigrator.Models;
using AIFR.Food;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Volo.Abp.Uow;

namespace AIFR.DbMigrator
{

    public class AIFRDbMigrationService : ITransientDependency
    {
        private readonly ILogger<AIFRDbMigrationService> _logger;
        private readonly ICurrentTenant _currentTenant;
        private readonly IServiceProvider _serviceProvider;
        private readonly IDataSeeder _dataSeeder;
        private readonly IAIFRDbSchemaMigrator _dbSchemaMigrator;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public AIFRDbMigrationService(
            ILogger<AIFRDbMigrationService> logger,
            ICurrentTenant currentTenant,
            IServiceProvider serviceProvider,
            IDataSeeder dataSeeder,
            IAIFRDbSchemaMigrator dbSchemaMigrator,
             IUnitOfWorkManager unitOfWorkManager)
        {
            _logger = logger;
            _currentTenant = currentTenant;
            _serviceProvider = serviceProvider;
            _dataSeeder = dataSeeder;
            _dbSchemaMigrator = dbSchemaMigrator;
            _unitOfWorkManager = unitOfWorkManager;

        }

        public async Task MigrateAsync()
        {
            _logger.LogInformation("💾 Veritabanı migrasyonu başlıyor...");
            await _dbSchemaMigrator.MigrateAsync();

            // Buraya layer1.json, layer2.json gibi seed metodlarını yazacağız
            //await SeedLayer1RecipesStreamingAsync();
            //await SeedLayer2ImagesStreamingAsync();
            //await SeedDetIngrsStreamingAsync();
            //_logger.LogInformation("✅ Migration tamamlandı.");
        }

        // Layer1 için seed metodu burada olacak (bir sonraki adımda zaten ekledik)
      /*
        private async Task SeedLayer1RecipesStreamingAsync()
        {
            var recipeRepository = _serviceProvider.GetRequiredService<IRepository<Recipe, string>>();
            var ingredientRepository = _serviceProvider.GetRequiredService<IRepository<Ingredient, int>>();
            var instructionRepository = _serviceProvider.GetRequiredService<IRepository<Instruction, int>>();

            var jsonPath = Path.Combine("DataFiles", "layer1.json");
            if (!File.Exists(jsonPath))
            {
                _logger.LogWarning("layer1.json bulunamadı: " + jsonPath);
                return;
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            using var stream = File.OpenRead(jsonPath);
            using var reader = new StreamReader(stream);
            using var json = await JsonDocument.ParseAsync(stream);

            if (!json.RootElement.ValueKind.Equals(JsonValueKind.Array))
            {
                _logger.LogWarning("JSON formatı array değil.");
                return;
            }

            int sayac = 0;
            foreach (var element in json.RootElement.EnumerateArray())
            {
                try
                {
                    var item = System.Text.Json.JsonSerializer.Deserialize<Layer1RecipeModel>(element.GetRawText(), options);
                    if (item == null || string.IsNullOrWhiteSpace(item.Id)) continue;

                    if (await recipeRepository.FindAsync(item.Id) != null)
                    {
                        continue; // zaten varsa geç
                    }

                    var recipe = new Recipe(item.Id)
                    {
                        Title = item.Title,
                        Url = item.Url,
                        Partition = item.Partition,
                        CreatedTime = DateTime.Now
                    };

                    await recipeRepository.InsertAsync(recipe, autoSave: true);

                    foreach (var ing in item.Ingredients)
                    {
                        if (ing?.Text == null) continue;
                        await ingredientRepository.InsertAsync(new Ingredient
                        {
                            RecipeId = item.Id,
                            Text = ing.Text
                        });
                    }

                    int order = 1;
                    foreach (var ins in item.Instructions)
                    {
                        if (ins?.Text == null) continue;
                        await instructionRepository.InsertAsync(new Instruction
                        {
                            RecipeId = item.Id,
                            StepOrder = order++,
                            Text = ins.Text
                        });
                    }

                    sayac++;
                    if (sayac % 10 == 0)
                    {
                        _logger.LogInformation($"{sayac} tarif yüklendi...");
                    }

                    // Sınırlı test için:
                   // if (sayac >= 100) break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Tarif okunurken hata: {ex.Message}");
                }
            }

            _logger.LogInformation($"Toplam {sayac} tarif başarıyla eklendi.");
        }

        *//*
        private async Task SeedLayer2ImagesStreamingAsync()
        {
            var jsonPath = Path.Combine("DataFiles", "layer2+.json");

            if (!File.Exists(jsonPath))
            {
                _logger.LogWarning("layer2+.json dosyası bulunamadı.");
                return;
            }

            int sayac = 0;
            

            using var streamReader = new StreamReader(jsonPath);
            using var jsonReader = new JsonTextReader(streamReader)
            {
                SupportMultipleContent = false
            };

            var serializer = new Newtonsoft.Json.JsonSerializer();

            // Array başlangıcına kadar oku
            while (await jsonReader.ReadAsync())
            {
                if (jsonReader.TokenType == JsonToken.StartArray)
                    break;
            }

            while (await jsonReader.ReadAsync())
            {
                if (jsonReader.TokenType == JsonToken.EndArray)
                    break;

                var obj = serializer.Deserialize<JObject>(jsonReader);
                if (obj == null) continue;

                string recipeId = obj["id"]?.ToString() ?? "";
                var images = obj["images"]?.ToObject<List<Layer2RecipeImagesModel.ImageItem>>();

                if (string.IsNullOrWhiteSpace(recipeId) || images == null) continue;

                // Her işlem için ayrı UnitOfWork başlat
                using (var uow = _unitOfWorkManager.Begin())
                {
                    var imageRepository = _serviceProvider.GetRequiredService<IRepository<RecipeImage, int>>();
                    var recipeRepository = _serviceProvider.GetRequiredService<IReadOnlyRepository<Recipe, string>>();

                    var recipeExists = await recipeRepository.AnyAsync(r => r.Id == recipeId);
                    if (!recipeExists)
                    {
                        _logger.LogWarning($"❌ Recipe bulunamadı: {recipeId}, görseller atlandı.");
                        await uow.RollbackAsync();
                        continue;
                    }

                    foreach (var image in images)
                    {
                        if (string.IsNullOrWhiteSpace(image.Url) || image.Url.Length > 2048)
                        {
                            _logger.LogWarning($"⛔️ Çok uzun URL atlandı (ID: {image.Id}, Uzunluk: {image.Url?.Length ?? 0})");
                            continue;
                        }

                        await imageRepository.InsertAsync(new RecipeImage
                        {
                            RecipeId = recipeId,
                            ImageId = image.Id,
                            ImageUrl = image.Url
                        });
                    }

                    await uow.CompleteAsync(); // UoW commit

                    sayac++;

                    if (sayac % 10 == 0)
                        _logger.LogInformation($"{sayac} tarif görseli işlendi.");

                    //if (sayac >= 1000) break; // test sınırı
                }
            }

            _logger.LogInformation($"✅ {sayac} tarifin görselleri veritabanına eklendi.");
        }


        /*
        private async Task SeedDetIngrsStreamingAsync()
        {
            var jsonPath = Path.Combine("DataFiles", "det_ingrs.json");

            if (!File.Exists(jsonPath))
            {
                _logger.LogWarning("det_ingrs.json dosyası bulunamadı.");
                return;
            }

            int sayac = 0;
            int sayacHata = 0;

            using var streamReader = new StreamReader(jsonPath);
            using var jsonReader = new JsonTextReader(streamReader)
            {
                SupportMultipleContent = false
            };

            var serializer = new Newtonsoft.Json.JsonSerializer();

            while (await jsonReader.ReadAsync())
            {
                if (jsonReader.TokenType == JsonToken.StartArray)
                    break;
            }

            while (await jsonReader.ReadAsync())
            {
                if (jsonReader.TokenType == JsonToken.EndArray)
                    break;

                try
                {
                    var obj = serializer.Deserialize<JObject>(jsonReader);
                    if (obj == null) continue;

                    string recipeId = obj["id"]?.ToString() ?? "";
                    var validList = obj["valid"]?.ToObject<List<bool>>() ?? new List<bool>();
                    var ingredients = obj["ingredients"]?.ToObject<List<JObject>>();

                    if (string.IsNullOrWhiteSpace(recipeId) || ingredients == null || validList.Count != ingredients.Count)
                        continue;

                    using (var uow = _unitOfWorkManager.Begin())
                    {
                        var ingredientDetailRepo = _serviceProvider.GetRequiredService<IRepository<IngredientDetail, int>>();
                        var recipeRepo = _serviceProvider.GetRequiredService<IReadOnlyRepository<Recipe, string>>();

                        var recipeExists = await recipeRepo.AnyAsync(r => r.Id == recipeId);
                        if (!recipeExists)
                        {
                            _logger.LogWarning($"❌ Recipe bulunamadı: {recipeId}, ingredient detail atlandı.");
                            continue;
                        }

                        for (int i = 0; i < ingredients.Count; i++)
                        {
                            if (!validList[i]) continue; // sadece geçerli olanlar

                            var text = ingredients[i]["text"]?.ToString();
                            if (string.IsNullOrWhiteSpace(text)) continue;

                            var detail = new IngredientDetail
                            {
                                RecipeId = recipeId,
                                Text = text,
                                IsValid = true
                            };

                            await ingredientDetailRepo.InsertAsync(detail);
                        }

                        await uow.CompleteAsync();
                    }

                    sayac++;
                    if (sayac % 10 == 0)
                        _logger.LogInformation($"{sayac} tarifin detaylı malzemesi işlendi.");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Hata oluştu (satır işlenirken): {ex.Message}");
                    sayacHata++;
                }
            }


            _logger.LogInformation($"✅ {sayac} tarifin ingredient detayları veritabanına eklendi.");
            _logger.LogInformation($"✅ {sayacHata} Tane hata alındı.");
        }


        */



    }
}
