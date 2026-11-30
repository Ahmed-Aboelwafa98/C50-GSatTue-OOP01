namespace Assignment_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //it strackt so when it copy it will copy the reference(same varyables) to the same object in memory and if i want to change any thing in the copy referense in dosent change in the first refrens
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //Customer variable is a class and when i copy it carry the same refrens and any change will be change in both of them
            #endregion
            #region Q02
            //a) a) Identify at least three problems with this design from an encapsulation perspective.
            //1- any one can see it 
            //2- any one can change in its value
            //3- cannt control 
            //4- cannt validate the value

            //b) b) How can private fields and public properties improve this design?
            //make the fields private and create public properties to get an set the value and make control validation
            #endregion
            #region Q03
            //1. Create a DeliveryAddress struct with://Part02
            //DeliveryAddress deliveryAddress = new DeliveryAddress("City", "Street", 123);
            //Console.WriteLine(deliveryAddress.GetFullAddress());
            #endregion
            #region Q part0201

            //-• The first constructor receives only trackingCode.
            //-• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
            //-default destination.

            //Shipment s = new Shipment("123456789");
            //Console.WriteLine(s);
            //Console.WriteLine("#################################################");
            //Shipment s = new Shipment();
            //Console.WriteLine(s);

            #endregion
            #region Q part0202
            // -The second constructor receives trackingCode, description, weight, deliveryFee, and destination
            //Shipment s = new Shipment("12334", "Description", 33, 8, new DeliveryAddress("dd", "Street", 123));
            //Console.WriteLine(s);
            //Shipment s = new Shipment("11");
            //Console.WriteLine(s);
            #endregion
            #region Q part03
            // -Add the following methods to Shipment:
            //-• UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
            //-• PrintShipment(): prints all shipment information, including the estimated cost.

            //Shipment s = new Shipment();
            //s.PrintShipment();

            #endregion
        }

    }
}

