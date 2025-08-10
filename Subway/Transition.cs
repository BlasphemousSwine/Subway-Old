namespace Subway;

class Transition
{
    public required string StartStation { get; set; }
    public required DateTime StartTime { get; set; }
    public required string EndStation { get; set; }
    public required DateTime EndTime { get; set; }
    public required string Route { get; set; }
    public string? StartStationName { get; set; }
    public string? EndStationName { get; set; }
    public string? tripID { get; set; }
    //public List<string> PassedStations { get; } = [];

    public override string ToString() => $"{StartTime}: {StartStation} - {EndTime}: {EndStation}";
}
