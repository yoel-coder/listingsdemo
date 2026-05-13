using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listingdemo
{
    public class Listing
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateCreated { get; set; }
        public string PhoneNumber { get; set; }
        public string Text { get; set; }
        public int userid { get; set; }

    }
    public class User
    {
            public int Id { get; set; }
            public string Name { get; set; }
           
            public string Email { get; set; }
            public string PasswordHash { get; set; }
      
       
    }
    public class UserRepository
    {
        private readonly string _connectionString;
        public UserRepository(string ConnectonString)
        {
            _connectionString = ConnectonString;
        }
        public void AddUser(User user,string password)
        {

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "insert into Users (passwordhash,Email,Name)values(@password,@email,@name)";
            cmd.Parameters.AddWithValue("@Password",user.PasswordHash);
            cmd.Parameters.AddWithValue("@email", user.Email);
            
            cmd.Parameters.AddWithValue("@name", user.Name);
            connection.Open();
            cmd.ExecuteNonQuery();
        }
        public User Login (string email,string password)
        {
            var user = returnuserByEmail(email);
            if (user == null) { return null; }
            bool ismatch=BCrypt.Net.BCrypt.Verify(password,user.PasswordHash);
            return ismatch ? user : null;
        }
        public User returnuserByEmail(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "select * from users where email = @email";
            cmd.Parameters.AddWithValue("@email", email);
            connection.Open();
            var reader=cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }
            return new User { Email = email, Name = (string)reader["name"], PasswordHash = (string)reader["passwordhash"],Id=(int)reader["id"] };
        }

        public void PostListing(Listing listing,User user)
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "insert into listings (name,DateCreated,phoneNumber,text,userid)values(@name,@date,@PhoneNumber,@text,@userid)";
            cmd.Parameters.AddWithValue("@name", user.Name);
            cmd.Parameters.AddWithValue("@date", DateTime.Now);
            cmd.Parameters.AddWithValue("@phoneNumber", listing.PhoneNumber);
            cmd.Parameters.AddWithValue("@text", listing.Text);
            cmd.Parameters.AddWithValue("@userid", user.Id);
            connection.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id,User user)
        { 
            var connection = new SqlConnection(_connectionString);
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = "delete from listings where id = @id and userid=@userid";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@userid",user.Id);
            connection.Open();
            cmd.ExecuteNonQuery();
        }
        public List<Listing> GetListings()
        {

            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "select * from listings";
            var list = new List<Listing>();
            connection.Open();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Listing
                {
                    Id = (int)reader["id"],
                    Name = (string)reader["name"],
                    Text = (string)reader["text"],
                    DateCreated = (DateTime)reader["DateCreated"],
                    PhoneNumber = (string)reader["phoneNumber"],
                   userid= (int)reader["userid"]
                });
            }
            return list;
        }
        public bool emailAvail(string email)
        {

            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "select email from users where email=@email";
            cmd.Parameters.AddWithValue("@email", email);
            connection.Open();
            var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return true;
            }
            return false;
        }
                
            
        
        public List<Listing> GetListings(int id)
        {

            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "select * from listings where userid = @id";
            cmd.Parameters.AddWithValue("@id", id);
            var list = new List<Listing>();
            connection.Open();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Listing
                {
                    Id = (int)reader["id"],
                    Name = (string)reader["name"],
                    Text = (string)reader["text"],
                    DateCreated = (DateTime)reader["DateCreated"],
                    PhoneNumber = (string)reader["phoneNumber"],
                    userid = (int)reader["userid"]
                });
            }
            return list;
        }

    }
}
