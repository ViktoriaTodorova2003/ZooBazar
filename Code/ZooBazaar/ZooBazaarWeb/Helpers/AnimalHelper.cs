using ZooBazaar.Model__Business_layer_.Animals;
using ZooBazaarWeb.Model;

namespace ZooBazaarWeb.Helpers
{
    public static class AnimalHelper
    {
        public static AnimalViewModel MapToView(this Animal model)
        {
            return new AnimalViewModel(model.name, model.age, model.tag, model.species, model.domain, model.diet, model.dietType);
        }
    }
}
