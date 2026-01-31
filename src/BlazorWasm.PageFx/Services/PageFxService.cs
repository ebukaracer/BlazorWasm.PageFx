using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

namespace Racer.BlazorWasm.PageFx.Services;

/// <summary>
/// Service for managing page navigation with transition animations.
/// </summary>
public class PageFxService(IJSRuntime js, NavigationManager nav, IOptions<PageFxOptions> options)
    : IAsyncDisposable
{
    private readonly PageFxOptions _options = options.Value;

    // Lazy-loaded JavaScript module.
    private readonly Lazy<Task<IJSObjectReference>> _moduleTask = new(() =>
        js.InvokeAsync<IJSObjectReference>("import", "./_content/BlazorWasm.PageFx/pageFx.js").AsTask());

    // Reference to the current .NET object for JavaScript interop.
    private DotNetObjectReference<PageFxService>? _dotNetRef;

    // Flag to prevent multiple simultaneous navigation events.
    private bool _isNavigating;


    /// <summary>
    /// Initializes the service and sets up navigation event handling.
    /// </summary>
    public async ValueTask InitializeAsync()
    {
        _dotNetRef = DotNetObjectReference.Create(this);
        var module = await _moduleTask.Value;

        // Register a handler for location changes to manage transition animations.
        nav.RegisterLocationChangingHandler(async context =>
        {
            if (_isNavigating || !_options.Navigation.Enabled)
                return;

            if (context.TargetLocation == nav.Uri)
                return;

            _isNavigating = true;
            context.PreventNavigation();

            var optionsNavigation = _options.Navigation;

            try
            {
                // Trigger the "out" transition animation before navigation.
                await module.InvokeVoidAsync("transitOut", optionsNavigation.Selector, optionsNavigation.Duration);
                nav.NavigateTo(context.TargetLocation);

                // Trigger the "in" transition animation after navigation.
                await module.InvokeVoidAsync("transitIn", optionsNavigation.Selector);
            }
            finally
            {
                _isNavigating = false;
            }
        });
    }

    /// <summary>
    /// Performs one-time initial transition animation when the first page is loading.
    /// </summary>
    internal async ValueTask InitialTransitionAsync()
    {
        var optionsInitial = _options.Initial;

        if (!optionsInitial.Enabled)
            return;

        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("initialTransition", optionsInitial.Selector, optionsInitial.Duration);
    }

    /// <summary>
    /// Disposes of the JavaScript module and .NET object reference.
    /// </summary>
    /// <remarks>
    /// This method is called automatically.
    /// </remarks>
    public async ValueTask DisposeAsync()
    {
        if (_moduleTask.IsValueCreated)
        {
            var module = await _moduleTask.Value;
            _dotNetRef?.Dispose();
            await module.DisposeAsync();
        }
    }
}