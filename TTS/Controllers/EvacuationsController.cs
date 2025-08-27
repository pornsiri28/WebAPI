using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using TTS.Models;

namespace TTS.Controllers
{
    [ApiController]
    [Route("api")]
    public class EvacuationsController : ControllerBase
	{
        private static class EvacuationData
        {
            public static List<Zone> Zones { get; } = new List<Zone>();
            public static List<Vehicle> Vehicles { get; } = new List<Vehicle>();
            public static List<EvacuationPlan> EvacuationPlan { get; } = new List<EvacuationPlan>();
            public static List<EvacuationStatus> EvacuationStatus { get; } = new List<EvacuationStatus>();
        }

        private readonly ILogger<EvacuationsController> _logger;

		public EvacuationsController(ILogger<EvacuationsController> logger)
		{
			_logger = logger;
        }

        [HttpPost("evacuation-zones")]
        public IActionResult AddZone([FromBody] Zone zone)
        {
            
            zone.ZoneId = EvacuationData.Zones.Count > 0 ? EvacuationData.Zones.Max(z => z.ZoneId) + 1 : 1;
            EvacuationData.Zones.Add(zone);
            return Ok(EvacuationData.Zones);
        }

        [HttpPost("vehicles")]
        public IActionResult AddVehicle([FromBody] Vehicle vehicle)
        {
            vehicle.VehicleId = EvacuationData.Vehicles.Count > 0 ? EvacuationData.Vehicles.Max(v => v.VehicleId) + 1 : 1;
            EvacuationData.Vehicles.Add(vehicle);
            return Ok(EvacuationData.Vehicles);
        }

        [HttpPost("evacuations/plan")]
        public IActionResult EvacuationPlanVehiclesAndZones()
        {
            List<int> VehicleUsed = new List<int>();

            var ZoneList = EvacuationData.Zones.OrderByDescending(z => z.UrgencyLevel).ToList();
            EvacuationData.EvacuationPlan.Clear();
            foreach (var z in ZoneList)
            {
                var VehiclesList = EvacuationData.Vehicles.Where(a => !VehicleUsed.Contains(a.VehicleId)).OrderByDescending(v => v.Capacity);
                int peopleEvacuated = 0;

                foreach (var v in VehiclesList)
                {
                    
                    int peopleLeft = z.NumberOfPeople - peopleEvacuated;
                    if (peopleLeft == 0)
                        break;

                    double distance = CalculateDistance(z.Latitude, z.Longitude, v.Latitude, v.Longitude);
                    double eta = v.Speed > 0 ? distance / v.Speed : 0;

                    int peopleEscape = Math.Min(v.Capacity, peopleLeft);
                    peopleEvacuated += peopleEscape;
                    
                    EvacuationData.EvacuationPlan.Add(new EvacuationPlan
                    {
                        PlanId = EvacuationData.EvacuationPlan.Count > 0 ? EvacuationData.EvacuationPlan.Max(e => e.PlanId) + 1 : 1,
                        ZoneId = z.ZoneId,
                        ZoneName = z.ZoneName,
                        VehicleId = v.VehicleId,
                        VehicleCapacity = v.Capacity,
                        ETA = eta,
                        PeopleAlive = peopleLeft,
                        PeopleEvacuated = peopleEscape,
                        PeopleRemaining = peopleLeft - peopleEscape
                    });

                    VehicleUsed.Add(v.VehicleId);
                    
                }
            }
            return Ok(EvacuationData.EvacuationPlan);
        }
            
        private double CalculateDistance(double zoneLat, double zoneLong, double vLat, double vLong)
        {
            double R = 6371;
            double dLat = (vLat - zoneLat) * Math.PI / 180;
            double dLon = (vLong - zoneLong) * Math.PI / 180;
            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(zoneLat * Math.PI / 180) * Math.Cos(vLat * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        [HttpGet("evacuations/status")]
        public IActionResult GetEvacuationStatus()
        {
            EvacuationData.EvacuationStatus.Clear();
            var ZoneList = EvacuationData.Zones.ToList().OrderBy(v => v.ZoneId);
            foreach (var z in ZoneList)
            {
                var EvacuationPlanList = EvacuationData.EvacuationPlan.Where(p => p.ZoneId == z.ZoneId).OrderBy(v => v.ZoneId);

                EvacuationData.EvacuationStatus.Add(new EvacuationStatus
                {
                    ZoneId = z.ZoneId,
                    ZoneName = z.ZoneName,
                    TotalEvacuated = EvacuationPlanList.Sum(z => z.PeopleEvacuated),
                    PeopleRemaining = z.NumberOfPeople - EvacuationPlanList.Sum(z => z.PeopleEvacuated),
                    LastVehicleUsed = EvacuationPlanList.LastOrDefault().VehicleId
                });
            }
            return Ok(EvacuationData.EvacuationStatus);
        }

        [HttpPut("evacuations/update")]
        public IActionResult UpdateEvacuationStatus([FromBody] EvacuationPlanReq req)
        {
            var plan = EvacuationData.EvacuationPlan.FirstOrDefault(z => z.PlanId == req.PlanId);
            if (plan != null)
            {
                plan.VehicleId = req.VehicleId > 0 ? req.VehicleId : plan.VehicleId;
                plan.VehicleCapacity = EvacuationData.Vehicles.FirstOrDefault(v => v.VehicleId == plan.VehicleId).Capacity;
                plan.PeopleEvacuated = req.PeopleEvacuated > 0 ? req.PeopleEvacuated : plan.PeopleEvacuated;
            }
            else
            {
                return NotFound($"EvacuationPlanID {req.PlanId} not found.");
            }

            EvacuationData.EvacuationStatus.Clear();
            var ZoneList = EvacuationData.Zones.ToList().OrderBy(v => v.ZoneId);
            foreach (var z in ZoneList)
            {
                var EvacuationPlanList = EvacuationData.EvacuationPlan.Where(p => p.ZoneId == z.ZoneId).OrderBy(v => v.ZoneId);

                EvacuationData.EvacuationStatus.Add(new EvacuationStatus
                {
                    ZoneId = z.ZoneId,
                    ZoneName = z.ZoneName,
                    TotalEvacuated = EvacuationPlanList.Sum(z => z.PeopleEvacuated),
                    PeopleRemaining = z.NumberOfPeople - EvacuationPlanList.Sum(z => z.PeopleEvacuated),
                    LastVehicleUsed = EvacuationPlanList.LastOrDefault().VehicleId
                });
            }
            return Ok(EvacuationData.EvacuationStatus);
        }

        [HttpDelete("evacuations/clear")]
        public IActionResult ClearEvacuationPlans()
        {
            
            EvacuationData.Zones.Clear();
            EvacuationData.Vehicles.Clear();
            EvacuationData.EvacuationPlan.Clear();
            EvacuationData.EvacuationStatus.Clear();

            return Ok(new { message = "All Evacuation Plans Cleared." });
        }

    }
}
