using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.ModelBusinesslayer.Animals
{

    public class Animal
    {
        public string name;
        public int age;
        public string tag;
        public string species;
        public string domain;
        public string diet;
        public string dietType;
        public string status;
        private List<AnimalLog> History;

        public Animal(string name, int age, string tag, string species, string domain, string diet, string dietType, string status)
        {
            this.name = name;
            this.age = age;
            this.tag = tag;
            this.species = species;
            this.domain = domain;
            this.diet = diet;
            this.dietType = dietType;
            this.status = status;
        }

        /*public void AddLog(string notes, Employee edittedBy)
		{
			AnimalLog log = new AnimalLog(notes, edittedBy);
			History.Add(log);
		}

		public void EditLog(AnimalLog selectedLog, string updatedNotes, Employee edittedBy)
		{
			History.Remove(selectedLog);
			AnimalLog log = new AnimalLog(updatedNotes, edittedBy);
			History.Add(log);
		}

		public void DeleteLog(AnimalLog selectedLog) 
		{
			History.Remove(selectedLog);
		}*/

        public string GetName()
        {
            return name;
        }

        public int GetAge()
        {
            return age;
        }

        public string GetTag()
        {
            return tag;
        }

        public string GetSpecies()
        {
            return species;
        }

        public string GetDomain()
        {
            return domain;
        }

        public string GetDiet()
        {
            return diet;
        }

        public string GetDietType()
        {
            return dietType;
        }

        public string GetStatus()
        {
            return status;
        }

        public override string ToString()
        {
            return $"{name}: {age} years old, {species} ({tag})";
        }
    }
}
