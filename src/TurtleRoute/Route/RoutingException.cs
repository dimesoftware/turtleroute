using System;
using System.Collections.Generic;
using System.Linq;

namespace TurtleRoute
{
    /// <summary>
    /// Thrown when every layer of a <see cref="RoutePlannerPipeline"/> or <see cref="RouteMatrixPipeline"/> failed.
    /// </summary>
    public class RoutingException : AggregateException
    {
        public RoutingException(string message, IEnumerable<Exception> innerExceptions)
            : base(message, innerExceptions)
        {
        }

        /// <summary>
        /// True when the layers that answered all found no road between the stops, so the stops are the problem rather than a provider.
        /// A layer that does not support the request (<see cref="NotSupportedException"/>) did not answer; any other failure makes this false.
        /// Always false for a route matrix, whose providers return zero for unroutable pairs.
        /// </summary>
        public bool IsRouteNotFound => InnerExceptions.Any(IsNoRoute) && InnerExceptions.All(ex => IsNoRoute(ex) || ex is NotSupportedException);

        private static bool IsNoRoute(Exception ex) => ex is RouteNotFoundException or RoutingException { IsRouteNotFound: true };
    }
}
