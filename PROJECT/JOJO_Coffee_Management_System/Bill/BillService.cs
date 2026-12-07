using System;

namespace JOJO_Coffee_Management_System.Bill
{
    public class BillService
    {
        private BillRepo _repo;
        public BillModel CurrentBill;

        public event EventHandler BillUpdated;

        public BillService(BillRepo repo)
        {
            _repo = repo;
            CurrentBill = _repo.LoadBill();
        }

        public void AddToBill(int price, int quantity)
        {
            if (price <= 0 || quantity <= 0)
                return;

            CurrentBill.TotalAmount += price * quantity;
            SaveAndNotify();
        }

        public void ClearBill()
        {
            CurrentBill.TotalSales += CurrentBill.TotalAmount;
            CurrentBill.TotalAmount = 0;
            SaveAndNotify();
        }

        private void SaveAndNotify()
        {
            _repo.SaveBill(CurrentBill);
            if (BillUpdated != null)
                BillUpdated(this, EventArgs.Empty);
        }
    }
}
