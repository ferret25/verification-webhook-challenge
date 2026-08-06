namespace VerificationChallenge.Data;

public class VerificationRequest
{
    public string Status { get; set; } = "pending";
    public long LastEventTimestamp { get; set; } = 0;
}

// Seed data — feel free to add fields or restructure if it helps your solution.
public static class Verifications
{
    public static readonly Dictionary<string, VerificationRequest> Requests = new()
    {
        ["req-1"] = new VerificationRequest { Status = "pending", LastEventTimestamp = 0 },
        ["req-2"] = new VerificationRequest { Status = "pending", LastEventTimestamp = 0 },
        ["req-3"] = new VerificationRequest { Status = "approved", LastEventTimestamp = 1000 },
        ["req-4"] = new VerificationRequest { Status = "pending", LastEventTimestamp = 0 },
        ["req-5"] = new VerificationRequest { Status = "pending", LastEventTimestamp = 0 },
    };
}
