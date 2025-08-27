using System.Collections.Generic;
namespace TTS.Models
{
    public class Zone
    {
        public int ZoneId { get; set; }
        public string ZoneName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int NumberOfPeople { get; set; }
        public int UrgencyLevel { get; set; }
    }

    public class Vehicle
    {
        public int VehicleId { get; set; }
        public int Capacity { get; set; }
        public string Type { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Speed { get; set; }
    }

    public class EvacuationPlan
    {
        public int PlanId { get; set; }
        public int ZoneId { get; set; }
        public string ZoneName { get; set; }
        public int VehicleId { get; set; }
        public int VehicleCapacity { get; set; }
        public double ETA { get; set; } 
        public int PeopleAlive { get; set; }
        public int PeopleEvacuated { get; set; }
        public int PeopleRemaining { get; set; }
    }

    public class EvacuationStatus
    {
        public int ZoneId { get; set; }
        public string ZoneName { get; set; }
        public int TotalEvacuated { get; set; }
        public int PeopleRemaining { get; set; }
        public int LastVehicleUsed { get; set; }
    }
    
    public class EvacuationPlanReq
    {
        public int PlanId { get; set; }
        public int VehicleId { get; set; }
        public int PeopleEvacuated { get; set; }
    }
}