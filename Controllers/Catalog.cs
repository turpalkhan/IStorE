using IStorE.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Dynamic;
using System.Net;
using System.Net.Mail;

namespace IStorE.Controllers
{
    public class Catalog : Controller
    {
        private readonly ILogger<Catalog> logger;
        private readonly MainContext _mainContext;
        private List<int> idd;

        public Catalog(ILogger<Catalog> logger, MainContext mainContext)
        {
            this.logger = logger;
            _mainContext = mainContext;
            idd = new List<int>();
        }




        public IActionResult VsePhone()
        {
            var phones = _mainContext.Phones.ToList();
            if (phones.Count() == 0)
            {
                ModelState.AddModelError("", "Телефоны временно отсутствуют!");
            }

            return View(phones);
        }



        [HttpPost]
        public IActionResult VsePhone(List<string> name, List<string> baground, List<string> gb)
        {
            List<Phone> ph = new List<Phone>();
            string n;
            string b;
            string g;

            int nCol = name.Count();
            int bCol = baground.Count();
            int gCol = gb.Count();


            if (nCol != 0)
            {
                for (int i = 0; i < name.Count(); i++)
                {
                    n = name[i];


                    if (bCol + gCol == 0)
                    {
                        var p = _mainContext.Phones.Where(x => x.Name == n).ToList();
                        ph.AddRange(p);
                    }

                    if (gCol == 0 && bCol != 0)
                    {
                        for (int j = 0; j < baground.Count(); j++)
                        {
                            b = baground[j];

                            var phone = _mainContext.Phones.Where(x => x.Name == n && x.Baground == b).ToList();

                            if (phone != null)
                            {
                                ph.AddRange(phone);
                            }

                        }
                    }

                    if (bCol == 0)
                    {
                        for (int k = 0; k < gb.Count(); k++)
                        {
                            g = gb[k];
                            var phone = _mainContext.Phones.Where(x => x.Name == n && x.Gb == g).ToList();
                            if (phone != null)
                            {
                                ph.AddRange(phone);
                            }
                        }
                    }

                    if (bCol != 0 && gCol != 0)
                    {
                        for (int j = 0; j < baground.Count(); j++)
                        {
                            b = baground[j];

                            for (int l = 0; l < gb.Count(); l++)
                            {
                                g = gb[l];

                                var phone = _mainContext.Phones.Where(x => x.Name == n && x.Baground == b && x.Gb == g).ToList();

                                if (phone != null)
                                {
                                    ph.AddRange(phone);
                                }
                            }
                        }
                    }
                }
            }

            if (nCol == 0 && bCol != 0 && gCol != 0)
            {
                for (int i = 0; i < bCol; i++)
                {
                    b = baground[i];
                    for (int m = 0; m < gCol; m++)
                    {
                        g = gb[m];
                        var phone = _mainContext.Phones.Where(x => x.Baground == b && x.Gb == g).ToList();
                        if (phone != null)
                        {
                            ph.AddRange(phone);
                        }
                    }
                }
                //ModelState.AddModelError("", "Выбирите Модель!");
            }

            if (nCol == 0 && gCol == 0 && bCol != 0)
            {
                for (int i = 0; i < bCol; i++)
                {
                    b = baground[i];
                    var phone = _mainContext.Phones.Where(x => x.Baground == b).ToList();
                    if (phone != null)
                    {
                        ph.AddRange(phone);
                    }
                }
            }

            if (nCol == 0 && gCol != 0 && bCol == 0)
            {
                for (int i = 0; i < gCol; i++)
                {
                    g = gb[i];
                    var phone = _mainContext.Phones.Where(x => x.Gb == g).ToList();
                    if (phone != null)
                    {
                        ph.AddRange(phone);
                    }
                }
            }

            if (ph.Count == 0)
            {
                ModelState.AddModelError("", "Модели с такой конфигурацией временно отсутствует!");
            }
            return View(ph);
        }


        public async Task<IActionResult> EditPhone(int? id)
        {
            PhoneViewModels phoneViewModels = new PhoneViewModels();
            if (id != 0)
            {

                Phone phone = await _mainContext.Phones.FindAsync(id);
                if (phone != null)
                {
                    PhoneEditNewModels phoneEditNew = new PhoneEditNewModels();
                    phoneEditNew.Id = phone.Id;
                    phoneEditNew.Image = phoneViewModels.Image;
                    phoneEditNew.Name = phone.Name;
                    phoneEditNew.Gb = phone.Gb;
                    phoneEditNew.Baground = phone.Baground;
                    phoneEditNew.Sale = phone.Sale;
                    phoneEditNew.Amount = phone.Amount;
                    //phoneEditNew.VNalichie = phone.VNalichie;
                    return View(phoneEditNew);

                }
                return RedirectToAction("Error");
            }
            else
                return RedirectToAction("Error");
        }



        [HttpPost]
        public async Task<IActionResult> EditPhone(PhoneEditNewModels phoneEditNew)
        {
            var phone = await _mainContext.Phones.FindAsync(phoneEditNew.Id);
            var img = phone.Image;

            int phoneId = phoneEditNew.Id;
            var favoriteList = _mainContext.Favorites.Where(x => x.PhoneId == phoneId);

            phone.Name = phoneEditNew.Name;
            phone.Gb = phoneEditNew.Gb;
            phone.Baground = phoneEditNew.Baground;
            phone.Sale = phoneEditNew.Sale;
            //phone.VNalichie = phoneEditNew.VNalichie;
            phone.Amount = phoneEditNew.Amount;
            var nophone = _mainContext.Phones.FirstOrDefault(x => x.Name == phone.Name && x.Gb == phone.Gb && x.Baground == phone.Baground && x.Id != phone.Id);

            if (nophone != null)
            {
                ModelState.AddModelError("", "Телефон с такимим параметрами уже есть");
                return View();
            }

            if (phoneEditNew.Image != null)
            {
                if (phoneEditNew.Image.FileName.Contains(".png") == false && phoneEditNew.Image.FileName.Contains(".jpg") == false & phoneEditNew.Image.FileName.Contains(".jpeg") == false)
                {
                    ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
                    return View();
                }
                else
                {
                    using (var binaryRedear = new BinaryReader(phoneEditNew.Image.OpenReadStream()))
                    {
                        phone.Image = binaryRedear.ReadBytes((int)phoneEditNew.Image.Length);
                    }
                }
            }

			else
			{
				phone.Image = img;
			}
			//else
			//{
			//    ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
			//    return View();
			//}


			if (favoriteList != null)
            {
                foreach (var item in favoriteList)
                {
                    item.Name = phone.Name;
                    item.Gb = phone.Gb;
                    item.Baground = phone.Baground;
                    item.Sale = phone.Sale;
                    item.Amount = phone.Amount;
                    if (phoneEditNew.Image != null)
                    {
                        using (var binaryRedear = new BinaryReader(phoneEditNew.Image.OpenReadStream()))
                        {
                            item.Image = binaryRedear.ReadBytes((int)phoneEditNew.Image.Length);
                        }
                    }
                    else
                    {
						phone.Image = img;
					}
                    _mainContext.Favorites.Update(item);
                }
            }

            _mainContext.Phones.Update(phone);
            await _mainContext.SaveChangesAsync();
            return RedirectToAction("VsePhone");
        }



        [HttpGet]
        public IActionResult CreatePhone()
        {
            return View();
        }


        [HttpPost]

        public async Task<IActionResult> CreatePhone(PhoneViewModels phoneView)
        {
            Phone n = new Phone { Id = phoneView.Id, Name = phoneView.Name, Gb = phoneView.Gb, Baground = phoneView.Baground, Sale = phoneView.Sale, Amount = phoneView.Amount };
            if (phoneView.Image == null)
            {
                ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
            }
            else if (phoneView.Image.FileName.Contains(".png") == false && phoneView.Image.FileName.Contains(".jpg") == false && phoneView.Image.FileName.Contains(".jpeg") == false)
            {
                ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
            }
            else
            {
                var phoneS = _mainContext.Phones.FirstOrDefault(x => x.Name == n.Name && x.Baground == n.Baground && x.Gb == n.Gb);
                if (phoneS != null)
                {
                    ModelState.AddModelError("", "Телефон с такими параметрами уже есть в наличии!");
                    return View();
                }
                byte[] imageData = null;
                // считываем переданный файл в массив байтов
                using (var binaryReader = new BinaryReader(phoneView.Image.OpenReadStream()))
                {
                    imageData = binaryReader.ReadBytes((int)phoneView.Image.Length);
                }
                // установка массива байтов
                n.Image = imageData;

                _mainContext.Phones.Add(n);
                _mainContext.SaveChanges();
                return RedirectToAction("VsePhone");
            }
            return View();

        }




        public async Task<IActionResult> DeletePhone(int? id)
        {
            if (id != 0)
            {
                Phone phone = await _mainContext.Phones.FindAsync(id);
                int phoneId = phone.Id;

                var favoriteList = _mainContext.Favorites.Where(x => x.PhoneId == phoneId);
                if (phone != null)
                {
                    if (favoriteList != null)
                    {
                        foreach (var favorite in favoriteList)
                        {
                            _mainContext.Favorites.Remove(favorite);
                        }
                    }
                    _mainContext.Phones.Remove(phone);
                    await _mainContext.SaveChangesAsync();
                    return RedirectToAction("VsePhone");
                }
                return RedirectToAction("VsePhone");
            }
            else
                return RedirectToAction("VsePhone");
        }






        public async Task<IActionResult> DeleteFavorite(int? id)
        {
            if (id != 0)
            {
                Favorite n = await _mainContext.Favorites.FindAsync(id);

                if (n != null)
                {
                    _mainContext.Favorites.Remove(n);
                    await _mainContext.SaveChangesAsync();
                    return RedirectToAction("FavoritePage");
                }
                return RedirectToAction("Error");
            }
            else
                return RedirectToAction("Error");
        }



        public IActionResult AddProduct()
        {
            return View();
        }



        public async Task<IActionResult> AddFavorite(int id)
        {
            if (User.Identity.IsAuthenticated)
            {
                if (id != 0)
                {
                    var rezult = _mainContext.Favorites.FirstOrDefault(f => f.PhoneId == id && f.UserId == _mainContext.Users.FirstOrDefault(k => k.Login == User.Identity.Name).Id);
                    int userId = _mainContext.Users.FirstOrDefault(x => x.Login == User.Identity.Name).Id;
                    if (rezult == null)
                    {
                        Favorite favorite = new Favorite();
                        var p = _mainContext.Phones.Find(id);

                        if (p.Amount != 0 || p.Amount > 0)
                        {
                            favorite = new Favorite
                            {
                                PhoneId = _mainContext.Phones.Find(id).Id,
                                UserId = userId,
                                Image = _mainContext.Phones.Find(id).Image,
                                Name = _mainContext.Phones.Find(id).Name,
                                Gb = _mainContext.Phones.Find(id).Gb,
                                Baground = _mainContext.Phones.Find(id).Baground,
                                Sale = _mainContext.Phones.Find(id).Sale,
                                //VNalichie = _mainContext.Phones.Find(id).VNalichie,
                                Amount = 1
                            };
                            _mainContext.Favorites.Add(favorite);
                            //await _mainContext.SaveChangesAsync();
                        }

                        if (p.Amount <= 0)
                        {
                            _mainContext.Phones.Remove(p);
                            ArhivPhone f = new ArhivPhone
                            {
                                PhoneId = _mainContext.Phones.Find(id).Id,
                                Name = _mainContext.Phones.Find(id).Name,
                                Baground = _mainContext.Phones.Find(id).Baground,
                                Image = _mainContext.Phones.Find(id).Image,
                                Gb = _mainContext.Phones.Find(id).Gb,
                                Sale = _mainContext.Phones.Find(id).Sale,
                                //VNalichie = _mainContext.Phones.Find(id).VNalichie,
                                Amount = _mainContext.Phones.Find(id).Amount
                            };
                            _mainContext.ArhivPhones.Add(f);
							////await _mainContext.SaveChangesAsync();
						}

                        await _mainContext.SaveChangesAsync();
                    }
                    else
                    {
                        ModelState.AddModelError("", "Данный товар уже есть у вас в корзине");
						return RedirectToAction("VsePhone");
					}

                }
                return RedirectToAction("VsePhone");
            }
            else
                return RedirectToAction("Registration", "Autification");
        }



        public async Task<IActionResult> ArhivPhone(int id)
        {
            if (id != 0)
            {
                var rezult = await _mainContext.Phones.FindAsync(id);
                var favoriteList = _mainContext.Favorites.Where(x => x.PhoneId == id);
                if (rezult != null)
                {
                    ArhivPhone arhiv = new ArhivPhone
                    {
                        PhoneId = _mainContext.Phones.Find(id).Id,
                        Image = _mainContext.Phones.Find(id).Image,
                        Name = _mainContext.Phones.Find(id).Name,
                        Gb = _mainContext.Phones.Find(id).Gb,
                        Baground = _mainContext.Phones.Find(id).Baground,
                        //VNalichie = _mainContext.Phones.Find(id).VNalichie,
                        Sale = _mainContext.Phones.Find(id).Sale,
                        Amount = _mainContext.Phones.Find(id).Amount
                    };

                    _mainContext.ArhivPhones.Add(arhiv);
                    //await _mainContext.SaveChangesAsync();
                    if (favoriteList != null)
                    {
                        foreach (var item in favoriteList)
                        {
                            _mainContext.Favorites.Remove(item);
                        }
                    }

                    _mainContext.Phones.Remove(rezult);
                    await _mainContext.SaveChangesAsync();
                }
                else
                {
                    return RedirectToAction("VsePhone");
                }

            }
            return RedirectToAction("Arhive");
        }



        public IActionResult Arhive()
        {
            var arhive = _mainContext.ArhivPhones.OrderByDescending(x => x.Id).ToList();
            return View(arhive);
        }


        [HttpPost]
        public async Task<IActionResult> Arhive(int id)
        {
            var arhive = _mainContext.ArhivPhones.Find(id);
            if (arhive != null)
            {
                var phoneChek = _mainContext.Phones.FirstOrDefault(x => x.Name == arhive.Name && x.Baground == arhive.Baground && x.Gb == arhive.Gb);
                if (phoneChek != null)
                {
                    var arhiveS = _mainContext.ArhivPhones.OrderByDescending(x => x.Id).ToList();
                    ModelState.AddModelError("", "Телефон с такими параметрами уже есть в наличии! Удалите или поменйяте параметры!");
                    return View(arhiveS);
                }
            }


            if (arhive != null)
            {
                Phone phone = new Phone
                {
                    //Id = _mainContext.ArhivPhones.FirstOrDefault(x => x.Id == id).PhoneId,
                    Image = _mainContext.ArhivPhones.Find(id).Image,
                    Name = _mainContext.ArhivPhones.Find(id).Name,
                    Baground = _mainContext.ArhivPhones.Find(id).Baground,
                    Gb = _mainContext.ArhivPhones.Find(id).Gb,
                    Sale = _mainContext.ArhivPhones.Find(id).Sale,
                    //VNalichie = _mainContext.ArhivPhones.Find(id).VNalichie,
                    Amount = 5
                };
                _mainContext.Phones.Add(phone);
                await _mainContext.SaveChangesAsync();

                _mainContext.ArhivPhones.Remove(arhive);
                await _mainContext.SaveChangesAsync();
            }
            return RedirectToAction("VsePhone");
        }

        public async Task<IActionResult> ArhiveNoAuto(int? id)
        {
            ArhiveView arhiveView = new ArhiveView();
            if (id != 0)
            {

                ArhivPhone arhive = await _mainContext.ArhivPhones.FindAsync(id);
                if (arhive != null)
                {
                    ArhiveEdit arhiveEdit = new ArhiveEdit();
                    arhiveEdit.Id = arhive.Id;
                    arhiveEdit.Image = arhiveEdit.Image;
                    arhiveEdit.Name = arhive.Name;
                    arhiveEdit.Gb = arhive.Gb;
                    arhiveEdit.Baground = arhive.Baground;
                    arhiveEdit.Sale = arhive.Sale;
                    arhiveEdit.Amount = 0;
                    arhiveEdit.PhoneId = arhive.PhoneId;
                    return View(arhiveEdit);

                }
                return RedirectToAction("Arhive");
            }
            else
                return RedirectToAction("Arhive");
        }


        [HttpPost]
        public async Task<IActionResult> ArhiveNoAuto(ArhiveEdit arhivEdit)
        {
            Phone phone = new Phone();
            phone.Name = arhivEdit.Name;
            phone.Gb = arhivEdit.Gb;
            phone.Baground = arhivEdit.Baground;
            phone.Sale = arhivEdit.Sale;
            //phone.VNalichie = phoneEditNew.VNalichie;
            phone.Amount = arhivEdit.Amount;
            var nophone = _mainContext.Phones.FirstOrDefault(x => x.Name == phone.Name && x.Gb == phone.Gb && x.Baground == phone.Baground && x.Id != phone.Id);
            var arhive = _mainContext.ArhivPhones.FirstOrDefault(x => x.Id == arhivEdit.Id);

            if (nophone != null)
            {
                ModelState.AddModelError("", "Телелфон с такими параметрами уже есть в наличии! Удалите или поменйяте параметры!");
                return View();
            }

            if (arhivEdit.Image != null)
            {
                if (arhivEdit.Image.FileName.Contains(".png") == false && arhivEdit.Image.FileName.Contains(".jpg") == false & arhivEdit.Image.FileName.Contains(".jpeg") == false)
                {
                    ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
                    return View();
                }
                else
                {
                    using (var binaryRedear = new BinaryReader(arhivEdit.Image.OpenReadStream()))
                    {
                        phone.Image = binaryRedear.ReadBytes((int)arhivEdit.Image.Length);
                    }
                }
            }
            else
            {
                ModelState.AddModelError("", "Выбирети картинку типа (.png, .jpg, jpeg)");
                return View();
            }

            if (arhive != null)
            {
				_mainContext.ArhivPhones.Remove(arhive);
			}
            _mainContext.Phones.Add(phone);
            await _mainContext.SaveChangesAsync();
            return RedirectToAction("VsePhone");
        }


        public async Task<IActionResult> DeleteArhive(int? id)
        {
            if (id != 0)
            {
                ArhivPhone n = await _mainContext.ArhivPhones.FindAsync(id);

                if (n != null)
                {
                    _mainContext.ArhivPhones.Remove(n);
                    await _mainContext.SaveChangesAsync();
                    return RedirectToAction("Arhive");
                }
                return RedirectToAction("Arhive");
            }
            else
                return RedirectToAction("Arhive");
        }


        public async Task<IActionResult> DeleteZakaz(int? id)
        {
            var catalog = _mainContext.Favorites.FindAsync(id);
            _mainContext.Remove(catalog);
            await _mainContext.SaveChangesAsync();
            return RedirectToAction("FavoritePage");
        }



        public IActionResult FavoritePage(List<FavoriteView> favoriteViews)
        {
            var id = _mainContext.Users.FirstOrDefault(x => x.Login == User.Identity.Name).Id;
            var favorite = _mainContext.Favorites.Where(x => x.UserId == id).ToList();

            foreach (var item in favorite)
            {
                FavoriteView view = new FavoriteView();
                view.Id = item.Id;
                view.Name = item.Name;
                view.Amount = item.Amount;
                view.Image = item.Image;
                view.Baground = item.Baground;
                view.Gb = item.Gb;
                view.Sale = item.Sale;
                view.ErrorMessage = null;
                view.PhoneId = item.PhoneId;
                view.UserId = item.UserId;
                favoriteViews.Add(view);
            }
            return View(favoriteViews);
        }



        [HttpPost]
        public async Task<IActionResult> FavoritePage(List<int> id, Dictionary<int, int> amount)
        {
            int userid = _mainContext.Users.FirstOrDefault(x => x.Login == User.Identity.Name).Id;

            var favoriteList = _mainContext.Favorites.Where(x => x.UserId == userid).ToList();
            List<FavoriteView> favoriteViewsList = new List<FavoriteView>();
            foreach (var item in favoriteList)
            {
                FavoriteView view = new FavoriteView();
                view.Id = item.Id;
                view.Name = item.Name;
                view.Amount = item.Amount;
                view.Image = item.Image;
                view.Baground = item.Baground;
                view.Gb = item.Gb;
                view.Sale = item.Sale;
                view.ErrorMessage = null;
                favoriteViewsList.Add(view);
            }

            if (id.Count() != 0)
            {

                int a = 0;

                for (int i = 0; i < id.Count; i++)
                {

                    int did = 0;
                    did = id[i];
                    var favorite = _mainContext.Favorites.Where(x => x.Id == did).Where(s => s.UserId == userid);


                    foreach (var p in favorite)
                    {
                        var phone = _mainContext.Phones.FirstOrDefault(x => x.Id == p.PhoneId);
                        if (phone == null)
                        {
                            ModelState.AddModelError("", "Данного товара уже нет в наличии!");
                            return View(favoriteList);
                        }
                        int col;
                        col = amount[did];
                        if (col > phone.Amount)
                        {
                            var f = favoriteViewsList.FirstOrDefault(x => x.Id == did);
                            f.ErrorMessage = "Вы пытаетесь купить больше, чем есть в наличии!";
                            //ModelState.AddModelError("", "Вы пытаетесь купить больше, чем есть в наличии!");
                            a++;
                        }
                    }
                }

                if (a > 0)
                {

                    ModelState.AddModelError("", "Вы пытаетесь купить больше, чем есть в наличии!");
                    return View(favoriteViewsList);
                }

                else
                {
                    string idsJson = JsonConvert.SerializeObject(id);
                    TempData["Id"] = idsJson;
                    string amountsJson = JsonConvert.SerializeObject(amount);
                    TempData["Amount"] = amountsJson;

                    return RedirectToAction("Conclusions", "Catalog");
                }
            }

            ModelState.AddModelError("", "Отметьте какие товары вы хотите приобрести!");
            return View(favoriteViewsList);
        }



        //public void Oformleniy(List<int> id, Dictionary<int, int> amount)
        //{
        //    //Finish(id, amount);
        //    //for (int i = 0; i < id.Count(); i++)
        //    //{
        //    //    int a = id[i];
        //    //    idd.Add(a);
        //    //}


        //    //int c = 7;
        //    //I();
        //    return View();
        //}

        public async Task<IActionResult> Conclusions()
        {
            string idsJson = TempData["Id"] as string;
            List<int> id = JsonConvert.DeserializeObject<List<int>>(idsJson);

            string amountsJson = TempData["Amount"] as string;
            Dictionary<int, int> amount = JsonConvert.DeserializeObject<Dictionary<int, int>>(amountsJson);

            int userid = _mainContext.Users.FirstOrDefault(x => x.Login == User.Identity.Name).Id;
            List<FavoriteСonclusion> сonclusions = new List<FavoriteСonclusion>();

            Favorite favorite = new Favorite();
            int sum = 0;
            for (int i = 0; i < id.Count; i++)
            {
                FavoriteСonclusion favoriteСonclusion = new FavoriteСonclusion();
                int did = 0;
                did = id[i];
                favorite = _mainContext.Favorites.Where(x => x.UserId == userid).FirstOrDefault(x => x.Id == did);
                int sale;
                sale = favorite.Sale;
                favoriteСonclusion.Name = _mainContext.Favorites.Find(did).Name;


                int col;
                col = amount[did];
                favoriteСonclusion.Sale = favorite.Sale;
                favoriteСonclusion.Amount = col;
                favoriteСonclusion.Price = sale * col;

                сonclusions.Add(favoriteСonclusion);
            }


            foreach (var item in сonclusions)
            {
                sum += item.Price;
            }

            dynamic dynamic = new ExpandoObject();
            dynamic.Conclusions = сonclusions;
            dynamic.Sum = sum;

            TempData["Sum"] = sum;

            idsJson = JsonConvert.SerializeObject(id);
            TempData["Id"] = idsJson;
            amountsJson = JsonConvert.SerializeObject(amount);
            TempData["Amount"] = amountsJson;

            return View(dynamic);
        }

        public IActionResult Oformleniy()
        {

            return View();
        }


        public async Task<IActionResult> Finish(string name)
        {
            Zakaz zakaz = new Zakaz();
            try
            {
                int userid = _mainContext.Users.FirstOrDefault(x => x.Login == User.Identity.Name).Id;

                string idsJson = TempData["Id"] as string;
                List<int> id = JsonConvert.DeserializeObject<List<int>>(idsJson);

                string amountsJson = TempData["Amount"] as string;
                Dictionary<int, int> amount = JsonConvert.DeserializeObject<Dictionary<int, int>>(amountsJson);

                int sum = (int)TempData["Sum"];

                zakaz.UserId = userid;

                var userdata = _mainContext.Users.Find(userid);
                zakaz.Login = userdata.Login;
                zakaz.Name = userdata.Name;
                zakaz.Surname = userdata.Surname;
                zakaz.Email = userdata.Email;
                zakaz.Summa = sum;
                zakaz.Address = name;

                int _min = 100000;
                int _max = 999999;
                int result = 0;

                Random _rdm = new Random();
                result = _rdm.Next(_min, _max);
                var Kod = _mainContext.Zakazs.FirstOrDefault(x =>x.Kod == result);
                if (Kod != null) 
                {
                    result = _rdm.Next(_min, _max);
                }
                zakaz.Kod = result;

                var d = 0;
                if (_mainContext.Pokupkas.FirstOrDefault(x => x.UserId == userid) != null)
                {
                    d = _mainContext.Pokupkas.Where(x => x.UserId == userid).Max(x => x.NumberZakaz);
                }
                int b = 1;
                for (int i = 0; d >= b; i++)
                {
                    b++;
                }
                zakaz.Number = b;
                _mainContext.Zakazs.Add(zakaz);
                await _mainContext.SaveChangesAsync();

                for (int i = 0; i < id.Count; i++)
                {
                    Pokupka pokupka = new Pokupka();
                    int did = 0;
                    did = id[i];
                    var favorite = _mainContext.Favorites.FirstOrDefault(x => x.Id == did);
                    if (favorite == null)
                    {
                        _mainContext.Zakazs.Remove(zakaz);
						await _mainContext.SaveChangesAsync();
						ModelState.AddModelError("", "Что-то пошло не так в системе, обновите систему или повторите попытку!");
						return View();
                    }
                    pokupka.PhoneId = favorite.PhoneId;
					int phoneid = favorite.PhoneId;
					pokupka.ZakazId = zakaz.Id;
					pokupka.UserId = userid;

                    pokupka.Image = favorite.Image;
					pokupka.Name = favorite.Name;
					pokupka.Gb = favorite.Gb;
					pokupka.Baground = favorite.Baground;
					pokupka.Sale = favorite.Sale;
					//pokupka.PhoneId = _mainContext.Favorites.Find(did).PhoneId;
					//int phoneid = _mainContext.Favorites.Find(did).PhoneId; ;
					//pokupka.ZakazId = zakaz.Id;
					//pokupka.UserId = userid;

					//pokupka.Image = _mainContext.Favorites.Find(did).Image;
					//pokupka.Name = _mainContext.Favorites.Find(did).Name;
					//pokupka.Gb = _mainContext.Favorites.Find(did).Gb;
					//pokupka.Baground = _mainContext.Favorites.Find(did).Baground;
					//pokupka.Sale = _mainContext.Favorites.Find(did).Sale;

					int col;
                    col = amount[did];

                    pokupka.Amount = col;
                    pokupka.NumberZakaz = b;

                    var idP = _mainContext.Favorites.Find(did).PhoneId;
                    var phoneMinus = _mainContext.Phones.Where(s => s.Id == idP).ToList();

                    foreach (var p in phoneMinus)
                    {
                        p.Amount -= col;

                        if (p.Amount > 0)
                        {
                            _mainContext.Phones.Update(p);
                        }

                        if (p.Amount <= 0)
                        {
                            _mainContext.Phones.Remove(p);
                            ArhivPhone arhivPhone = new ArhivPhone();
                            arhivPhone.Name = p.Name;
                            arhivPhone.PhoneId = p.Id;
                            arhivPhone.Image = p.Image;
                            arhivPhone.Amount = p.Amount;
                            arhivPhone.Baground = p.Baground;
                            arhivPhone.Gb = p.Gb;
                            arhivPhone.Sale = p.Sale;
                            _mainContext.ArhivPhones.Add(arhivPhone);

                            var favoriteList = _mainContext.Favorites.Where(x => x.PhoneId == phoneid);
                            foreach (var item in favoriteList)
                            {
                                _mainContext.Favorites.Remove(item);
                            }
                        }
                        if (p.Amount > 0)
                        {
                            var n = _mainContext.Favorites.Find(did);
                            _mainContext.Favorites.Remove(n);
                        }
                    }



                    _mainContext.Pokupkas.Add(pokupka);

                }
                await _mainContext.SaveChangesAsync();

                //Очистка TempData
                //TempData["Ids"] = null;
                //TempData["Amounts"] = null;
                try
                {
                    MailMessage message = new MailMessage();
                    message.IsBodyHtml = true;
                    message.From = new MailAddress("alikhan.iskhadzhiyev@bk.ru", "IStorE");
                    message.To.Add($"{userdata.Email}");
                    message.Subject = "Сообщение от IStorE";
                    message.Body = "<div>Спасибо за покупку!<div>"
					            	+ $"<div> Код Заказа: {zakaz.Kod}<div>"
									+ $"<div> Сумма заказа: {zakaz.Summa} руб.<div>";

                    //message.Attachments.Add(new Attachment("путь к файлу"));

                    using (SmtpClient client = new SmtpClient("smpt.mail.ru"))
                    {
                        client.Credentials = new NetworkCredential("alikhan.iskhadzhiyev@bk.ru", "YxuTJTfqXSBten7UNRaM\r\n");
                        client.Port = 587;
                        client.EnableSsl = true;
                        client.Send(message);

                        logger.LogInformation("Сообщение отправлено успешно!");
                    }
                }
                catch (Exception e)
                {
                    logger.LogError(e.GetBaseException().Message);
                }
                ModelState.AddModelError("", "Оформление прошло успешно");
                return View();
            }
            catch (Exception ex)
            {
                _mainContext.Zakazs.Remove(zakaz);
                await _mainContext.SaveChangesAsync();
                ModelState.AddModelError("", "Что-то пошло не так в системе, обновите систему и повторите попытку!");
                return View();
            }
        }



        //public async void Minus(int col, int id)
        //{
        //    var phones = _mainContext.Phones.Where(x => x.Id == id);

        //    foreach (var phone in phones)
        //    {
        //        phone.Amount -= col;
        //        _mainContext.Update(phone);
        //        _mainContext.SaveChangesAsync();
        //    }
        //}
        //public async Task<IActionResult> FavoritePage(List<int> id, Dictionary<int, int> amount)
        //{
        //    int ss = 0;
        //    int a = 1;
        //    Zakaz x = new Zakaz();
        //    var dj = _mainContext.Users.FirstOrDefault(x => x.Name == User.Identity.Name).Id;
        //    x.UserId = dj;
        //    var f = _mainContext.Users.FirstOrDefault(x => x.Name == User.Identity.Name);
        //    x.Login = f.Login;
        //    x.Email = f.Email;
        //    x.Name = f.Name;
        //    x.Surname = f.Surname;


        //    var d = 0;

        //    if (_mainContext.Pokupkas.FirstOrDefault(x => x.UserId == dj) != null)
        //    {
        //        d = _mainContext.Pokupkas.Where(x => x.UserId == dj).Max(x => x.NumberZakaz);
        //    }

        //    for (int i = 0; d >= a; i++)
        //    {
        //        a++;
        //    }
        //    x.Number = a;
        //    _mainContext.Zakazs.Add(x);
        //    await _mainContext.SaveChangesAsync();
        //    int zid = x.Id;

        //    if (id != null)
        //    {
        //        for (int i = 0; i < id.Count; i++)
        //        {
        //            Pokupka pokupka = new Pokupka();
        //            int did = 0;
        //            did = id[i];
        //            pokupka.PhoneId = _mainContext.Favorites.Find(did).PhoneId;
        //            pokupka.ZakazId = zid;
        //            pokupka.UserId = _mainContext.Users.FirstOrDefault(x => x.Name == User.Identity.Name).Id;

        //            pokupka.Image = _mainContext.Favorites.Find(did).Image;
        //            pokupka.Name = _mainContext.Favorites.Find(did).Name;
        //            pokupka.Gb = _mainContext.Favorites.Find(did).Gb;
        //            pokupka.Baground = _mainContext.Favorites.Find(did).Baground;
        //            pokupka.Sale = _mainContext.Favorites.Find(did).Sale;

        //            int col;
        //            col = amount[did];

        //            pokupka.Amount = col;
        //            pokupka.NumberZakaz = a;

        //            var idP = _mainContext.Favorites.Find(did).PhoneId;

        //            var phoneMinus = _mainContext.Phones.Where(x => x.Id == idP);
        //            foreach (var p in phoneMinus)
        //            {
        //                p.Amount -= col;

        //                if (p.Amount < 0)
        //                {
        //                    ss += 1;

        //                    _mainContext.Zakazs.Remove(x);
        //                    _mainContext.SaveChangesAsync();
        //                    ModelState.AddModelError("", "Вы пытаетесь купить больше, чем есть в наличии!");


        //                    //ModelState.AddModelError("Quantity", $"Вы пытаетесь купить больше, чем есть в наличии шт." + p.Name.ToString());
        //                }
        //                else
        //                {
        //                    _mainContext.Phones.Update(p);
        //                    var n = _mainContext.Favorites.Find(did);
        //                    _mainContext.Favorites.Remove(n);
        //                    _mainContext.Pokupkas.Add(pokupka);
        //                }
        //            }
        //        }

        //        if (ss > 0)
        //        {
        //            await _mainContext.SaveChangesAsync();
        //        }
        //        else
        //        {
        //            //return View("FavoritePage");
        //            return View(_mainContext.Favorites.Where(x => x.UserId == dj).Where(x => x.Amount > 0).ToList());
        //        }


        //    }

        //    return RedirectToAction("Oformleniy", "Catalog");
        //}

    }

}

