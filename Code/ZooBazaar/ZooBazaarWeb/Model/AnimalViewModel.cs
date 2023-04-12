using ZooBazaar.Model__Business_layer_.Animals;

namespace ZooBazaarWeb.Model
{
    public class AnimalViewModel
    {
        public string name;
        public int age;
        public string tag;
        public string species;
        public string domain;
        public string diet;
        public string dietType;

        public AnimalViewModel(string name, int age, string tag, string species, string domain, string diet, string dietType)
        {
            this.name = name;
            this.age = age;
            this.tag = tag;
            this.species = species;
            this.domain = domain;
            this.diet = diet;
            this.dietType = dietType;
        }
    }
}
