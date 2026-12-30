using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.Remoting.Contexts;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ApiTester
{
    class Program
    {
        static async Task Main(string[] args)
        {
            HttpClient client = new HttpClient();

            string url = "https://localhost:44349/api/ContactsApi/5";

            HttpResponseMessage response = await client.GetAsync(url);

            string result = await response.Content.ReadAsStringAsync();

            Contact contact = JsonConvert.DeserializeObject<Contact>(result);

            Console.WriteLine("Contact Name: " + contact.FullName);
            Console.WriteLine("Email: " + contact.Email);

            Console.ReadLine();
        }
    }

    public class Contact
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Category { get; set; }
    }
}