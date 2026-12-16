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
        /// True when every layer answered that no road connects the stops, so the request cannot succeed with other providers or a retry.
        /// </summary>
        public bool IsRouteNotFound => InnerExceptions.Count > 0 && InnerExceptions.All(ex => ex is RouteNotFoundException);
    }
}
