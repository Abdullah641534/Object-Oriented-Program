using System;
using System.IO;

namespace JOJO_Coffee_Management_System.Bill
{
    public class BillRepo
    {
        private string billFile = "bill.txt";
        private string salesFile = "Sales.txt";

        public void SaveBill(BillModel bill)
        {
            File.WriteAllText(billFile, bill.TotalAmount.ToString());
            File.WriteAllText(salesFile, bill.TotalSales.ToString());
        }

        public BillModel LoadBill()
        {
            BillModel bill = new BillModel();

            if (File.Exists(billFile))
            {
                int amount;
                if (int.TryParse(File.ReadAllText(billFile), out amount))
                    bill.TotalAmount = amount;
            }

            if (File.Exists(salesFile))
            {
                int sales;
                if (int.TryParse(File.ReadAllText(salesFile), out sales))
                    bill.TotalSales = sales;
            }

            return bill;
        }
    }
}
