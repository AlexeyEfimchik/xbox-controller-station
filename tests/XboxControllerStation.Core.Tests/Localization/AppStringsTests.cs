using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Resources;
using XboxControllerStation.Core.Localization;

namespace XboxControllerStation.Core.Tests.Localization;

public class AppStringsTests
{
    public static TheoryData<string> Cultures => new() { "", "ru" };

    [Theory]
    [MemberData(nameof(Cultures))]
    public void EveryKeyConstant_HasNonEmptyValue(string cultureName)
    {
        var strings = LoadWithoutFallback(cultureName);

        foreach (var key in KeyConstants())
        {
            Assert.False(string.IsNullOrEmpty(strings.GetValueOrDefault(key)), $"'{key}' is missing for culture '{cultureName}'.");
        }
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void EveryResourceKey_HasConstant(string cultureName)
    {
        var strings = LoadWithoutFallback(cultureName);

        Assert.Empty(strings.Keys.Except(KeyConstants()));
    }

    private static IEnumerable<string> KeyConstants() =>
        typeof(AppStrings)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!);

    private static Dictionary<string, string?> LoadWithoutFallback(string cultureName)
    {
        var set = AppStrings.ResourceManager.GetResourceSet(
            CultureInfo.GetCultureInfo(cultureName), createIfNotExists: true, tryParents: false);
        Assert.NotNull(set);

        return set.Cast<DictionaryEntry>().ToDictionary(e => (string)e.Key, e => e.Value as string);
    }
}
