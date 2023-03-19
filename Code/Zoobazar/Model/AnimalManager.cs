using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;
using ZooBazaar.Model__Business_layer_.Animals;

namespace ZooBazaar.Model__Business_layer_.Animals
{
    public class AnimalManager
    {
        private List<Animal>? allAnimals = new List<Animal>();
        Animal selectedAnimal;

        public void AddAnimal(string name, int age, string tag, string species, string domain, string diet)
        {
            Animal newAnimal = new Animal(name, age, tag, species, domain, diet);
            allAnimals.Add(newAnimal);
        }

        public void RemoveAnimal(string selectedAnimal)
        {
            Animal toBeDeleted= null;
            foreach(Animal a in allAnimals)
            {
                if (a.GetInfo() == selectedAnimal)
                {
                    toBeDeleted = a;
                }
            }
            allAnimals.Remove(toBeDeleted);
		}

        public void DeleteAnimal(Animal selectedAnimal)
        {
            allAnimals.Remove(selectedAnimal);
        }

        public List<Animal> GetAllAnimals()
        {
            return allAnimals;
        }

        public List<string> SearchAnimal(string searchBarText)
        {
            List<string> Results= new List<string>();
			foreach (Animal a in allAnimals)
			{
				if (a.GetInfo().ToLower().Contains(searchBarText.ToLower()))
				{
                    Results.Add(a.GetInfo());
				}
			}
            if (Results.Count == 0)
            {
                Results.Add("No reults were found");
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
    }
}
