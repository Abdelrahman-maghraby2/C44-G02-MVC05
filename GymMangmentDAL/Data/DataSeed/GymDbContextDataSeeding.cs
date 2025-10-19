using GymMangmentDAL.Data.Contexts;
using GymMangmentDAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymMangmentDAL.Data.DataSeed
{
    public static class GymDbContextDataSeeding
    {
        public static bool DataSeed(GymDbcontext dbcontext)
        {

            
                var HasPlan = dbcontext.Plans.Any();
                var HasCategory = dbcontext.Categories.Any();

                if (HasCategory && HasPlan) return false;

                if (!HasCategory)
                {
                    var Categories = LoadDataFromJsonFile<Category>("categories.json");
                    if (Categories.Any())
                        dbcontext.Categories.AddRange(Categories);
                }
                if (!HasPlan)
                {
                    var Plans = LoadDataFromJsonFile<Plan>("plans.json");

                    if (Plans.Any())
                        dbcontext.Plans.AddRange(Plans);

                }

                return dbcontext.SaveChanges() > 0;
         
           
       
        }
        private static List<T> LoadDataFromJsonFile<T>(string fileName)
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\Files", fileName);
            if (!File.Exists(FilePath)) throw new FileNotFoundException();

            string Data = File.ReadAllText(FilePath);
            var Options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };

            return JsonSerializer.Deserialize<List<T>>(Data,Options) ?? new List<T>();
        }

    }
}
