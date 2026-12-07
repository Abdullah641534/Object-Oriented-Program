using System;

namespace JOJO_Coffee_Management_System.Bill
{
    public class BillUI
    {
        private BillService _service;

        public BillUI(BillService service)
        {
            _service = service;
        }

        public void ShowBill()
        {
            Console.WriteLine("\nCurrent Total Bill: " + _service.CurrentBill.TotalAmount);
        }

        public void ShowDiscount()
        {
            float discount = _service.CurrentBill.CalculateDiscount();
            float finalBill = _service.CurrentBill.GetFinalBill();

            Console.WriteLine("\nOriginal Bill: " + _service.CurrentBill.TotalAmount);
            Console.WriteLine("10% Discount: " + discount);
            Console.WriteLine("Final Bill: " + finalBill);
        }

        public void ShowTotalSales()
        {
            Console.WriteLine("\nOverall Total Sales: " + _service.CurrentBill.TotalSales);
        }
    }
}
