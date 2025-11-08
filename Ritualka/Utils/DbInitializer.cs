using Microsoft.AspNetCore.Identity;


namespace Ritualka.Utils
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var logger = services.GetRequiredService<ILogger<Program>>();

            logger.LogInformation("--- Запуск инициализации БД ---");

            string adminRoleName = "Admin";
            if (!await roleManager.RoleExistsAsync(adminRoleName))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRoleName));
                logger.LogInformation($"Роль '{adminRoleName}' успешно создана.");
            }

            string adminEmail = "admin@ritualka.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                logger.LogInformation($"Пользователь '{adminEmail}' не найден. Создаем нового.");
                IdentityUser adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                string adminPassword = "SuperSecretPassword123!";
                IdentityResult result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    logger.LogInformation($"Пользователь '{adminEmail}' успешно создан.");
                    await userManager.AddToRoleAsync(adminUser, adminRoleName);
                    logger.LogInformation($"Пользователю '{adminEmail}' присвоена роль '{adminRoleName}'.");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        logger.LogError($"ОШИБКА СОЗДАНИЯ ПОЛЬЗОВАТЕЛЯ: {error.Description}");
                    }
                }
            }
            else
            {
                logger.LogInformation($"Пользователь '{adminEmail}' уже существует. Пропускаем.");
            }

            logger.LogInformation("--- Инициализация БД завершена ---");
        }
    }
}
