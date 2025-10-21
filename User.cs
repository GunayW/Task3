using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace UserClassTask;

internal class User
{ 
    private static int _idcounter=0;
    private int _id;
    private string _fullname;
    private string _email;
    private string _password;
    private int _age;
    public int Id
    {
        get { return _id; }
        private set { _id = value; }
    }

    public string Fullname
    {
        get { return _fullname; }
        set { _fullname = value; }
    }

    public string Email
    {
        get { return _email; }
        set { _email = value; }
    }

    public string Password
    {
        get { return _password; }
        set
        {
            if (PasswordChecker(value))
                _password = value;
        }
    }

    public int Age
    {
        get { return _age; }
        set { _age = value; }
    }
    public User(string email, string password)
    {
         Id = ++_idcounter;
        Email = email;

        if (PasswordChecker(password))
            Password = password;
        else
            Password = null;
    }
    public bool PasswordChecker(string password)
    {
        if (password.Length < 8)
            return false;

        bool hasUpper = false, hasLower = false, hasDigit = false;

        foreach (char c in password)
        {
            if (char.IsUpper(c)) hasUpper = true;
            else if (char.IsLower(c)) hasLower = true;
            else if (char.IsDigit(c)) hasDigit = true;
        }

        return hasUpper && hasLower && hasDigit;
    }
    public string GetInfo()
    {
        return $"ID: {Id} | Fullname: {Fullname} | Email: {Email}";
    }
}


