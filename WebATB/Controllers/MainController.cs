using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;
using WebATB.Data;
using WebATB.Data.Entities;
using WebATB.Interfaces;
using WebATB.Models.Category;

namespace WebATB.Controllers;



public class MainController(AppATBDbContext dbContext, 
    IMapper mapper,
    IImageService imageService) : Controller
{
    
    public async Task<IActionResult> Index()
    {
       

        var model = await dbContext.Categories
            .ProjectTo<CategoryItemModel>(mapper.ConfigurationProvider)
            .ToListAsync();

        return View(model);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateModel model)
    {
        var existingCategory = dbContext.Categories.FirstOrDefault(c => c.Name == model.Name);
        if (existingCategory != null)
        {
            
            ModelState.AddModelError("Name", $"Категорія з такою назвою вже існує id = {existingCategory.Id}");
        }

        if (!ModelState.IsValid) 
        {
            return View(model);
        }
        
        var fileName = string.Empty;
        if (model.Image != null)
        {
            fileName = await imageService.SaveImageAsync(model.Image);
           
        }

        var entity = mapper.Map<CategoryEntity>(model);

        entity.Image = fileName;
        dbContext.Categories.Add(entity);
        dbContext.SaveChanges();

        return RedirectToAction(nameof(Index));
    }


    
    [HttpGet]
    public IActionResult Update(int id)
    {
       
        var model = dbContext.Categories
            .ProjectTo<CategoryUpdateModel>(mapper.ConfigurationProvider)
            .FirstOrDefault(c => c.Id == id);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Update(CategoryUpdateModel model)
    {
        var entity = dbContext.Categories.FirstOrDefault(c => c.Id == model.Id);
        if (entity == null)
            return NotFound(); 

        var existingCategory = dbContext.Categories
            .Where(c => c.Id != model.Id)
            .FirstOrDefault(c => c.Name == model.Name);

        if (existingCategory != null)
        {
            
            ModelState.AddModelError("Name", $"Категорія з такою назвою вже існує id = {existingCategory.Id}");
        }

        if (!ModelState.IsValid) 
        {
            model.Image = $"/images/200_{entity.Image}"; 
            return View(model);
        }

        var fileName = string.Empty;
        if (model.ImageFile != null)
        {
          

            fileName = await imageService.SaveImageAsync(model.ImageFile);
        }

        if (string.IsNullOrEmpty(fileName) == false) 
        {
            
            if (!string.IsNullOrEmpty(entity.Image))
                await imageService.DeleteImageAsync(entity.Image);
            entity.Image = fileName;
        }

        mapper.Map(model, entity);
        dbContext.SaveChanges(); 

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var category = dbContext.Categories
            .ProjectTo<CategoryItemModel>(mapper.ConfigurationProvider)
            .FirstOrDefault(c => c.Id == id);
        if (category == null)
        {
            return NotFound();
        }
        
        return View(category);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(CategoryEntity model)
    {
        var category = dbContext.Categories.FirstOrDefault(c => c.Id == model.Id);
        if (category == null)
        {
            return NotFound();
        }
        if (category.Image != null)
        {
            await imageService.DeleteImageAsync(category.Image);
        }
        dbContext.Categories.Remove(category);
        dbContext.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
