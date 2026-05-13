using static ThreeSPOS.Sales.Apis.MenuSyncV2.Dtos.SyncMenuDto;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Helpers
{
    public static class MenuHelper
    {

        public static string imageUrlBase { get; set; } = "https://3spos-testing.gumlet.io";
        public static IEnumerable<Item> FlattenItems(IEnumerable<Item> items)
        {
            if (items == null)
            {
                yield break;
            }
            foreach (var item in items)
            {
                yield return item;
                if (item.Modifiers != null)
                {
                    foreach (var modifier in item.Modifiers)
                    {
                        if (modifier.Options != null)
                        {
                            foreach (var child in FlattenItems(modifier.Options))
                            {
                                yield return child;
                            }
                        }
                    }
                }
            }
               
        }

        public static IEnumerable<Item> FlattenCategoryItems(IEnumerable<Item> items)
        {
            if (items == null)
            {
                yield break;
            }
            foreach (var item in items)
            {
                yield return item;            
            }
        }

        public static IEnumerable<Item> GetModifierOptionsList(IEnumerable<Category> categories)
        {
           var allOptionItems = categories.SelectMany(c => c.Items).SelectMany(i => FlattenItems(new List<Item> { i }));
           var modifiersList=allOptionItems.Where(i => i.Modifiers != null && i.Modifiers.Any());
            var optionsList = categories
            .SelectMany(c => c.Items ?? Enumerable.Empty<Item>())
            .SelectMany(i => FlattenItems(new List<Item> { i }))
            .Where(i => i?.Modifiers != null && i.Modifiers.Any())
            .SelectMany(i => i.Modifiers.SelectMany(m => m.Options ?? Enumerable.Empty<Item>()));
                   return optionsList;
        }
    }
}
