using System;

namespace SingletonLib
{
    public class CostRecord
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Materials { get; set; }
        public decimal Labor { get; set; }
        public decimal OverheadPercent { get; set; }
        public DateTime CreatedAt { get; set; }

        public decimal Overhead
        {
            get { return Labor * OverheadPercent / 100m; }
        }

        public decimal TotalCost
        {
            get { return Materials + Labor + Overhead; }
        }

        public decimal UnitCost
        {
            get { return Quantity > 0 ? Math.Round(TotalCost / Quantity, 2) : 0m; }
        }
    }
}