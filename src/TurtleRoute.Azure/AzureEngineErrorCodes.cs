namespace TurtleRoute.Azure
{
    /// <summary>
    /// Azure Maps routing engine codes, which the service puts in the error message of a 400 response.
    /// </summary>
    internal static class AzureEngineErrorCodes
    {
        /// <summary>
        /// No road connects the stops, e.g. because they are on different continents.
        /// </summary>
        public const string NoRouteFound = "NO_ROUTE_FOUND";

        /// <summary>
        /// A stop is too far from any road, e.g. at sea.
        /// </summary>
        public const string MapMatchingFailure = "MAP_MATCHING_FAILURE";
    }
}
