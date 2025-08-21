using ContactManager.Data;
using ContactManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContactManager.Controllers
{
	public class ContactsController : Controller
	{
		private readonly IContactRepository _repo;

		public ContactsController (IContactRepository repo)
		{
			_repo = repo;
		}

		public IActionResult Index()
		{
			var contacts = _repo.GetAll();
			return View(contacts);
		}

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]

		public IActionResult Create(Contact contact)
		{
			if (ModelState.IsValid)
			{
				_repo.Add(contact);
				return RedirectToAction("Index");
			}
			else
			{
				return View	(contact);
			}
		}
	}
}
