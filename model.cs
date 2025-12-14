using System;

namespace NewtekERP.Models
{
    public class TestingScreenData
    {
        public int Id { get; set; }

        public int Points { get; set; }
        public int Quantity { get; set; }

        public decimal BDPercentage { get; set; }
        public decimal PriVolPercentage { get; set; }
        public decimal ExcitationPercentage { get; set; }
        public decimal RatioErrorPercentage { get; set; }
        public decimal PhaseErrorMin { get; set; }

        public string ClassName { get; set; }   // ✅ FIX
        public string GridStatus { get; set; }

        public TestingScreenData()
        {
            GridStatus = "Active";
        }
    }

    public class ClassMaster
    {
        public int Id { get; set; }
        public string ClassName { get; set; }
    }
}
