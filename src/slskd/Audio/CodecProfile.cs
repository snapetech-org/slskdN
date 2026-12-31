// <copyright file="CodecProfile.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Audio
{
    using System;
    using System.IO;
    using System.Linq;
    using TagLib;

    /// <summary>
    /// Standardized codec profile for grouping variants.
    /// </summary>
    public class CodecProfile
    {
        public string Codec { get; set; } = string.Empty;
        public bool IsLossless { get; set; }
        public int SampleRateHz { get; set; }
        public int? BitDepth { get; set; }
        public int Channels { get; set; }

        /// <summary>
        /// Generate a canonical string key for this profile.
        /// </summary>
        public string ToKey()
        {
            if (IsLossless && BitDepth.HasValue)
            {
                return $"{Codec}-{BitDepth}bit-{SampleRateHz}Hz-{Channels}ch";
            }

            return $"{Codec}-lossy-{SampleRateHz}Hz-{Channels}ch";
        }

        /// <summary>
        /// Parse audio file and derive codec profile.
        /// </summary>
        public static CodecProfile FromFile(string filePath)
        {
            using var file = TagLib.File.Create(filePath);
            var props = file.Properties;

            return new CodecProfile
            {
                Codec = GetCodecName(props, Path.GetExtension(filePath)),
                IsLossless = IsLosslessCodec(props, Path.GetExtension(filePath)),
                SampleRateHz = props.AudioSampleRate,
                BitDepth = GetBitDepth(props),
                Channels = props.AudioChannels,
            };
        }

        /// <summary>
        /// Derive profile from an existing variant.
        /// </summary>
        public static CodecProfile FromVariant(AudioVariant variant)
        {
            if (variant == null)
            {
                throw new ArgumentNullException(nameof(variant));
            }

            return new CodecProfile
            {
                Codec = variant.Codec,
                IsLossless = IsLosslessCodec(variant.Codec),
                SampleRateHz = variant.SampleRateHz,
                BitDepth = variant.BitDepth,
                Channels = variant.Channels,
            };
        }

        internal static string BuildKey(AudioVariant variant)
        {
            if (variant == null)
            {
                throw new ArgumentNullException(nameof(variant));
            }

            Span<char> buffer = stackalloc char[256];
            return TryFormatKey(variant.Codec, variant.SampleRateHz, variant.BitDepth, variant.Channels, buffer, out var length)
                ? new string(buffer[..length])
                : BuildKey(variant.Codec, variant.SampleRateHz, variant.BitDepth, variant.Channels);
        }

        internal static bool MatchesKey(AudioVariant variant, string key)
        {
            if (variant == null)
            {
                throw new ArgumentNullException(nameof(variant));
            }

            return MatchesKey(
                variant.Codec,
                variant.SampleRateHz,
                variant.BitDepth,
                variant.Channels,
                key);
        }

        internal static bool MatchesKey(
            string codec,
            int sampleRateHz,
            int? bitDepth,
            int channels,
            string key)
        {
            Span<char> buffer = stackalloc char[256];
            return TryFormatKey(codec, sampleRateHz, bitDepth, channels, buffer, out var charsWritten)
                ? buffer[..charsWritten].SequenceEqual(key)
                : string.Equals(BuildKey(codec, sampleRateHz, bitDepth, channels), key, StringComparison.Ordinal);
        }

        private static bool TryFormatKey(
            string codec, int sampleRateHz, int? bitDepth, int channels, Span<char> buffer, out int charsWritten)
        {
            charsWritten = 0;
            return TryAppendText(codec.AsSpan(), buffer, ref charsWritten)
                && TryAppendText("-", buffer, ref charsWritten)
                && (IsLosslessCodec(codec) && bitDepth.HasValue
                    ? TryAppendNumber(bitDepth.Value, buffer, ref charsWritten)
                        && TryAppendText("bit-", buffer, ref charsWritten)
                    : TryAppendText("lossy-", buffer, ref charsWritten))
                && TryAppendNumber(sampleRateHz, buffer, ref charsWritten)
                && TryAppendText("Hz-", buffer, ref charsWritten)
                && TryAppendNumber(channels, buffer, ref charsWritten)
                && TryAppendText("ch", buffer, ref charsWritten);
        }

        private static bool TryAppendText(ReadOnlySpan<char> value, Span<char> buffer, ref int charsWritten)
        {
            if (value.Length > buffer.Length - charsWritten)
            {
                return false;
            }

            value.CopyTo(buffer[charsWritten..]);
            charsWritten += value.Length;
            return true;
        }

        private static bool TryAppendNumber(int value, Span<char> buffer, ref int charsWritten)
        {
            if (!value.TryFormat(
                buffer[charsWritten..],
                out var numberCharsWritten,
                default,
                System.Globalization.CultureInfo.CurrentCulture))
            {
                return false;
            }

            charsWritten += numberCharsWritten;
            return true;
        }

        private static string BuildKey(string codec, int sampleRateHz, int? bitDepth, int channels)
        {
            if (IsLosslessCodec(codec) && bitDepth.HasValue)
            {
                return $"{codec}-{bitDepth.Value}bit-{sampleRateHz}Hz-{channels}ch";
            }

            return $"{codec}-lossy-{sampleRateHz}Hz-{channels}ch";
        }

        private static string GetCodecName(Properties props, string extension)
        {
            // Prefer explicit container/extension mapping; fall back to first codec description.
            switch (extension?.ToLowerInvariant())
            {
                case ".flac": return "FLAC";
                case ".alac":
                case ".m4a": return "ALAC";
                case ".aac": return "AAC";
                case ".mp3": return "MP3";
                case ".opus": return "Opus";
                case ".ogg": return "Vorbis";
                case ".wav": return "WAV";
                default:
                    var desc = props.Codecs.FirstOrDefault()?.Description;
                    return string.IsNullOrWhiteSpace(desc) ? "Unknown" : desc;
            }
        }

        private static bool IsLosslessCodec(Properties props, string extension)
        {
            return IsLosslessCodec(GetCodecName(props, extension));
        }

        private static bool IsLosslessCodec(string codec)
        {
            return codec switch
            {
                "FLAC" => true,
                "ALAC" => true,
                "WAV" => true,
                "AIFF" => true,
                _ => false,
            };
        }

        private static int? GetBitDepth(Properties props)
        {
            // TagLib may return 0 for lossy codecs; treat 0 as null.
            return props.BitsPerSample == 0 ? null : props.BitsPerSample;
        }
    }
}
