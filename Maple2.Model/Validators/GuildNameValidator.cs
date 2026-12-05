using System.Text.RegularExpressions;

namespace Maple2.Model.Validators;

public static partial class GuildNameValidator {
    // The GMS2 North American client allows up to 15 characters in a rank name.
    private const int MaxRankNameLength = 15;

    public static bool ValidName(string name) => GuildNamePattern().IsMatch(name);

    public static bool ValidRankName(string name) =>
        name.Length <= MaxRankNameLength && RankNamePattern().IsMatch(name);

    [GeneratedRegex(@"\A[A-Za-z0-9\uAC00-\uD7A3]+\z")]
    private static partial Regex GuildNamePattern();

    [GeneratedRegex(@"\A[A-Za-z0-9\uAC00-\uD7A3]+(?: [A-Za-z0-9\uAC00-\uD7A3]+)*\z")]
    private static partial Regex RankNamePattern();
}
