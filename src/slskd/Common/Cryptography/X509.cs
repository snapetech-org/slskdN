// <copyright file="X509.cs" company="slskd Team">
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

// <copyright file="X509.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Cryptography
{
    using System;
    using System.Security.Cryptography;
    using System.Security.Cryptography.X509Certificates;

    /// <summary>
    ///     X509 utility methods.
    /// </summary>
    public static class X509
    {
        /// <summary>
        ///     Generates an X509 certificate for the specified <paramref name="subject"/>.
        /// </summary>
        /// <param name="subject">The certificate subject.</param>
        /// <param name="password">The optional password for the certificate.</param>
        /// <param name="x509KeyStorageFlags">The optional key storage flags for the certificate.</param>
        /// <returns>The generated certificate.</returns>
        public static X509Certificate2 Generate(string subject, string? password = null, X509KeyStorageFlags x509KeyStorageFlags = X509KeyStorageFlags.MachineKeySet)
        {
            password ??= Guid.NewGuid().ToString();

            using ECDsa ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);

            var request = new CertificateRequest(
                new X500DistinguishedName($"CN={subject}"),
                ecdsa,
                HashAlgorithmName.SHA256);

            var certificate = request.CreateSelfSigned(
                new DateTimeOffset(DateTime.UtcNow.AddDays(-1)),
                new DateTimeOffset(DateTime.UtcNow.AddDays(36500)));

            return X509CertificateLoader.LoadPkcs12(
                certificate.Export(X509ContentType.Pkcs12, password),
                password,
                x509KeyStorageFlags,
                new Pkcs12LoaderLimits());
        }

        /// <summary>
        ///     Validates an X509 certificate given a PFX <paramref name="fileName"/> and optional <paramref name="password"/>.
        /// </summary>
        /// <param name="fileName">The path to the PFX certificate file to validate.</param>
        /// <param name="password">The optional password for the certificate.</param>
        /// <param name="result">The error message, if the certificate is invalid.</param>
        /// <returns>A value indicating whether the certificate is valid.</returns>
        public static bool TryValidate(string fileName, string? password, out string? result)
        {
            result = null;

            try
            {
                using var certificate = X509CertificateLoader.LoadPkcs12FromFile(fileName, password, X509KeyStorageFlags.DefaultKeySet, new Pkcs12LoaderLimits());
                return true;
            }
            catch (Exception)
            {
                result = "Invalid certificate";
                return false;
            }
        }
    }
}
