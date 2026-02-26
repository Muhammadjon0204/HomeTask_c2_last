using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface ICategories
{
    void AddCategory(Categories category);
    void UpdateCategory(Categories category);
    void DeleteCategory(int id);
    void DeactivateCategory(int id);
    List<Categories> GetAllCategories();
}
