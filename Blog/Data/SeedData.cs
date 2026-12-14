using Blog.Models;
using Microsoft.AspNetCore.Identity;

namespace Blog.Data
{
    public static class SeedData
    {
        public async static Task EnsurePopulated(IApplicationBuilder app)
        {
            var roleManager = app.ApplicationServices
            .CreateScope().ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            if (!roleManager.Roles.Any())
            {
                //Додаємо ролі
                if (await roleManager.FindByNameAsync("Admin") == null)
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }
                if (await roleManager.FindByNameAsync("Editor") == null)
                {
                    await roleManager.CreateAsync(new IdentityRole("Editor"));
                }
            }

            var userManager = app.ApplicationServices
            .CreateScope().ServiceProvider.GetRequiredService<UserManager<User>>();

            if (!userManager.Users.Any())
            {
                //Додаємо користувачів через анонімний масив
                var users = new[]
                {
            new { Email = "admin@gmail.com", Name = "Admin", Password = "qwerty"  },
            new { Email = "alex@gmail.com", Name = "Alex", Password = "DS(A)DS"  },
            new { Email = "marry@in.ua", Name = "Marry", Password = "q1d561SD"  },
            new { Email = "tom@ukr.net", Name = "Tom", Password = "12312DSAss"  },
            new { Email = "john@gmail.com", Name = "John", Password = "ds0012sd"  }
            };

                foreach (var user in users)
                {
                    if (await userManager.FindByEmailAsync(user.Email) == null)
                    {
                        User currentUser = new User { Email = user.Email, UserName = user.Email, Name = user.Name };
                        IdentityResult result = await userManager.CreateAsync(currentUser, user.Password);
                        if (result.Succeeded)
                        {
                            if (currentUser.Email.Equals("admin@gmail.com"))
                            {
                                await userManager.AddToRoleAsync(currentUser, "Admin");
                            }
                            else
                            {
                                await userManager.AddToRoleAsync(currentUser, "Editor");
                            }
                        }
                    }
                }
            }
        }
    }

}
