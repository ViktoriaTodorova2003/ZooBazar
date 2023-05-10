using ZooBazaar.Model__Business_layer_.Users;
using ZooBazaar.Operations__Persistance_layer_;

namespace ZooBazaar.Model__Business_layer_.Animals
{
    public class AnimalManager
    {
        AnimalRepository animalRepository = new AnimalRepository();
        private List<Animal>? allAnimals = new List<Animal>();
        Animal selectedAnimal;

        public void AddAnimal(string name, int age, string tag, string species, string domain, string diet, string dietType, string status)
        {
            Animal newAnimal = new Animal(name, age, tag, species, domain, diet, dietType, status);
            allAnimals.Add(newAnimal);
            animalRepository.StoreAnimal(newAnimal);
        }

        public void RemoveAnimal(string selectedAnimal)
        {
            Animal toBeDeleted = null;
            foreach (Animal a in allAnimals)
            {
                if (a.GetInfo() == selectedAnimal)
                {
                    toBeDeleted = a;
                }
            }
            allAnimals.Remove(toBeDeleted);
            animalRepository.DeleteAnimal(toBeDeleted);

        }

        public void DeleteAnimal(Animal selectedAnimal)
        {
            allAnimals.Remove(selectedAnimal);
        }

        public List<Animal> GetAllAnimals()
        {
            allAnimals = this.animalRepository.GetAnimals();
            return allAnimals;
        }

        public List<string> SearchAnimal(string searchBarText)
        {
            List<string> Results = new List<string>();
            foreach (Animal a in allAnimals)
            {
                if (a.GetInfo().ToLower().Contains(searchBarText.ToLower()))
                {
                    if (a.name.ToLower().Contains(searchBarText.ToLower()))
                    {
                        Results.Add(a.GetInfo());
                    }
                    else
                    {
                        Results.Add(a.GetInfo());
                    }
                }
            }
            if (Results.Count == 0)
            {
                Results.Add("No results were found");
            }

            return Results;
        }

        public void SetSelectedAnimal(string selectedAnimalInfo)
        {
            foreach (Animal a in allAnimals)
            {
                if (selectedAnimalInfo == a.GetInfo())
                {
                    selectedAnimal = a;
                }
            }
        }

        public Animal GetSelectedAnimal()
        {
            return selectedAnimal;
        }

        public List<Animal> GetAssignedAnimals(Employee employee)
        {
            return animalRepository.GetAssignedAnimals(employee);
        }

        public List<Animal> GetUnassignedAnimals()
        {
            return animalRepository.GetUnassignedAnimals();
        }

        public List<AnimalLog> GetLogs(Animal animal)
        {
            return animalRepository.GetAnimalLogs(animal.GetTag());
        }

        public void AddLog(Animal animal, string notes, Employee author)
        {
            AnimalLog log = new AnimalLog(animal, notes, DateTime.UtcNow, author);
            animalRepository.StoreLog(log);
        }

        public void ChangeStatus(string newStatus)
        {
            animalRepository.ChangeStatus(selectedAnimal, newStatus);
        }
    }
}
