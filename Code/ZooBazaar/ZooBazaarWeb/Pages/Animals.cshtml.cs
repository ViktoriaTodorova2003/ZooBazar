using Microsoft.AspNetCore.Mvc.RazorPages;
using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaarWeb.Model;
using ZooBazaarWeb.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace ZooBazaarWeb.Pages
{
    [Authorize]
    public class AnimalsModel : PageModel
    {
        private readonly AnimalManager animalManager = new AnimalManager();

        public string SearchTerm { get; set; }
        public List<AnimalViewModel> Animals { get; set; }

        public void OnGet(string searchTerm)
        {
            SearchTerm = searchTerm;
            List<AnimalViewModel> animalList = new();

            foreach (Animal animal in animalManager.GetAnimals())
            {
                animalList.Add(animal.MapToView());
            }

            IQueryable<AnimalViewModel> animals = animalList.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                Animals = AnimalHelper.MapToView(animalManager.GetAnimals(searchTerm));
            }
            else
            {
                Animals = animalList;
            }
        }
    }
}
