// <copyright file="StartupOpenApiExporter.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>

namespace slskd.Bootstrap;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Swagger;

/// <summary>
///     Writes the configured API version documents to disk without starting the application host.
/// </summary>
public static class StartupOpenApiExporter
{
    /// <summary>
    ///     Generates one OpenAPI JSON file for each API version exposed by Swagger.
    /// </summary>
    /// <param name="services">The configured application services.</param>
    /// <param name="outputDirectory">The directory where documents are written.</param>
    /// <returns>A map of API version group names to generated file paths.</returns>
    public static IReadOnlyDictionary<string, string> Generate(IServiceProvider services, string outputDirectory)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);

        var apiVersions = services.GetRequiredService<IApiVersionDescriptionProvider>()
            .ApiVersionDescriptions
            .ToArray();
        var swaggerProvider = services.GetRequiredService<ISwaggerProvider>();
        var fullOutputDirectory = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(fullOutputDirectory);

        var documents = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var apiVersion in apiVersions)
        {
            var fileName = $"{apiVersion.GroupName}.json";
            if (!string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"API version group '{apiVersion.GroupName}' cannot be used as an output file name.");
            }

            var document = swaggerProvider.GetSwagger(apiVersion.GroupName);
            var outputPath = Path.Combine(fullOutputDirectory, fileName);
            using var writer = new StreamWriter(outputPath, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            var jsonWriter = new OpenApiJsonWriter(writer);
            document.SerializeAsV3(jsonWriter);
            writer.Flush();

            documents.Add(apiVersion.GroupName, outputPath);
        }

        if (documents.Count == 0)
        {
            throw new InvalidOperationException("No API versions were available for OpenAPI generation.");
        }

        return documents;
    }
}
