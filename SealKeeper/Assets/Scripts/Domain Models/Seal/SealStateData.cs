
using System;

public class SealStateData
{
    
    public int SealId { get; set; }
    public string State { get; set; }
    public DateTime LastUpdated { get; set; }
    public SealStateData(int sealId, string state, DateTime lastUpdated)
    {
        SealId = sealId;
        State = state;
        LastUpdated = lastUpdated;
    }
}