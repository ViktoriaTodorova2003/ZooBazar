using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaarWeb.Model;

namespace ZooBazaarWeb.Helpers
{
    public static class AnimalHelper
    {
        public static AnimalViewModel MapToView(this Animal model)
        {
            return new AnimalViewModel(model.name, model.age, model.tag, model.species, model.domain, model.diet, model.dietType);
        }

        public static List<AnimalViewModel> MapToView(this List<Animal> animals)
        {
            List<AnimalViewModel> animalViews = new List<AnimalViewModel>();
            foreach (Animal animal in animals)
            {
                animalViews.Add(new AnimalViewModel(animal.name, animal.age, animal.tag, animal.species, animal.domain, animal.diet, animal.dietType));
            }
            return animalViews;
        }
    }
}
