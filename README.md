# Web.Auth.Demo
Web.Auth.Demo in .Net 6.0 + SQLite

var admin = new User
{
	Email = "admin@example.com",
	PasswordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("123456")))
};
var user = new User
{
	Email = "user@example.com",
	PasswordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("123456")))
};

var roleAdmin = new Role { Name = "Admin" };
var roleUser = new Role { Name = "User" };