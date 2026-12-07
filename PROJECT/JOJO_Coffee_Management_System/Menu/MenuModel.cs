namespace JOJO_Coffee_Management_System.Menu
{
    public class MenuModel
    {
        public int Id;
        public string ItemName;
        public int Price;

        public MenuModel(int id, string itemName, int price)
        {
            Id = id;
            ItemName = itemName;
            Price = price;
        }
    }
}
