using Bunit;
using Xunit;
using Example.Components;

public class BookingTests
{
    [Fact]
    public void CapacityIsEnforced()
    {
        using var context = new BunitContext();
        var cut = context.Render<BookingCounter>(p => p.Add(x => x.Capacity, 2));
        cut.Find("button").Click();
        cut.Find("button").Click();
        Assert.Contains("2 / 2", cut.Markup);
        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void ParentReceivesCount()
    {
        using var context = new BunitContext();
        var received = 0;
        var cut = context.Render<BookingCounter>(p => p.Add(x => x.Changed, (int value) => received = value));
        cut.Find("button").Click();
        Assert.Equal(1, received);
    }

    [Fact]
    public void EmptyEmailCannotRegister()
    {
        using var context = new BunitContext();
        var cut = context.Render<BookingForm>();
        cut.Find("form").Submit();
        Assert.DoesNotContain("Registered", cut.Find("[role=status]").TextContent);
        Assert.Contains("required", cut.Markup, StringComparison.OrdinalIgnoreCase);
    }
}

public class AuthTests
{
    [Fact]
    public void AnonymousSeesSignIn()
    {
        using var c = new BunitContext();
        c.AddAuthorization();
        var cut = c.Render<MemberPanel>();
        Assert.Contains("Sign in first", cut.Markup);
    }

    [Fact]
    public void MemberSeesBooking()
    {
        using var c = new BunitContext();
        c.AddAuthorization().SetAuthorized("Ada");
        var cut = c.Render<MemberPanel>();
        Assert.Contains("Member booking available", cut.Markup);
    }
}
