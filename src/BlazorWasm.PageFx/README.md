
![icon](https://github.com/ebukaracer/BlazorWasm.PageFx/blob/main/src/BlazorWasm.PageFx/icon.png?raw=true)
# BlazorWasm.PageFx
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-blue)](http://makeapullrequest.com) [![License: MIT](https://img.shields.io/badge/License-MIT-blue)](https://ebukaracer.github.io/ebukaracer/md/LICENSE.html)

Lightweight, plug-and-play page transition animations for **Blazor WebAssembly** navigation.

[View in DocFx](https://ebukaracer.github.io/BlazorWasm.PageFx)

This package provides a simple way to animate route changes without rewriting your routing logic or introducing heavy animation frameworks.

> ⚠️ **Blazor WebAssembly only**  
> This package is designed and tested exclusively for **Blazor WASM** projects.

##  Features
- Smooth page transition animations on navigation
- Minimal setup (no custom router required)
- Lightweight (no external dependencies)
- Works with existing `Router`
- CSS-based animations (easy to customise)

##  Installation
```bash
dotnet add package BlazorWasm.PageFx
```
## Setup
### Register the service
Modify your `Program.cs`:
```csharp
using Racer.BlazorWasm.PageFx.Services;

// --snip--
builder.Services.AddPageFxService();

// Replace:
// await builder.Build().RunAsync();

// With:
var host = builder.Build();

await host.Services
    .GetRequiredService<PageFxService>()
    .InitializeAsync();

await host.RunAsync();
```
**NB**: The default selectors where the transition animations will be applied are `.page-fx-app` and `page-fx-content`. 
They have to be referenced in your `MainLayout.razor` file like so: 
```razor
<div class="app page-fx-app">  
    <NavBar/>  
    <div class="container page-fx-content">  
        <div class="second-container">  
            @Body  
        </div>  
    </div>  
    <PageFooter/>  
</div>
```
`page-fx-app` - Transition animation will be applied to the entire page.\
`page-fx-content` - Transition animation will be applied only to the page content.

### Wrap your router(Optional)
Modify your `App.razor`:
```razor
@using Racer.BlazorWasm.PageFx.Components

<PageFxHost>
	<Router AppAssembly="typeof(App).Assembly" />
	@* --snip-- *@
	</Router>
</PageFxHost>
```
**NB**: Without this, only the initial page load transition animation will not be applied.

### Reference the CSS file 
In `wwwroot/index.html`, inside the `<head>` section:
```html
<link rel="stylesheet" href="_content/BlazorWasm.PageFx/pageFx.css" />
```

## Customization
### 1. Extend/Override Transitions
Transition animations are driven by CSS, so you can easily override or extend animations.\
Add this to any referenced CSS file in your project:
```css
.page-fx-route-in {  
    transform: initial;  
    opacity: initial;  
}  
  
.page-fx-route-out {  
    transform: scale(0.98);  
    opacity: 0;  
}
```
Parameters:
- `.page-fx-route-in` - in-transition animation on subsequent page navigations
- `.page-fx-route-out` - out-transition animation on subsequent page navigations

Other Parameters(extendable):
- `.page-fx-init-in` - in-transition animation on initial page loads
- `.page-fx-init-out` - out-transition animation on initial page loads

## FAQs
**Does this work with Blazor Server?**  
>No. This package targets Blazor WebAssembly only.

**Does it replace the Router?**  
> No. It wraps the existing `Router` component.

## [Contributing](https://ebukaracer.github.io/ebukaracer/md/CONTRIBUTING.html) 
Contributions are welcome! Please open an issue or submit a pull request.