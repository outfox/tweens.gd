namespace tutorial;

/// <summary>One tutorial step: its page, what a reader can do after it, and the API it introduces.</summary>
public sealed record Step(string Label, string Scene, string CSharpText, string GDScriptText,
    string[] CSharpApi, string[] GDScriptApi)
{
    public string Text(Language language) => language == Language.GDScript ? GDScriptText : CSharpText;
    public string[] Api(Language language) => language == Language.GDScript ? GDScriptApi : CSharpApi;
}

/// <summary>The five steps in the same order as the website tutorial.</summary>
public static class Steps
{
    public const string Hub = "res://Pages/Hub/Hub.tscn";

    public static readonly Step[] All =
    [
        new("Install tweens.gd", "res://Pages/Install/InstallPage.tscn",
            "Choose the Godot addon or the C# NuGet package.",
            "Get the addon from the Godot Asset Store or GitHub.",
            [], []),
        new("Your first tween", "res://Pages/Quickstart/QuickstartPage.tscn",
            "Click to move the icon, then try different easing curves.",
            "Click to move the icon, then try different easing curves.",
            ["this.TweenPosition()", "Out.Back"], ["Tweens.play()", "Tweens.position_2d()", "Out.BACK"]),
        new("Reuse a tween definition", "res://Pages/Definitions/DefinitionsPage.tscn",
            "Stagger five hops to create a wave.",
            "Stagger five hops to create a wave.",
            ["Tweens.Position2DY", "with { }"], ["Tweens.position_2d_y()", "with_delay()"]),
        new("Ways to write a tween", "res://Pages/SyntaxSugar/SyntaxSugarPage.tscn",
            "Compare a reusable definition with a single call.",
            "Compare a reusable definition with a single call.",
            ["Vector2", "(x, y)", "[x, y]"], ["Vector2", "[x, y]"]),
        new("Control playback", "res://Pages/Playback/PlaybackPage.tscn",
            "Pause or cancel a tween and check how it ended.",
            "Pause or cancel a tween and check how it ended.",
            ["await movement.End", "OnEnd"], ["await movement.end", "with_on_end()"]),
    ];
}
