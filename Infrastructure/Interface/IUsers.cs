using System;
using System.Data;
using Domain.Entities;
using Npgsql;

namespace Infrastructure.Interface;

public interface IUsers
{

    public void AddUser(Users user);
    public void UpdateUser(Users user);
    public void DeleteUser(int id);
    public List<Users> GetAllUsers();


}

