using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IProducts
{
    void AddProduct(Products product);
    void UpdateProduct(Products product);
    void DeleteProduct(int id);
    List<Products> GetAllProducts();

}
