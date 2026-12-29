// <copyright file="ConfigureSwaggerOptions.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>

namespace slskd.Bootstrap;

using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
///     Adds an OpenAPI document for every API version exposed by the application.
/// </summary>
public sealed class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private const string ApiTitle = "slskdN API";
    private const string ApiDescription = "slskdN is an unofficial fork of slskd for the Soulseek community service network";

    private readonly IApiVersionDescriptionProvider _apiVersionDescriptionProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ConfigureSwaggerOptions"/> class.
    /// </summary>
    /// <param name="apiVersionDescriptionProvider">The API version descriptions used to build documents.</param>
    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider apiVersionDescriptionProvider)
    {
        _apiVersionDescriptionProvider = apiVersionDescriptionProvider;
    }

    /// <inheritdoc />
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in _apiVersionDescriptionProvider.ApiVersionDescriptions)
        {
            var versionDescription = description.IsDeprecated
                ? $"{ApiDescription} This API version is deprecated."
                : ApiDescription;

            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Version = description.GroupName,
                Title = ApiTitle,
                Description = versionDescription,
                Contact = new OpenApiContact
                {
                    Name = "slskdN on GitHub",
                    Url = new Uri("https://github.com/snapetech-org/slskdN"),
                },
                License = new OpenApiLicense
                {
                    Name = "AGPL-3.0 license",
                    Url = new Uri("https://github.com/snapetech-org/slskdN/blob/main/LICENSE"),
                },
            });
        }
    }
}
