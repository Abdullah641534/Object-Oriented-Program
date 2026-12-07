using System;
using System.Collections.Generic;
using System.Text;

namespace JOJO_Coffee.Bill
{
    class BillModel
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
