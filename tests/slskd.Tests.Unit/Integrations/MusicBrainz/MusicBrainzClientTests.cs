// <copyright file="MusicBrainzClientTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Integrations.MusicBrainz;

using System.Net;
using System.Net.Http;
using Microsoft.Extensions.Logging;
using Moq;
using slskd.Integrations.MusicBrainz;
using slskd.Tests.Unit;
using Xunit;

public sealed class MusicBrainzClientTests
{
    [Theory]
    [InlineData("1", 1)]
    [InlineData("\"1\"", 1)]
    [InlineData("\"1.2\"", 2)]
    public async Task GetReleaseAsync_DeserializesNumericAndStringTrackPositions(string position, int expectedPosition)
    {
        var handler = new CapturingHttpMessageHandler(
            $$"""
            {
              "id": "release-1",
              "title": "Album",
              "artist-credit": [ { "name": "Artist", "artist": { "id": "artist-1" } } ],
              "label-info": [ { "label": { "name": "Label" } } ],
              "media": [
                {
                  "tracks": [
                    {
                      "position": {{position}},
                      "title": "Song",
                      "recording": {
                        "id": "recording-1",
                        "title": "Song",
                        "artist-credit": [ { "name": "Artist", "artist": { "id": "artist-1" } } ]
                      }
                    }
                  ]
                }
              ]
            }
            """);
        var (client, httpClient) = CreateClient(handler);
        using var _ = httpClient;

        var album = await client.GetReleaseAsync("release-1");

        Assert.NotNull(album);
        Assert.Equal("Artist", album.Artist);
        Assert.Equal("artist-1", album.MusicBrainzArtistId);
        Assert.Equal("Label", album.Metadata?.Label);
        var track = Assert.Single(album.Tracks);
        Assert.Equal("Artist", track.Artist);
        Assert.Equal(expectedPosition, track.Position);
        Assert.Equal("Song", track.Title);
    }

    [Fact]
    public async Task ReleaseTrackCreditTakesPrecedenceOverRecordingCredit()
    {
        var handler = new CapturingHttpMessageHandler(
            """
            {"id":"release-1","media":[{"tracks":[{
              "artist-credit":[{"name":"Local","joinphrase":" & "},{"name":"Guest"}],
              "recording":{"id":"recording-1","title":"Song","artist-credit":[{"name":"Other"}]}
            }]}]}
            """);
        var (client, httpClient) = CreateClient(handler);
        using var _ = httpClient;
        var album = await client.GetReleaseAsync("release-1");
        Assert.Equal("Local & Guest", Assert.Single(album!.Tracks).Artist);
    }

    [Fact]
    public async Task SearchRecordingsAsync_TrimsQueryAndDeduplicatesResults()
    {
        var handler = new CapturingHttpMessageHandler(
            """
            {
              "recordings": [
                { "id": " rec-1 ", "title": " Song ", "artist-credit": [ { "name": "" }, { "name": " Artist " } ] },
                { "id": "rec-1", "title": "Song", "artist-credit": [ { "name": "Artist" } ] }
              ]
            }
            """);
        var (client, httpClient) = CreateClient(handler);
        using var _ = httpClient;

        var results = await client.SearchRecordingsAsync("  query text  ", 10);

        var result = Assert.Single(results);
        Assert.Equal("rec-1", result.RecordingId);
        Assert.Equal("Song", result.Title);
        Assert.Equal("Artist", result.Artist);
        Assert.Contains("query", handler.LastRequestUri, StringComparison.Ordinal);
        Assert.DoesNotContain("  ", handler.LastRequestUri, StringComparison.Ordinal);
    }

    private static (MusicBrainzClient Client, HttpClient HttpClient) CreateClient(HttpMessageHandler handler)
    {
        var options = new slskd.Options
        {
            Integration = new slskd.Options.IntegrationOptions
            {
                MusicBrainz = new slskd.Options.IntegrationOptions.MusicBrainzOptions
                {
                    BaseUrl = "https://musicbrainz.example.test/ws/2",
                    TimeoutSeconds = 5,
                    RetryAttempts = 1,
                    UserAgent = "slskdn-test/1.0",
                },
            },
        };

        var httpClient = new HttpClient(handler);
        return (new MusicBrainzClient(
            new TestHttpClientFactory(httpClient),
            new TestOptionsMonitor<slskd.Options>(options),
            Mock.Of<ILogger<MusicBrainzClient>>()), httpClient);
    }

    private sealed class CapturingHttpMessageHandler : HttpMessageHandler
    {
        private readonly string _json;

        public CapturingHttpMessageHandler(string json)
        {
            _json = json;
        }

        public string LastRequestUri { get; private set; } = string.Empty;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequestUri = request.RequestUri?.ToString() ?? string.Empty;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_json),
            });
        }
    }

    private sealed class TestHttpClientFactory : IHttpClientFactory
    {
        private readonly HttpClient _client;

        public TestHttpClientFactory(HttpClient client)
        {
            _client = client;
        }

        public HttpClient CreateClient(string name)
        {
            return _client;
        }
    }
}
