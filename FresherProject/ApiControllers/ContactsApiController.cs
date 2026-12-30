using FresherProject.Data;
using FresherProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace FresherProject.ApiControllers
{
    public class ContactsApiController : ApiController
    {


        ContactData contactData = new ContactData();

        public IHttpActionResult Get()
        {
            List<Contact> contacts = contactData.GetContacts(null, null, null, null);

            return Ok(contacts);
        }
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            Contact contact = contactData.GetContactById(id);

            if (contact == null)
            {
                return NotFound();
            }

            return Ok(contact);
        }
        [HttpPost]
        public IHttpActionResult Post(Contact contact)
        {
            if (contact == null)
            {
                return BadRequest("Contact data is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            int newContactId = contactData.AddContact(
                contact.FullName,
                contact.Email,
                contact.PhoneNumber,
                contact.Category
            );

            if (newContactId == 0)
            {
                return BadRequest("This phone number already exists!");
            }

            contact.Id = newContactId;

            return Created(
                "api/ContactsApi/" + contact.Id,
                contact
            );
        }


        [HttpPut]
        public IHttpActionResult UpdateContact(int id, Contact contact)
        {
            if (contact == null)
            {
                return BadRequest("Contact data is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (id != contact.Id)
            {
                return BadRequest("Contact ID does not match.");
            }

            Contact existingContact = contactData.GetContactById(id);

            if (existingContact == null)
            {
                return NotFound();
            }

            contactData.UpdateContact(contact);

            return Ok("Contact updated successfully.");
        }
        [HttpDelete]
        public IHttpActionResult DeleteContact(int id)
        {
            Contact existingContact = contactData.GetContactById(id);

            if (existingContact == null)
            {
                return NotFound();
            }

            contactData.DeleteContact(id);

            return Ok("Contact deleted successfully!");
        }
    }
}


