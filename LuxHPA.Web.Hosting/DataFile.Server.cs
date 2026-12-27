// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace LuxHPA.Web.Hosting;

// The files of a server, all in one format. The app of a product compiles DataFile.cs alone and gives the JSON of its
// types, which its trimmed publish keeps
public static partial class DataFile
{
    #region Static fields

    /// <summary>
    /// The format of the JSON files of a server
    /// </summary>
    private static readonly JsonSerializerOptions s_json = new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
    };

    #endregion

    #region Public methods

    /// <summary>
    /// Reads a JSON file of a server
    /// </summary>
    /// <typeparam name="TContent">What it holds</typeparam>
    /// <param name="path">The file</param>
    /// <param name="initial">The content without a file, or with one that cannot be read as JSON</param>
    /// <returns>The content</returns>
    public static TContent Read<TContent>(string path, TContent initial) => Read(path, initial, Type<TContent>());

    /// <summary>
    /// Writes a JSON file of a server
    /// </summary>
    /// <typeparam name="TContent">What it holds</typeparam>
    /// <param name="path">The file</param>
    /// <param name="content">The content</param>
    /// <param name="secret">Whether only the user the program runs as can read it</param>
    public static void Write<TContent>(string path, TContent content, bool secret = false) => Write(path, content, Type<TContent>(), secret);

    #endregion

    #region Private methods

    /// <summary>
    /// The JSON of a content, in the format of a server
    /// </summary>
    /// <typeparam name="TContent">The content</typeparam>
    /// <returns>The JSON</returns>
    private static JsonTypeInfo<TContent> Type<TContent>() => (JsonTypeInfo<TContent>)s_json.GetTypeInfo(typeof(TContent));

    #endregion
}
