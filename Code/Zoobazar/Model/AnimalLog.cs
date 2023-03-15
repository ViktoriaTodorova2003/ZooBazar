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
		private int id;
		private string notes;
		private Employee author;
		private DateTime lastUpdated;

		public AnimalLog(string notes, Employee author)
		{
			this.notes = notes;
			this.author = author;
		}
	}
}
