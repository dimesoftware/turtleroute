using System;

namespace TurtleRoute
{
    /// <summary>
    /// Thrown by a route planner when the provider answered, but found no road that connects the stops, e.g. when they are on different continents.
    /// </summary>
    public class RouteNotFoundException : InvalidOperationException
    {
        public RouteNotFoundException()
        {
        }

        public RouteNotFoundException(string message)
            : base(message)
        {
        }

        public RouteNotFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
