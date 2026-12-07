namespace JOJO_Coffee_Management_System.Bill
{
    public class BillModel
    {
        public int TotalAmount;
        public int TotalSales;

        public float CalculateDiscount()
        {
            return TotalAmount * 0.10f;
        }

        public float GetFinalBill()
        {
            return TotalAmount - CalculateDiscount();
        }
    }
}
