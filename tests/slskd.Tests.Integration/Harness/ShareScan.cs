// <copyright file="ShareScan.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Integration.Harness;

using System.Net;

internal static class ShareScan
{
    // Full instances start indexing during startup. A conflict means that
    // our request was rejected, so require a separate accepted scan.
    public static async Task<HttpStatusCode> RequestAsync(HttpClient client)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        while (true)
        {
            using var response = await client.PutAsync("/api/v0/shares", null, deadline.Token);
            if (response.StatusCode != HttpStatusCode.Conflict)
            {
                response.EnsureSuccessStatusCode();
                return response.StatusCode;
            }

            await Task.Delay(250, deadline.Token);
        }
    }
}
