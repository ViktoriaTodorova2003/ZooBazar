using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.Model__Business_layer_.Animals
{
    public class AnimalLog
    {
		public int id { get; private set; }
		public Animal Animal { get; private set; }
		public string notes { get; private set; }
		public Employee author { get; private set; }
		public DateTime lastUpdated { get; private set; }

		public AnimalLog(int id, Animal animal, string notes, DateTime lastUpdated, Employee author)
		{
			this.id = id;
			this.Animal = animal;
			this.notes = notes;
			this.author = author;
			this.lastUpdated = lastUpdated;
		}
        public AnimalLog( Animal animal, string notes, DateTime lastUpdated, Employee author)
        {
            this.Animal = animal;
            this.notes = notes;
            this.author = author;
            this.lastUpdated = lastUpdated;
        }
    }
}
