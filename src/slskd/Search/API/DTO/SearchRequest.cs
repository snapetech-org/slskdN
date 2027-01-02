// <copyright file="SearchRequest.cs" company="slskd Team">
//     Copyright (c) slskd Team. All rights reserved.
//
//     This program is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Affero General Public License as published
//     by the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//
//     This program is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Affero General Public License for more details.
//
//     You should have received a copy of the GNU Affero General Public License
//     along with this program.  If not, see https://www.gnu.org/licenses/.
// </copyright>

// <copyright file="SearchRequest.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Search.API
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Soulseek;

    /// <summary>
    ///     A search request.
    /// </summary>
    public class SearchRequest : IValidatableObject
    {
        private static readonly HashSet<string> AllowedAcquisitionProfiles = new(StringComparer.OrdinalIgnoreCase)
        {
            "lossless-exact",
            "fast-good-enough",
            "album-complete",
            "rare-hunt",
            "conservative-network",
            "mesh-preferred",
            "metadata-strict",
        };

        /// <summary>
        ///     Gets or sets the unique search identifier.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        ///     Gets or sets the requested acquisition profile used by the Web UI to declare search intent.
        /// </summary>
        public string? AcquisitionProfile { get; set; }

        /// <summary>
        ///     Gets or sets the maximum number of file results to accept before the search is considered complete. (Default = 10,000).
        /// </summary>
        [Range(0, int.MaxValue)]
        public int? FileLimit { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether responses are to be filtered. (Default = true).
        /// </summary>
        public bool? FilterResponses { get; set; }

        /// <summary>
        ///     Gets or sets the maximum queue depth a peer may have in order for a response to be processed. (Default = 1000000).
        /// </summary>
        [Range(0, int.MaxValue)]
        public int? MaximumPeerQueueLength { get; set; }

        /// <summary>
        ///     Gets or sets the minimum upload speed a peer must have in order for a response to be processed. (Default = 0).
        /// </summary>
        [Range(0, int.MaxValue)]
        public int? MinimumPeerUploadSpeed { get; set; }

        /// <summary>
        ///     Gets or sets the minimum number of files a response must contain in order to be processed. (Default = 1).
        /// </summary>
        [Range(0, int.MaxValue)]
        public int? MinimumResponseFileCount { get; set; }

        /// <summary>
        ///     Gets or sets the maximum number of search results to accept before the search is considered complete. (Default = 100).
        /// </summary>
        [Range(0, int.MaxValue)]
        public int? ResponseLimit { get; set; }

        /// <summary>
        ///     Gets or sets the search text.
        /// </summary>
        public string SearchText { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the search providers for Scene ↔ Pod Bridging (e.g., ["pod"], ["scene"], or ["pod", "scene"]).
        ///     If null or empty, uses default behavior (Scene only unless feature flag enables bridging).
        /// </summary>
        public List<string>? Providers { get; set; }

        /// <summary>
        ///     Gets or sets the search timeout value used to determine when the search is complete. (Default = 15).
        /// </summary>
        /// <remarks>
        ///     The timeout duration is from the time of the last response. Values are interpreted as
        ///     seconds, except values of 1000 or more are interpreted as milliseconds for compatibility
        ///     with upstream slskd clients that send milliseconds (for example Lidarr/Tubifarry).
        /// </remarks>
        [Range(5, int.MaxValue)]
        public int? SearchTimeout { get; set; }

        /// <summary>
        ///     Maps to a new instance of <see cref="SearchOptions"/>.
        /// </summary>
        /// <param name="responseFilter"></param>
        /// <param name="fileFilter"></param>
        /// <param name="stateChanged"></param>
        /// <param name="responseReceived"></param>
        /// <returns></returns>
        public SearchOptions ToSearchOptions(
            Func<SearchResponse, bool>? responseFilter = null,
            Func<File, bool>? fileFilter = null,
            Action<(SearchStates PreviousState, Search Search)>? stateChanged = null,
            Action<(Search Search, SearchResponse Response)>? responseReceived = null)
        {
            var def = new SearchOptions();
            var profileDefaults = GetAcquisitionProfileDefaults();
            var searchTimeout = SearchTimeout ?? profileDefaults.SearchTimeoutSeconds;

            return new SearchOptions(
                // Upstream slskd clients (for example Tubifarry/Lidarr) send SearchTimeout in
                // milliseconds (30000 for 30s), while the slskdN API documents seconds.
                // Accept both: values >= 1000 are treated as milliseconds, smaller values as seconds.
                searchTimeout: searchTimeout.HasValue
                    ? (searchTimeout.Value >= 1000 ? searchTimeout.Value : searchTimeout.Value * 1000)
                    : def.SearchTimeout,
                responseLimit: ResponseLimit ?? profileDefaults.ResponseLimit ?? def.ResponseLimit,
                fileLimit: FileLimit ?? profileDefaults.FileLimit ?? def.FileLimit,
                filterResponses: FilterResponses ?? def.FilterResponses,
                minimumResponseFileCount: MinimumResponseFileCount ?? profileDefaults.MinimumResponseFileCount ?? def.MinimumResponseFileCount,
                maximumPeerQueueLength: MaximumPeerQueueLength ?? profileDefaults.MaximumPeerQueueLength ?? def.MaximumPeerQueueLength,
                minimumPeerUploadSpeed: MinimumPeerUploadSpeed ?? def.MinimumPeerUploadSpeed,
                responseFilter: responseFilter,
                fileFilter: fileFilter,
                responseReceived: responseReceived,
                stateChanged: stateChanged);
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // todo: adjust this when additional search inputs are made available
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                yield return new ValidationResult("The field SearchText can not be null, empty, or consist of only whitespace", [nameof(SearchText)]);
            }

            if (!string.IsNullOrWhiteSpace(AcquisitionProfile) && !AllowedAcquisitionProfiles.Contains(AcquisitionProfile))
            {
                yield return new ValidationResult("The field AcquisitionProfile must be a known acquisition profile", [nameof(AcquisitionProfile)]);
            }
        }

        private (int? SearchTimeoutSeconds, int? ResponseLimit, int? FileLimit, int? MinimumResponseFileCount, int? MaximumPeerQueueLength) GetAcquisitionProfileDefaults()
        {
            return AcquisitionProfile?.ToLowerInvariant() switch
            {
                "fast-good-enough" => (8, 50, 5_000, null, 250),
                "album-complete" => (20, 150, 15_000, 4, null),
                "rare-hunt" => (30, 250, 25_000, null, null),
                "conservative-network" => (10, 50, 5_000, null, 100),
                "metadata-strict" => (15, 100, null, 1, null),
                _ => (null, null, null, null, null),
            };
        }
    }
}
