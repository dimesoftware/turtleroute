using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TurtleRoute.Tests
{
    [TestClass]
    public class GeoCoordinateTests
    {
        [TestMethod]
        public void Deserialize_SystemTextJson_ShouldKeepTheCoordinates()
        {
            GeoCoordinate coordinate = new(51.219501, -0.056);

            GeoCoordinate restored = JsonSerializer.Deserialize<GeoCoordinate>(JsonSerializer.Serialize(coordinate));

            Assert.AreEqual(coordinate, restored);
        }

        [TestMethod]
        public void Deserialize_CamelCase_ShouldKeepTheCoordinates()
        {
            GeoCoordinate restored = JsonSerializer.Deserialize<GeoCoordinate>("""{"latitude":51.5,"longitude":-0.05}""", JsonSerializerOptions.Web);

            Assert.AreEqual(new GeoCoordinate(51.5, -0.05), restored);
        }

        [TestMethod]
        public void Deserialize_Route_ShouldKeepTheLegWaypoints()
        {
            Route route = new() { Distance = 754229, Duration = 31286 };
            route.Legs.Add(new Leg { Distance = 8319, Duration = 1017, Waypoints = new List<GeoCoordinate> { new(51.5362345, -0.0139367), new(51.5045, -0.056) } });

            Route restored = JsonSerializer.Deserialize<Route>(JsonSerializer.Serialize(route));

            CollectionAssert.AreEqual(route.Legs[0].Waypoints.ToList(), restored.Legs[0].Waypoints.ToList());
        }
    }
}
