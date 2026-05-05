using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using Shop_Clothes.Services;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class ContactController : Controller
    {
        private readonly Shop_clothesContext _context;
        private readonly EmailService _emailService;

        public ContactController(Shop_clothesContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }
        public IActionResult Index(int? page)
        {
            int pageSize = 10; // số bản ghi mỗi trang
            int pageNumber = page ?? 1; // mặc định là trang 1 nếu không có tham số page

            var contacts = _context.Contacts
                                   .OrderByDescending(c => c.Date) // sắp xếp theo ngày mới nhất
                                   .ToPagedList(pageNumber, pageSize);

            return View(contacts);
        }


        [Route("contact.html")]
        [HttpGet]
        public IActionResult Contact()
        {
            ViewBag.cf = _context.Configs.ToList();
            return View();
        }

        [Route("contact.html")]
        [HttpPost]
        public async Task<IActionResult> Contact(Contact model)
        {
            if (ModelState.IsValid)
            {
                model.Date = DateTime.Now;
                model.Active = 1;
                _context.Contacts.Add(model);
                _context.SaveChanges();

                // Gửi mail cho admin
                string subject = $"Liên hệ mới từ {model.Name}";
                string body = $@"
                    <h3>Thông tin liên hệ</h3>
                    <p><b>Tên:</b> {model.Name}</p>
                    <p><b>Email:</b> {model.Mail}</p>
                    <p><b>Điện thoại:</b> {model.Phone}</p>
                    <p><b>Nội dung:</b> {model.Detail}</p>
                    <p><i>Ngày gửi: {model.Date}</i></p>
                ";

                await _emailService.SendEmailAsync("adminemail@gmail.com", subject, body);

                ViewBag.Message = "Cảm ơn bạn đã liên hệ. Chúng tôi sẽ phản hồi sớm nhất!";
            }

            ViewBag.cf = _context.Configs.ToList();
            return View();
        }
    }
}
