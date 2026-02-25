namespace TransmarTask.Models
{
    public class ALAssLineWStationAllocation
    {
        public int ALAssLineWStationAllocationID { get; set; }

        public int ALAssLineID { get; set; }
        public ALAssLine? ALAssLine { get; set; }

        public int ALWStationID { get; set; }
        public ALWStation? ALWStation { get; set; }

        public int Sort { get; set; }
    }
}
