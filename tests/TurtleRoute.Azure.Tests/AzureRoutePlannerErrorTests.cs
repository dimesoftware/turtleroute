using Azure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TurtleRoute.Azure.Tests
{
    [TestClass]
    public class AzureRoutePlannerErrorTests
    {
        [TestMethod]
        [DataRow(400, "Engine error while executing route request: NO_ROUTE_FOUND: Origin and destination have different ProductId's.", true)]
        [DataRow(400, "Engine error while executing route request: MAP_MATCHING_FAILURE: Destination (45, -30)", true)]
        [DataRow(400, "Invalid route points.", false)]
        [DataRow(401, "NO_ROUTE_FOUND", false)]
        [DataRow(500, "Engine error while executing route request: NO_ROUTE_FOUND", false)]
        public void IsNoRouteFound_ShouldOnlyMatchUnroutableStops(int status, string message, bool expected)
            => Assert.AreEqual(expected, AzureRoutePlanner.IsNoRouteFound(new RequestFailedException(status, message)));

        [TestMethod]
        public void IsNoRouteFound_ShouldIgnoreTheCodeInTheEchoedContent()
            => Assert.IsFalse(AzureRoutePlanner.IsNoRouteFound(new RequestFailedException(400, "Service request failed.\nStatus: 400 (Bad Request)\n\nContent:\n{\"note\":\"NO_ROUTE_FOUND\"}")));

        [TestMethod]
        [DataRow("a\r\nb", "a")]
        [DataRow("a\nb", "a")]
        [DataRow("a", "a")]
        public void FirstLine_ShouldKeepTheServiceMessage(string message, string expected)
            => Assert.AreEqual(expected, AzureRoutePlanner.FirstLine(message));
    }
}
