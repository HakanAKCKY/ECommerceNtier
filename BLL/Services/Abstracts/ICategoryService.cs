using BLL.DTOs.CategoryDtos;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Abstracts
{
    public interface ICategoryService
    {
        //Data Transfer Object
        //View Models
        IEnumerable<CategoryDTO> GetAllCategories();


        IEnumerable<CategoryDTO> GetActiveCategories();

        IEnumerable<CategoryDTO> GetPassiveCategories();

        //todo: Burak
        Task AddCategory(AddCategoryDTO addCategoryDTO);

        Task AddRangeAsync(List<AddCategoryDTO> addCategoryDTOs);

        ////todo: Mert
        Task<CategoryDTO> GetCategory(int id);

     

        Task UpdateCategory(UpdateCategoryDTO updateCategoryDto);

        Task UpdateCategoryRangeAsync(List<UpdateCategoryDTO> updateCategoryDTOs);

        Task DeleteCategory(int ID);

        void DestroyCategory(int id);

        void DestroyCategoryRange(List<CategoryDTO> items);

    }
}
