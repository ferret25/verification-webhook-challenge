using VerificationChallenge.Data;

namespace VerificationChallenge.Endpoints;

public record VerificationEvent(string EventId, string RequestId, string Status, long Timestamp);

public static class VerificationEndpoints
{
    public static void MapVerificationEndpoints(this WebApplication app)
    {
        // TODO: implement GET /verifications
        // Should list all verification requests and their current status.
        app.MapGet("/verifications", () =>
            Results.Json(new { error = "Not implemented" }, statusCode: 501));

        // TODO: implement POST /webhooks/verification-result
        // Body: { eventId, requestId, status, timestamp }
        // Applies the result to the given verification request's status.
        // The same eventId can be delivered more than once, and results for the same request
        // can arrive out of timestamp order. Decide what "successfully applied" vs.
        // "not applied" means, and pick the status codes / response bodies you think are
        // correct for each.
        app.MapPost("/webhooks/verification-result", (VerificationEvent evt) =>
            Results.Json(new { error = "Not implemented" }, statusCode: 501));

        // TODO: implement GET /webhooks
        // Should list all webhook deliveries received so far, in the order they were received.
        app.MapGet("/webhooks", () =>
            Results.Json(new { error = "Not implemented" }, statusCode: 501));
    }
}
