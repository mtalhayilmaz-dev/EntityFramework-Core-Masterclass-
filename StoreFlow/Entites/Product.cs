namespace StoreFlow.Entites
{
    public class Product
    {
        //Ürün
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public int ProductStok { get; set; }
        public int CategoryID { get; set; }
        public Category Category { get; set; }

        public List<Order> Orders { get; set; }

    }
}
