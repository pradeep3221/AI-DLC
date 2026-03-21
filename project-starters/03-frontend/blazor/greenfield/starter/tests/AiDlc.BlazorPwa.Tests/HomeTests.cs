using AiDlc.BlazorPwa.Pages;
using Bunit;
using FluentAssertions;

namespace AiDlc.BlazorPwa.Tests;

public class HomeTests : TestContext
{
    [Fact]
    public void Home_renders_heading()
    {
        // Act
        var cut = RenderComponent<Home>();

        // Assert
        cut.Find("h1").TextContent.Should().Contain("Welcome to AI-DLC Blazor PWA");
    }

    [Fact]
    public void Home_renders_features_link()
    {
        // Act
        var cut = RenderComponent<Home>();

        // Assert
        var link = cut.Find("a[href='/features']");
        link.Should().NotBeNull();
        link.TextContent.Should().Contain("Features");
    }
}
