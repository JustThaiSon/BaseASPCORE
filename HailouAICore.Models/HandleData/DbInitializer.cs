using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using HailouAICore.Models.Models;
using HailouAICore.Models.DTOs.Models;
using MessageCommon = HailouAICore.Models.Models.MessageCommon;

namespace HailouAICore.Models.HandleData
{
    public static class DbInitializer
    {
        public static IApplicationBuilder ConfigureCoreDb(this IApplicationBuilder app)
        {
            // configure app
            SeedData.Initialize(app.ApplicationServices);
            return app;
        }
    }

    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var serviceScope = serviceProvider.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetService<HailouAICoreContext>();

                // auto migration
                //context.Database.Migrate();

                // Seed the database.
                //InitializeMessageCommon(context);
                InitializeAdminProfile(context);
            }
        }

        private static void InitializeMessageCommon(HailouAICoreContext context)
        {
            try
            {
                using (StreamReader r = new StreamReader("../HailouAICore.Models/DataSeed/messagecommon.json"))
                {
                    string json = r.ReadToEnd();
                    var listItems = JsonConvert.DeserializeObject<List<MessageCommon>>(json);

                    if (listItems == null) return;

                    if (context.MessageCommon.ToList().Count > 0)
                    {
                        context.RemoveRange(context.MessageCommon.ToList());
                    }
                    context.SaveChanges();

                    foreach (var item in listItems)
                    {
                        item.ResponseCode = item.ResponseCode;
                        item.Content_VI = item.Content_VI;
                        context.MessageCommon.Add(item);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private static void InitializeAdminProfile(HailouAICoreContext context)
        {
            try
            {
                using (StreamReader r = new StreamReader("../HailouAICore.Models/DataSeed/AdminProfile.json"))
                {
                    string json = r.ReadToEnd();
                    var listItems = JsonConvert.DeserializeObject<List<AdminProfile>>(json);

                    if (listItems == null) return;

                    if (context.AdminProfile.ToList().Count > 0)
                    {
                        context.RemoveRange(context.AdminProfile.ToList());
                    }
                    context.SaveChanges();

                    foreach (var item in listItems)
                    {
                        item.UserName = item.UserName;
                        item.DisplayName = item.DisplayName;
                        item.Password = item.Password;
                        item.Status = item.Status;
                        item.CreatedTime = item.CreatedTime;
                        context.AdminProfile.Add(item);
                    }
                }
                context.SaveChanges();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
