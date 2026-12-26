// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Web.Hosting;

namespace LuxHPA.Design.Tests;

/// <summary>
/// The data files survive a writing cut short, and a damaged one lets the program start
/// </summary>
public sealed class DataFileTests : IDisposable
{
    #region Fields

    /// <summary>
    /// A folder of the test, deleted at its end
    /// </summary>
    private readonly string _folder = Directory.CreateTempSubdirectory("lux-data-file-").FullName;

    #endregion

    #region Public methods

    /// <inheritdoc />
    public void Dispose()
    {
        Directory.Delete(this._folder, true);
    }

    /// <summary>
    /// A file cut short reads as the initial content
    /// </summary>
    /// <param name="content">The content of the file</param>
    [Theory]
    [InlineData("")]
    [InlineData("[\"fir")]
    public void ADamagedFileReadsAsTheInitialContent(string content)
    {
        string file = Path.Combine(this._folder, "settings.json");
        File.WriteAllText(file, content);

        Assert.Equal(["initial"], DataFile.Read<string[]>(file, ["initial"]));
    }

    /// <summary>
    /// A writing that stops halfway leaves the file before it, and a secret file is for its owner only
    /// </summary>
    [Fact]
    [System.Runtime.Versioning.UnsupportedOSPlatform("windows")]
    public void WritingReplacesTheWholeFile()
    {
        string file = Path.Combine(this._folder, "backup.json");
        DataFile.Write(file, new[] { "first" }, true);
        File.WriteAllText(file + ".new", "[\"sec");

        Assert.Equal(["first"], DataFile.Read<string[]>(file, []));
        DataFile.Write(file, new[] { "second" }, true);

        Assert.Equal(["second"], DataFile.Read<string[]>(file, []));
        Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(file));
        Assert.Equal([file], Directory.GetFiles(this._folder));
    }

    #endregion
}
