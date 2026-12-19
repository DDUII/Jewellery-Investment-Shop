using System.ComponentModel.DataAnnotations;

namespace Assignment.Models
{
    public class TelemetryData
    {
        public int Id { get; set; } 
        public DateTime TimeStamp{ get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double LightLevel { get; set; }
        public bool MotionDetected { get; set; }
        public string DoorStatus { get; set; }
        public string Resolved { get; set; } = "Yes";

    }

}
