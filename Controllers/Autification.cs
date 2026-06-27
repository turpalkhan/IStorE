using IStorE.DAL.Models;
using IStorE.DAL;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using System.Net.Mail;
using System.Net;
using IStorE.Models;

namespace IStorE.Controllers
{
    public class Autification : Controller
    {
        private readonly ILogger<Autification> logger;
        private readonly MainContext _mainContext;
        public int UserId;

        public Autification(ILogger<Autification> logger, MainContext mainContext)
        {
            this.logger = logger;
            _mainContext = mainContext;
        }

        [HttpGet]
        public IActionResult Registration()
        {
            return View();
        }


        public IActionResult Confirmation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Confirmation(RecoveryView models)
        {
            var revoltedViewModels = _mainContext.Recoveries.FirstOrDefault(x => x.Email.Length > 0);
            if (revoltedViewModels != null)
            {
                _mainContext.Recoveries.Remove(revoltedViewModels);
            }

            var user = _mainContext.Users.FirstOrDefault(x => x.Email == models.Email);
            if (user != null)
            {
                List<RecoveryView> RevoltedViewModels = new List<RecoveryView>();
                Recovery revoltedViews = new Recovery();

                int a = 0;
                int b = 0;

                RevoltedViewModels.Clear();
                if (models != null)
                {
                    int _min = 1000;
                    int _max = 9999;
                    Random _rdm = new Random();
                    int result = _rdm.Next(_min, _max);

                    models.Psw = result;

                    revoltedViews.Email = models.Email;
                    revoltedViews.Psw = models.Psw;
                    revoltedViews.InputPsw = 0;
                    revoltedViews.NewPassword = Convert.ToString(a);
                    revoltedViews.RepeatPassword = Convert.ToString(b);

                    _mainContext.Recoveries.Add(revoltedViews);
                    await _mainContext.SaveChangesAsync();

                    //-----------------Уведомление_на_почту-----------------
                    try
                    {
                        MailMessage message = new MailMessage();
                        message.IsBodyHtml = true;
                        message.From = new MailAddress("alikhan.iskhadzhiyev@bk.ru", "IStorE");
                        message.To.Add($"{models.Email}");
                        message.Subject = "Пароль для восстановления";
                        message.Body = "<div>Пароль для восстановления<div>" +
                                       $"<div>{result}<div>";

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
						return RedirectToAction("NewPassword", "Autification");
					}
                    return RedirectToAction("NewPassword", "Autification");
                }
            }
            else
            {
                ModelState.AddModelError("", "Такого аккаунта не существует с такой почтой!");
            }
            return RedirectToAction("NewPassword", "Autification");
        }

        public IActionResult NewPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> NewPassword(RecoveryView models)
        {
            Recovery rec = new Recovery();
            //Вытащить из models пароли и поместить в revolm
            var revolted = _mainContext.Recoveries.FirstOrDefault(x => x.Email.Length > 0);
            if (revolted != null)
            {
                _mainContext.Recoveries.Remove(revolted);
            }

            revolted.NewPassword = models.NewPassword;
            revolted.RepeatPassword = models.RepeatPassword;
            _mainContext.Recoveries.Update(revolted);

            var user = _mainContext.Users.FirstOrDefault(x => x.Email == revolted.Email);

            user.Password = models.RepeatPassword.ToString();

            _mainContext.Users.Update(user);
            _mainContext.SaveChanges();
            return RedirectToAction("Vhod", "Autification");
        }


        [AcceptVerbs("Get", "Post")]
        public IActionResult CheckPassword(int inputPsw)
        {
            var recoveries = _mainContext.Recoveries.Where(x => x.Email.Length > 0);
            foreach (var item in recoveries)
            {
                if (inputPsw != item.Psw)
                    return Json(false); 
            }
            return Json(true);
        }

        [AcceptVerbs("Get", "Post")]
        public IActionResult CheckEmail(string email)
        {
            var user = _mainContext.Users.Where(x => x.Email == email);
            foreach (var item in user)
            {
                if (email == item.Email)
                    return Json(false);
            }
            return Json(true);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(RegistrModels models)
        {
            User user = await _mainContext.Users.FirstOrDefaultAsync(u => u.Login == models.Login || u.Email == models.Email);
            if (user == null)
            {   
                user = new User
                {
                    Name = models.Name,
                    Surname = models.Surname,
                    Login = models.Login,
                    Password = models.Password,
                    Email = models.Email,   
                };
                user.Role = Role.Клиент.ToString();

                _mainContext.Users.Add(user);
                await _mainContext.SaveChangesAsync();
                Content(User.Identity.Name);


                await Authenticate(user); // аутентификация

                return RedirectToAction("Index", "Home");
            }
            else
                ModelState.AddModelError("", "Такой аккаунт уже существует!");

            return View();
        }
            
        [HttpGet]   
        public IActionResult Vhod()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vhod(VhodModels models)
        {
            User user = await _mainContext.Users.FirstOrDefaultAsync(u => u.Login == models.Login && u.Password == models.Password);
            if (user != null)
            {
                await Authenticate(user); // аутентификация
                return RedirectToAction("Index", "Home");
            }
            else
                ModelState.AddModelError("", "Ошибка в логине или пароль");

            return View(models);
        }

        public async Task<IActionResult> Account()
        {
            _mainContext.Users.UpdateRange();
            var UserAccount = _mainContext.Users.Where(x => x.Login == User.Identity.Name).ToList();
            return View(UserAccount);
        }


        private async Task Authenticate(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimsIdentity.DefaultNameClaimType, user.Login),
                new Claim(ClaimsIdentity.DefaultRoleClaimType, user.Role),
            };
            UserId = user.Id;

            ClaimsIdentity id = new ClaimsIdentity(claims, "ApplicationCookie", ClaimsIdentity.DefaultNameClaimType,
            ClaimsIdentity.DefaultRoleClaimType);
            // установка аутентификационных куки
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id));
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
