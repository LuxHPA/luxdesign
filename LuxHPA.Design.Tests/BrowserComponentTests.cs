// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using LuxHPA.Design.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.HtmlRendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using System.Globalization;

namespace LuxHPA.Design.Tests;

/// <summary>
/// A page drawn again by an event of the server, raised in another culture
/// </summary>
public sealed class BrowserComponentTests
{
    #region Public methods

    /// <summary>
    /// The page keeps the culture of its browser, and the event the one it was raised in
    /// </summary>
    /// <param name="awaits">The page awaits before it draws</param>
    /// <returns>The test</returns>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AnEventOfTheServerKeepsTheCultureOfTheBrowser(bool awaits)
    {
        await using ServiceProvider services = new ServiceCollection().BuildServiceProvider();
        await using HtmlRenderer renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        CulturePage page = null!;
        HtmlRootComponent root = await InCulture("it-IT", () => renderer.Dispatcher.InvokeAsync(() => renderer.RenderComponentAsync<CulturePage>(
            ParameterView.FromDictionary(new Dictionary<string, object?> { [nameof(CulturePage.Created)] = (Action<CulturePage>)(created => page = created) }))));

        await InCulture("en-US", async () =>
        {
            await page.ChangeAsync(awaits);
            Assert.Equal("en-US", CultureInfo.CurrentCulture.Name);
            return true;
        });

        Assert.Equal("2 it-IT it-IT", await renderer.Dispatcher.InvokeAsync(root.ToHtmlString));
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Runs work on a thread of its own, in a culture
    /// </summary>
    /// <typeparam name="TResult">What the work gives</typeparam>
    /// <param name="name">The name of the culture</param>
    /// <param name="work">The work</param>
    /// <returns>What the work gives</returns>
    private static Task<TResult> InCulture<TResult>(string name, Func<Task<TResult>> work) => Task.Run(() =>
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
        return work();
    });

    #endregion

    #region Nested classes

    /// <summary>
    /// A page that writes how many times it was drawn, and in which culture
    /// </summary>
    private sealed class CulturePage : BrowserComponent
    {
        /// <summary>
        /// How many times the page was drawn
        /// </summary>
        private int _drawn;

        /// <summary>
        /// Draws the page again, as an event of the server does
        /// </summary>
        /// <param name="awaits">The page awaits before it draws</param>
        /// <returns>A task that completes when the page is drawn</returns>
        public Task ChangeAsync(bool awaits) => awaits
            ? this.InvokeAsync(async () =>
            {
                await Task.Yield();
                this.StateHasChanged();
            })
            : this.InvokeAsync(this.StateHasChanged);

        /// <inheritdoc />
        protected override void OnInitialized() => this.Created(this);

        /// <inheritdoc />
        protected override void BuildRenderTree(RenderTreeBuilder builder) =>
            builder.AddContent(0, $"{++this._drawn} {CultureInfo.CurrentCulture.Name} {CultureInfo.CurrentUICulture.Name}");

        /// <summary>
        /// Gives the page to the test
        /// </summary>
        [Parameter]
        public Action<CulturePage> Created { get; set; } = default!;
    }

    #endregion
}
