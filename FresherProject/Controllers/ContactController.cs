using FresherProject.Data;
using FresherProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FresherProject.Controllers
{
    public class ContactController : Controller
    {
        ContactData contactData = new ContactData();



        public ActionResult Index(string fullName, string email, string category, string phoneNumber)
        {
            List<Contact> contacts = contactData.GetContacts(fullName, email, category, phoneNumber);

            return View(contacts);
        }




        [HttpPost]
        public ActionResult Add(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                return Content("Please enter valid contact details.");
            }

            int result = contactData.AddContact(
                contact.FullName,
                contact.Email,
                contact.PhoneNumber,
                contact.Category
            );

            if (result == 0)
            {
                return Content("This phone number already exists");
            }

            return Content("Contact added successfully");
        }
    }
}