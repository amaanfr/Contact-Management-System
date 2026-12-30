using FresherProject.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FresherProject.Data;

namespace FresherProject.Data
{
    public class ContactData
    {
        private String connectionString = ConfigurationManager.ConnectionStrings["ContactDb"].ConnectionString;

        public int AddContact(string fullName, string email, string phoneNumber, string category)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("InsertContact", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                cmd.Parameters.AddWithValue("@Category", category);

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result.ToString() == "DUPLICATE")
                {
                    return 0;
                }
                else
                {
                    return Convert.ToInt32(result);
                }
            }
        }
        




        public List<Contact> GetContacts(string fullName, string email, string category, string phoneNumber)
        {
            List<Contact> contacts = new List<Contact>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetContacts", con);
                cmd.CommandType = CommandType.StoredProcedure;

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    cmd.Parameters.AddWithValue("@FullName", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    cmd.Parameters.AddWithValue("@Email", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                }

                if (string.IsNullOrWhiteSpace(category))
                {
                    cmd.Parameters.AddWithValue("@Category", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Category", category);
                }

                if (string.IsNullOrWhiteSpace(phoneNumber))
                {
                    cmd.Parameters.AddWithValue("@PhoneNumber", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                }

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Contact contact = new Contact();

                    contact.Id = Convert.ToInt32(reader["Id"]);
                    contact.FullName = reader["FullName"].ToString();
                    contact.Email = reader["Email"].ToString();
                    contact.PhoneNumber = reader["PhoneNumber"].ToString();
                    contact.Category = reader["Category"].ToString();
                    contact.CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
                    contact.AccountAgeDays = Convert.ToInt32(reader["AccountAgeDays"]);

                    contacts.Add(contact);
                }

                reader.Close();
            }

            return contacts;
        }
        public Contact GetContactById(int id)
        {
            Contact contact = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Contacts WHERE Id = @Id", con
                );

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    contact = new Contact();

                    contact.Id = Convert.ToInt32(reader["Id"]);
                    contact.FullName = reader["FullName"].ToString();
                    contact.Email = reader["Email"].ToString();
                    contact.PhoneNumber = reader["PhoneNumber"].ToString();
                    contact.Category = reader["Category"].ToString();
                    contact.CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
                    contact.AccountAgeDays = (DateTime.Now - contact.CreatedDate).Days;
                }

                reader.Close();
            }

            return contact;
        }
        public void UpdateContact(Contact contact)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Contacts SET FullName = @FullName, Email = @Email, PhoneNumber = @PhoneNumber, Category = @Category WHERE Id = @Id",
                    con
                );

                cmd.Parameters.AddWithValue("@Id", contact.Id);
                cmd.Parameters.AddWithValue("@FullName", contact.FullName);
                cmd.Parameters.AddWithValue("@Email", contact.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", contact.PhoneNumber);
                cmd.Parameters.AddWithValue("@Category", contact.Category);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
            public void DeleteContact(int id)
            {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Contacts WHERE Id = @Id", con
                );

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

        }

    }


}









    