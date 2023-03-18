using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;

namespace ZooBazaar.Model__Business_layer_.Animals
{
    public class AnimalManager
    {
        private List<Animal> allAnimals;
        Animal selectedAnimal;

        public void AddAnimal(string name, int age, string tag, string species, string domain, string diet)
        {
            Animal animal = new Animal(name, age, tag, species, domain, diet);
            allAnimals.Add(animal);
        }

        public void RemoveAnimal(Animal selectedAnimal, string name, int age, string tag, string species, string domain, string diet)
        {
            allAnimals.Remove(selectedAnimal);
            Animal animal = new Animal(name, age, tag, species, domain, diet);
            allAnimals.Add(animal);
		}

        public void DeleteAnimal(Animal selectedAnimal)
        {
            allAnimals.Remove(selectedAnimal);
        }

        public List<Animal> GetAllAnimals()
        {
            return allAnimals;
        }

        public void SetSelectedAnimal(string currentAnimal)
        {
           foreach(Animal a in allAnimals)
            {
                if (currentAnimal == a.GetInfo())
                {
                    selectedAnimal= a;
                }
            }
        }
    }
}
