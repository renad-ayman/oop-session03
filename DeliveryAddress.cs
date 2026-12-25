namespace OOP_3rd_Assignment
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public decimal BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, decimal buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
    }
}