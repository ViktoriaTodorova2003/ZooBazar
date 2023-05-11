using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;
using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaar.OperationsPersistancelayer;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.ModelBusinesslayer.Animals
{
    public class AnimalManager
    {
        AnimalRepository animalRepository = new AnimalRepository();
        Animal selectedAnimal;

        public void AddAnimal(string name, int age, string tag, string species, string domain, string diet, string dietType, string status)
        {
            Animal newAnimal = new Animal(name, age, tag, species, domain, diet, dietType, status);
            animalRepository.StoreAnimal(newAnimal);
        }

        public void RemoveAnimal(string selectedAnimal)
        {
            Animal? toBeDeleted = animalRepository.GetAnimals().Where(a => a.ToString() == selectedAnimal).FirstOrDefault();

            if (toBeDeleted != null)
            {
                animalRepository.DeleteAnimal(toBeDeleted);
            }
            else
            {
                throw new Exception("Selected animal is null");
            }
        }

        public List<Animal> GetAnimals()
        {
            return this.animalRepository.GetAnimals();
        }

        public List<Animal> GetAnimals(string searchBarText)
        {
            return animalRepository.GetAnimals(searchBarText);
        }

        public List<Animal> GetAnimals(Employee employee)
        {
            return animalRepository.GetAnimals(employee);
        }

        public List<Animal> GetAnimals(string searchBarText, Employee employee)
        {
            return animalRepository.GetAnimals(searchBarText, employee);
        }

        public void SetSelectedAnimal(string selectedAnimalInfo)
        {
            // This could be changed to an sql statement for performance
            foreach (Animal a in animalRepository.GetAnimals())
            {
                if (selectedAnimalInfo == a.ToString())
                {
                    selectedAnimal = a;
                }
            }

            if (selectedAnimal == null)
            {
                throw new Exception("Selected animal is null");
            }
        }

        public Animal GetSelectedAnimal()
        {
            return selectedAnimal;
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
