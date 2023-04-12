using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZooBazaar.Model__Business_layer_.Animals;
using ZooBazaarWeb.Model;
using ZooBazaarWeb.Helpers;

namespace ZooBazaarWeb.Pages
{
    public class AnimalsModel : PageModel
    {
        private readonly AnimalManager animalManager = new AnimalManager();

        public string SearchTerm { get; set; }
        public List<AnimalViewModel> Animals { get; set; }
        private List<AnimalViewModel> searchResults = new();

        public void OnGet(string searchTerm)
        {
            SearchTerm = searchTerm;
            List<AnimalViewModel> animalList = new();

            foreach (Animal animal in animalManager.GetAllAnimals())
            {
                animalList.Add(animal.MapToView());
            }

            IQueryable<AnimalViewModel> animals = animalList.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchResults.Clear();
                if (animals.Any(a => a.tag.ToLower().Contains(searchTerm.ToLower())))
                {
                    foreach (AnimalViewModel animal in animals.Where(a => a.tag.ToLower().Contains(searchTerm.ToLower())))
                    {
                        if (!searchResults.Contains(animal))
                        {
                            searchResults.Add(animal);
                        }
                    }
                }
                if (animals.Any(a => a.name.ToLower().Contains(searchTerm.ToLower())))
                {
                    foreach (AnimalViewModel animal in animals.Where(a => a.name.ToLower().Contains(searchTerm.ToLower())))
                    {
                        if (!searchResults.Contains(animal))
                        {
                            searchResults.Add(animal);
                        }
                    }
                }
                if (animals.Any(a => a.species.ToLower().Contains(searchTerm.ToLower())))
                {
                    foreach (AnimalViewModel animal in animals.Where(a => a.species.ToLower().Contains(searchTerm.ToLower())))
                    {
                        if (!searchResults.Contains(animal))
                        {
                            searchResults.Add(animal);
                        }
                    }
                }
                if (animals.Any(a => a.domain.ToLower().Contains(searchTerm.ToLower())))
                {
                    foreach (AnimalViewModel animal in animals.Where(a => a.domain.ToLower().Contains(searchTerm.ToLower())))
                    {
                        if (!searchResults.Contains(animal))
                        {
                            searchResults.Add(animal);
                        }
                    }
                }
                Animals = searchResults;
            }
            else
            {
                Animals = animalList;
            }
        }
    }
}
