// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Win32.SafeHandles;

namespace LuxHPA.Web.Hosting;

/// <summary>
/// The files a program keeps in its data folder. A file is written whole under a temporary name, reaches the disk and
/// then takes its name, so a power cut or a full disk leaves the one before it; once written, a power cut leaves the new
/// one
/// </summary>
public static partial class DataFile
{
    #region Public methods

    /// <summary>
    /// Reads a JSON file
    /// </summary>
    /// <typeparam name="TContent">What it holds</typeparam>
    /// <param name="path">The file</param>
    /// <param name="initial">The content without a file, or with one that cannot be read as JSON</param>
    /// <param name="type">The JSON of the content</param>
    /// <returns>The content</returns>
    public static TContent Read<TContent>(string path, TContent initial, JsonTypeInfo<TContent> type)
    {
        if (!File.Exists(path))
            return initial;
        try
        {
            return JsonSerializer.Deserialize(File.ReadAllText(path), type) ?? initial;
        }
        catch (JsonException)
        {
            return initial;
        }
    }

    /// <summary>
    /// Writes a JSON file
    /// </summary>
    /// <typeparam name="TContent">What it holds</typeparam>
    /// <param name="path">The file</param>
    /// <param name="content">The content</param>
    /// <param name="type">The JSON of the content</param>
    /// <param name="secret">Whether only the user the program runs as can read it</param>
    public static void Write<TContent>(string path, TContent content, JsonTypeInfo<TContent> type, bool secret = false) =>
        WriteText(path, JsonSerializer.Serialize(content, type), secret);

    /// <summary>
    /// Writes a text file
    /// </summary>
    /// <param name="path">The file</param>
    /// <param name="text">The text</param>
    /// <param name="secret">Whether only the user the program runs as can read it</param>
    public static void WriteText(string path, string text, bool secret = false)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".new";
        // One left by a writing cut short would keep its mode
        File.Delete(temporary);
        FileStreamOptions options = new FileStreamOptions { Mode = FileMode.Create, Access = FileAccess.Write };
        if (secret && !OperatingSystem.IsWindows())
            options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        using (FileStream file = new FileStream(temporary, options))
        {
            using (StreamWriter writer = new StreamWriter(file, leaveOpen: true))
                writer.Write(text);
            file.Flush(true);
        }
        File.Move(temporary, path, true);
        if (OperatingSystem.IsWindows())
            return;
        // The new name reaches the disk with the file that carries it
        using SafeFileHandle named = File.OpenHandle(path, share: FileShare.ReadWrite | FileShare.Delete);
        RandomAccess.FlushToDisk(named);
    }

    #endregion
}
