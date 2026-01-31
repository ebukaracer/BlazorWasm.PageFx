namespace Racer.BlazorWasm.PageFx.Services;

/// <summary>
/// Transition animation options for page navigations.
/// </summary>
public sealed class PageFxOptions
{
    /// <summary>
    /// Transition animation options for the initial page load.
    /// </summary>
    public InitialTransitionOptions Initial { get; } = new();

    /// <summary>
    /// Transition animation options for subsequent page navigations.
    /// </summary>
    public NavigationTransitionOptions Navigation { get; } = new();
}

/// <summary>
/// Transition animation options for subsequent page navigations.
/// </summary>
public class NavigationTransitionOptions
{
    /// <summary>
    /// Indicates whether page transition animation is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// CSS selector for the element to which the transition animations will be applied.
    /// </summary>
    public virtual string Selector { get; set; } = ".page-fx-content";

    /// <summary>
    /// Duration to complete the full transition animations in milliseconds.
    /// Match this value with the CSS transition duration. e.g. 0.3s = 300ms
    /// </summary>
    public int Duration { get; set; } = 300;
}

/// <summary>
/// Transition options for the initial page load.
/// </summary>
public class InitialTransitionOptions : NavigationTransitionOptions
{
    /// <summary>
    /// CSS selector for the element to which the transition animations will be applied.
    /// </summary>
    public override string Selector { get; set; } = ".page-fx-app";
}