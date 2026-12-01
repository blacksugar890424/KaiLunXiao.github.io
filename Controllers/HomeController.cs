using KaiLunXiao.Models;
using Microsoft.AspNetCore.Mvc;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new PortfolioViewModel
            {
                Name = "蕭楷倫",
                JobTitle = "技嘉科技 軟體工程師",
                Subtitle = "國立臺灣海洋大學資工系 碩士畢業",
                Email = "allen.80148@gmail.com",
                PaperUrl = "https://ieeexplore.ieee.org/document/10210150",

                Projects = new()
                {
                    new() { Title = "線上藝術策展", ImageFile = "scr01.png",
                            Url = "https://tortoiseshell-prairie-smelt.glitch.me/" },
                    new() { Title = "Let's Build The House", ImageFile = "scr02.png",
                            Url = "https://www.youtube.com/watch?v=kmXJA6nDLdA&ab_channel=%E9%BB%91%E7%B3%96" },
                    new() { Title = "海大機車共乘系統", ImageFile = "scr03.png",
                            Url = "https://www.youtube.com/watch?v=oDW-QjEENEQ&ab_channel=JackyLo" },
                    new() { Title = "3D塔防遊戲", ImageFile = "scr04.png",
                            Url = "https://blacksugar890424.github.io/publishWPproject/index.html" },
                },

                SkillGroups = new()
                {
                    new() { Title = "程式語言", Items = new()
                    {
                        new() { Name = "C / C++ / C# / JAVA", Details = new() { "Data structure, Algorithm" } },
                        new() { Name = "Python", Details = new() { "Federated learning：PyTorch" } },
                        new() { Name = "HTML / CSS / JS", Details = new() { "Framework of CSS：A-Frame", "Framework of JS：Three.js", ".NET MVC" } },
                    }},
                    new() { Title = "開發工具", Items = new()
                    {
                        new() { Name = "IDE / Editor", Details = new() { "Android Studio", "Visual Studio", "VS Code", "Unity" } },
                        new() { Name = "OS", Details = new() { "Windows", "Linux Ubuntu", "EFI" } },
                    }},
                    new() { Title = "建模軟體", Items = new()
                    {
                        new() { Name = "Blender", Details = new() { "Game object design" } },
                        new() { Name = "MAYA", Details = new() { "Basic operation" } },
                        new() { Name = "Sweet Home 3D", Details = new() { "Interior / floor plan modeling" } },
                    }},
                }
            };

            return View(model);
        }
    }
}