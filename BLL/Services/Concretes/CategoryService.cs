using BLL.DTOs.CategoryDtos;
using BLL.Services.Abstracts;
using DAL.Repositories;
using Model.Entities;

namespace BLL.Services.Concretes
{
    public class CategoryService : ICategoryService
    {
        private readonly IBaseRepository<Category> _categoryRepository;

        public CategoryService(IBaseRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task AddCategory(AddCategoryDTO addCategoryDTO)
        {
            try
            {
                var category = new Category()
                {
                    CategoryName = addCategoryDTO.CategoryName,
                    Description = addCategoryDTO.Description
                };

                await _categoryRepository.CreateAsync(category);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public IEnumerable<CategoryDTO> GetAllCategories()
        {
           var categories=_categoryRepository.GetAll();
           return categories.Select(x => new CategoryDTO
            {
                ID = x.ID,
                CategoryName = x.CategoryName,
                Description = x.Description
            }).ToList();
        }


        public async Task DeleteCategory(int ID)
        {
           

            await _categoryRepository.DeleteAsync(ID);
        }
            

        public async Task<CategoryDTO> GetCategory(int id)
        {
            var category = await _categoryRepository.GetById(id);

            var getCategory = new CategoryDTO
            {
                ID = category.ID,
                CategoryName = category.CategoryName,
                Description = category.Description
            };
            return getCategory;



        }

        public IEnumerable<CategoryDTO> GetActiveCategories()
        {
            var categories = _categoryRepository.GetActives();
            return categories.Select(x => new CategoryDTO
            {
                ID = x.ID,
                CategoryName = x.CategoryName,
                Description = x.Description
            }).ToList();
        }

        public IEnumerable<CategoryDTO> GetPassiveCategories()
        {
            var categories = _categoryRepository.GetPassives();
            return categories.Select(x => new CategoryDTO
            {
                ID = x.ID,
                CategoryName = x.CategoryName,
                Description = x.Description
            }).ToList();
        }

        public async Task AddRangeAsync(List<AddCategoryDTO> addCategoryDTOs)
        {
            try
            {
                List<Category> categories = new List<Category>();
                foreach (var category in addCategoryDTOs)
                {
                    Category cat = new Category
                    {
                        CategoryName = category.CategoryName,
                        Description = category.Description
                    };
                    categories.Add(cat);
                }

                await _categoryRepository.CreateRangeAsync(categories);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public async Task UpdateCategory(UpdateCategoryDTO updateCategoryDto)
        {
            try
            {

                Category category = new Category
                {
                    IsActive = updateCategoryDto.IsActive,
                    CategoryName = updateCategoryDto.CategoryName,
                    Description = updateCategoryDto.Description
                };
                await _categoryRepository.UpdateAsync(category);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public async Task UpdateCategoryRangeAsync(List<UpdateCategoryDTO> updateCategoryDTOs)
        {
            try
            {
                List<Category> categories = new List<Category>();
                foreach (var category in updateCategoryDTOs)
                {
                    Category cat = new Category
                    {
                        IsActive= category.IsActive,
                        CategoryName = category.CategoryName,
                        Description = category.Description
                    };
                    categories.Add(cat);
                }

                await _categoryRepository.UpdateRangeAsync(categories);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public async void DestroyCategory(int id)
        {
            try
            {
                 _categoryRepository.Destroy(id);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public void DestroyCategoryRange(List<CategoryDTO> items)
        {
            try
            {

                List<Category> categories = new List<Category>();
                foreach (var category in items)
                {
                    Category cat = new Category
                    {
                        
                        CategoryName = category.CategoryName,
                        Description = category.Description
                    };
                    categories.Add(cat);
                }

                _categoryRepository.DestroyRange(categories);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}