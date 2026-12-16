namespace TurtleRoute.Here
{
    /// <summary>
    /// HERE Routing API v8 notice codes that mean no road connects the stops.
    /// </summary>
    internal static class HereNoticeCodes
    {
        public const string NoRouteFound = "noRouteFound";

        public const string CouldNotMatchOrigin = "couldNotMatchOrigin";

        public const string CouldNotMatchDestination = "couldNotMatchDestination";
    }
}
