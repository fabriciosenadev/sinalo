using Sinalo.Application.Synchronization;
namespace Sinalo.Tests.Unit;
public sealed class ClipboardVideoSuggestionTests
{
    [Theory]
    [InlineData("https://youtu.be/abcdefghijk")]
    [InlineData("https://www.youtube.com/watch?v=abcdefghijk&list=abc&t=20")]
    [InlineData("https://m.youtube.com/shorts/abcdefghijk")]
    [InlineData("https://youtube.com/live/abcdefghijk")]
    [InlineData("https://youtube.com/embed/abcdefghijk")]
    public void RecognizesVideoWithoutNetwork(string url) =>
        Assert.Equal("abcdefghijk", ClipboardVideoSuggestion.VideoId(url));
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("https://youtube.com/@canal")]
    [InlineData("https://youtube.com/playlist?list=abc")]
    [InlineData("https://youtube.com.evil.test/watch?v=abcdefghijk")]
    [InlineData("https://youtube.com:999/watch?v=abcdefghijk")]
    [InlineData("https://user@youtube.com/watch?v=abcdefghijk")]
    [InlineData("https://youtu.be/abc")]
    [InlineData("http://youtu.be/abcdefghijk")]
    [InlineData("https://youtu.be/abcdefghijk https://youtu.be/lmnopqrstuv")]
    [InlineData("veja https://youtu.be/abcdefghijk")]
    [InlineData("https://youtube.com/watch?v=abcdefghijk&v=lmnopqrstuv")]
    public void RejectsUnsupportedInput(string? url) => Assert.Null(ClipboardVideoSuggestion.VideoId(url));
    [Fact]
    public void LimitsTextAndSessionMemoryAndNormalizesIdentity()
    {
        Assert.Null(ClipboardVideoSuggestion.VideoId(new string('a', 8193)));
        var policy = new ClipboardVideoSuggestion();
        Assert.True(policy.Offer("https://youtu.be/abcdefghijk?t=2"));
        Assert.Equal("https://www.youtube.com/watch?v=abcdefghijk", policy.PendingUrl);
        Assert.True(policy.Matches("https://youtube.com/shorts/abcdefghijk"));
        policy.Clear();
        Assert.False(policy.Offer("https://youtube.com/watch?v=abcdefghijk"));
        for (var i=0; i<101; i++) Assert.True(policy.Offer("https://youtu.be/" + i.ToString("D11")));
        Assert.True(policy.Offer("https://youtu.be/abcdefghijk"));
        Assert.False(policy.Matches("https://youtu.be/lmnopqrstuv"));
        Assert.False(policy.Offer("invalid"));
        Assert.Null(policy.PendingUrl);
    }
}
