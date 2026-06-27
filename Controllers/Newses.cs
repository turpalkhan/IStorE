using IStorE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Features;
using System.Linq;
using System.IO;
using Microsoft.AspNetCore.Http;
using IStorE.DAL;
using System.Security.Cryptography.Xml;
using IStorE.DAL.Models;
using System.Numerics;


namespace IStorE.Controllers
{
    public class Newses : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MainContext _mainContext;

        public Newses(ILogger<HomeController> logger, MainContext mainContext)
        {
            _logger = logger;
            _mainContext = mainContext;
        }

        public IActionResult VseNews()
        {
            //var news = _mainContext.News.ToList();
            var news = _mainContext.News.OrderByDescending(x => x.Date).ToList();
            return View(news);
        }

        public IActionResult CreateNews() 
        {
            return View();
		}

        [HttpPost]
  
        public async Task<IActionResult> CreateNews(NewsViewModel news)
		{
            News n = new News { Name = news.Name, Description = news.Description, Date = DateTime.Now};

			var nonews = _mainContext.News.FirstOrDefault(x => x.Name == news.Name && x.Description == news.Description);
			if (nonews != null)
			{
				ModelState.AddModelError("", "Новость с такимим параметрами уже есть");
				return View();
			}

			if (news.Image == null)
			{
				ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
			}
			else if (news.Image.FileName.Contains(".png") == false && news.Image.FileName.Contains(".jpg") == false && news.Image.FileName.Contains(".jpeg") == false)
			{
				ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
			}

			else
            {
                byte[] imageData = null;
                // считываем переданный файл в массив байтов
                using (var binaryReader = new BinaryReader(news.Image.OpenReadStream()))
                {
                    imageData = binaryReader.ReadBytes((int)news.Image.Length);
                }
                // установка массива байтов
                n.Image = imageData;
				_mainContext.News.Add(n);
				await _mainContext.SaveChangesAsync();
				return RedirectToAction("VseNews");
			}
            return View();
		}


        public async Task<IActionResult> DeleteNews(int? id)
        {
            if (id != 0)
            {
                News n = await _mainContext.News.FindAsync(id);

                if (n != null)
                {
                    _mainContext.News.Remove(n);
                    await _mainContext.SaveChangesAsync();
                    return RedirectToAction("VseNews");
                }
                return RedirectToAction("VseNews");
            }
            else
                return RedirectToAction("VseNews");

        }


        public async Task<IActionResult> EditNewses(int? id)
        {
            NewsViewModel newsView = new NewsViewModel();
            if (id != 0) 
            {
                News news = _mainContext.News.Find(id);
                if (news != null) 
                {
                    NewsEditModel newsEditModel = new NewsEditModel();
                    newsEditModel.Id = news.Id;
                    newsEditModel.Name = news.Name;
                    newsEditModel.Description = news.Description;
                    newsEditModel.Date = news.Date;
                    newsEditModel.Image = newsView.Image;
                    return View(newsEditModel);
                }
                return RedirectToAction("EditNewses");
            }
            else
                return RedirectToAction("EditNewses");
        }

        [HttpPost]
        public async Task<IActionResult> EditNewses(NewsEditModel newsEdit)
        {
            var news = await _mainContext.News.FindAsync(newsEdit.Id);
            var img = news.Image;
            news.Name = newsEdit.Name;
            news.Description = newsEdit.Description;
            news.Date = news.Date;

            var nonews = _mainContext.News.FirstOrDefault(x => x.Name == news.Name && x.Description == news.Description && x.Id != news.Id);

            if (nonews != null)
            {
                ModelState.AddModelError("", "Новость с такимим параметрами уже есть");
                return View();
            }

            if (newsEdit.Image != null)
            {
                if (newsEdit.Image.FileName.Contains(".png") == false && newsEdit.Image.FileName.Contains(".jpg") == false & newsEdit.Image.FileName.Contains(".jpeg") == false)
                {
                    ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
                    return View();
                }
                else
                {
                    using (var binaryRedear = new BinaryReader(newsEdit.Image.OpenReadStream()))
                    {
                        news.Image = binaryRedear.ReadBytes((int)newsEdit.Image.Length);
                    }
                }
            }
            else
            {
				news.Image = img;
			}
			//else
			//{
			//	ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
			//	return View();
			//}

			_mainContext.News.Update(news);
			await _mainContext.SaveChangesAsync();
			return RedirectToAction("VseNews");
        }
    }
}
