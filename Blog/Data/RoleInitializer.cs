using Blog.Models;
using Microsoft.AspNetCore.Identity;

namespace Blog.Data
{
    public class RoleInitializer
    {
        public static async Task InitializeAsync(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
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

            if (!userManager.Users.Any())
            {
                //Додаємо користувачів через анонімний масив
                var users = new[]
                {
            new { Email = "admin@gmail.com", Name = "Admin", Password = "17892cxc"  },
            new { Email = "alex@gmail.com", Name = "Alex", Password = "17892cxc"  },
            new { Email = "marry@in.ua", Name = "Marry", Password = "17892cxc"  },
            new { Email = "tom@ukr.net", Name = "Tom", Password = "17892cxc"  },
            new { Email = "john@gmail.com", Name = "John", Password = "17892cxc"  }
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
