using System;
using UnityEngine;

namespace AdvancedVehicleOptionsUID
{
    /// <summary>
    /// "Realistic values" (1.10.0): built-in driving values per category and vehicle type, written once on request (save
    /// slot window) - afterwards they can be changed as usual; "Default Values" / "Reset All" still restore the game's
    /// values. Source and derivation: docs/REALISTIC-VALUES-1.10.0.md, overview 2.0 (game units: speed x 6.25 = km/h,
    /// acceleration/braking x 3.014 = m/s²). Only maxSpeed, acceleration, braking and turning; capacity, colours,
    /// spawning etc. stay. NaN = field is not set (game value stays).
    /// </summary>
    internal static class RealisticValues
    {
        private struct Rule
        {
            internal float Speed;
            internal float Acceleration;
            internal float Braking;
            internal float Turning;

            internal Rule(float speed, float acceleration, float braking, float turning)
            {
                Speed = speed;
                Acceleration = acceleration;
                Braking = braking;
                Turning = turning;
            }
        }

        private const float N = float.NaN;

        // Two variants (measured 30.11.2026 in the same city, traffic info view): game values 81-83 % flow, full realistic
        // values ("difficulty: high") 71-73 %, road vehicles with speed and turning only 76-77 %. The normal variant
        // gives road vehicles (cars, buses, trucks, trolley buses) only the maximum speed - acceleration, braking and
        // turning stay the game's (braking distance, lane reservation and turning speed decide how long junctions are
        // blocked). Rail, ships and planes get the full values in both variants.
        private static readonly Rule Car = new Rule(28f, 0.8f, 1.5f, 0.15f);
        private static readonly Rule PoliceCar = new Rule(32f, 0.8f, 1.5f, N);
        private static readonly Rule Van = new Rule(22f, 0.6f, 1.3f, 0.15f);
        private static readonly Rule Hearse = new Rule(24f, 0.6f, 1.3f, 0.075f);
        private static readonly Rule Ambulance = new Rule(22f, 0.6f, 1.3f, N);
        private static readonly Rule Truck = new Rule(14.4f, 0.5f, 1.2f, 0.15f);
        private static readonly Rule HeavyTruck = new Rule(14.4f, 0.4f, 1.2f, 0.15f);
        private static readonly Rule Tractor = new Rule(9.6f, 0.4f, 1.2f, 0.15f);
        private static readonly Rule FireTruck = new Rule(16f, 0.4f, 1.2f, N);
        private static readonly Rule CityBus = new Rule(13f, 0.5f, 1.0f, 0.12f);
        private static readonly Rule Coach = new Rule(16f, 0.4f, 1.0f, 0.12f);
        private static readonly Rule TrolleyBus = new Rule(11.2f, 0.5f, 1.0f, 0.12f);
        private static readonly Rule Metro = new Rule(14.4f, 0.4f, 0.5f, N);
        private static readonly Rule Tram = new Rule(11.2f, 0.4f, 0.6f, N);
        private static readonly Rule Monorail = new Rule(12.8f, 0.33f, 0.4f, N);
        private static readonly Rule PassengerTrain = new Rule(N, 0.4f, 0.5f, N);
        private static readonly Rule CargoTrain = new Rule(16f, 0.2f, 0.4f, N);
        private static readonly Rule CableCar = new Rule(3.5f, N, N, N);
        private static readonly Rule Ship = new Rule(8f, 0.2f, 0.3f, N);
        private static readonly Rule Ferry = new Rule(N, 0.4f, 0.6f, N);
        private static readonly Rule Airliner = new Rule(56f, 1.0f, 1.0f, N);
        private static readonly Rule SmallPlane = new Rule(32f, 0.6f, N, N);
        private static readonly Rule Helicopter = new Rule(40f, N, N, N);
        private static readonly Rule Blimp = new Rule(12f, N, N, N);

        /// <summary>
        /// Rule for a vehicle, or null (no preset: bicycles, race day, monuments, balloons, fishing boats, two-wheelers
        /// and other vehicle types in a category). Mixed categories are told apart by the vehicle type, so e.g. police
        /// helicopters do not get the values of police cars.
        /// </summary>
        private static Rule? GetRule(VehicleOptions options)
        {
            VehicleInfo prefab = options.prefab;
            if (prefab == null) return null;

            VehicleInfo.VehicleType type = prefab.m_vehicleType;
            if (type == VehicleInfo.VehicleType.Helicopter) return Helicopter;

            bool car = type == VehicleInfo.VehicleType.Car;

            switch (options.category)
            {
                case VehicleOptions.Category.Citizen:
                case VehicleOptions.Category.TransportTaxi:
                    // Scooters and personal transporters are cars of the game too (negative lean = two-wheeler)
                    return car && prefab.m_leanMultiplier >= 0f ? Car : (Rule?)null;
                case VehicleOptions.Category.Police: return car ? PoliceCar : (Rule?)null;
                case VehicleOptions.Category.BankService:
                case VehicleOptions.Category.Prison: return car ? Van : (Rule?)null;
                case VehicleOptions.Category.Deathcare: return car ? Hearse : (Rule?)null;
                case VehicleOptions.Category.Healthcare: return car ? Ambulance : (Rule?)null;
                case VehicleOptions.Category.Ore:
                case VehicleOptions.Category.Oil:
                case VehicleOptions.Category.IndustryPlayer:
                case VehicleOptions.Category.WasteTransfer:
                case VehicleOptions.Category.IndustryGeneric:
                case VehicleOptions.Category.PostalService:
                case VehicleOptions.Category.Maintenance:
                case VehicleOptions.Category.Fishing: return car ? Truck : (Rule?)null;   // fishing boats: no preset
                case VehicleOptions.Category.Garbage:
                case VehicleOptions.Category.Forestry: return car ? HeavyTruck : (Rule?)null;
                case VehicleOptions.Category.Farming: return car ? Tractor : (Rule?)null;
                case VehicleOptions.Category.FireSafety:
                case VehicleOptions.Category.Disaster: return car ? FireTruck : (Rule?)null;
                case VehicleOptions.Category.TransportBus:
                case VehicleOptions.Category.TransportTours: return car ? CityBus : (Rule?)null;   // tour balloons: none
                case VehicleOptions.Category.TransportIntercityBus: return car ? Coach : (Rule?)null;
                case VehicleOptions.Category.TransportTrolleyBus: return TrolleyBus;
                case VehicleOptions.Category.TransportMetro: return Metro;
                case VehicleOptions.Category.TransportTram: return Tram;
                case VehicleOptions.Category.TransportMonorail: return Monorail;
                case VehicleOptions.Category.TransportTrain: return PassengerTrain;
                case VehicleOptions.Category.CargoTrain: return CargoTrain;
                case VehicleOptions.Category.TransportCableCar: return CableCar;
                case VehicleOptions.Category.CargoShip:
                case VehicleOptions.Category.TransportShip: return Ship;
                case VehicleOptions.Category.CargoFerry:
                case VehicleOptions.Category.TransportFerry: return Ferry;
                case VehicleOptions.Category.CargoPlane:
                case VehicleOptions.Category.TransportPlane: return Airliner;
                case VehicleOptions.Category.LocalAirTraffic: return type == VehicleInfo.VehicleType.Plane ? SmallPlane : (Rule?)null;
                case VehicleOptions.Category.TransportBlimp: return Blimp;
                default: return null;
            }
        }

        /// <summary>
        /// Writes the values to all vehicles (and trailers) of all categories, or of one category only. Braking is
        /// never lower than acceleration (the game would use the acceleration then anyway). Returns the number of
        /// vehicles changed.
        /// </summary>
        internal static int Apply(VehicleOptions[] options, VehicleOptions.Category? onlyCategory, bool hard)
        {
            if (options == null) return 0;

            int changed = 0;
            foreach (VehicleOptions vehicle in options)
            {
                if (vehicle == null || vehicle.prefab == null) continue;
                if (onlyCategory.HasValue && vehicle.category != onlyCategory.Value) continue;

                Rule? found = GetRule(vehicle);
                if (!found.HasValue) continue;
                Rule rule = found.Value;

                VehicleInfo.VehicleType type = vehicle.prefab.m_vehicleType;
                bool road = type == VehicleInfo.VehicleType.Car || type == VehicleInfo.VehicleType.Trolleybus;
                if (road && !hard)
                {
                    // Only the speed - acceleration, braking and turning back to the game's values, so switching from
                    // "difficulty: high" needs no Reset first
                    rule = DefaultOptions.TryGetDrivingDefaults(vehicle.prefab, out float acceleration, out float braking, out float turning)
                        ? new Rule(rule.Speed, acceleration, braking, turning)
                        : new Rule(rule.Speed, N, N, N);
                }

                if (!float.IsNaN(rule.Speed))
                {
                    // Workshop assets (name "<id>.<name>"): the preset speed is only an upper limit - a slow vintage
                    // car or tractor keeps its creator's speed, a too fast one is slowed down. Game vehicles get it.
                    float speed = rule.Speed;
                    if (vehicle.prefab.name.Contains(".") && DefaultOptions.TryGetDefaultMaxSpeed(vehicle.prefab, out float own) && own > 0f)
                    {
                        speed = Mathf.Min(speed, own);
                    }
                    vehicle.maxSpeed = speed;
                }
                if (!float.IsNaN(rule.Acceleration)) vehicle.acceleration = rule.Acceleration;
                if (!float.IsNaN(rule.Braking)) vehicle.braking = rule.Braking;
                if (!float.IsNaN(rule.Turning)) vehicle.turning = rule.Turning;

                if (vehicle.braking < vehicle.acceleration) vehicle.braking = vehicle.acceleration;
                changed++;
            }

            Logging.Message(hard ? "realistic values (difficulty high)" : "realistic values", " applied to ", changed.ToString(), " vehicles",
                onlyCategory.HasValue ? " of category " + onlyCategory.Value : string.Empty);
            return changed;
        }
    }
}
