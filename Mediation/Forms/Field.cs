using System.Globalization;
using Apparition.Mediation.Forms.Fields;

namespace Apparition.Mediation.Forms;

public static class Field
{
	public static IField<string> Text() => new FreeText();
	public static IField<int> Number() => Number(CultureInfo.CurrentCulture);
	public static IField<int> Number(CultureInfo culture) => new Integer(culture);
	public static IField<int> Natural() => Natural(CultureInfo.CurrentCulture);
	public static IField<int> Natural(CultureInfo culture) => new Natural(culture);

	/// <summary>
	/// A field that selects one of <paramref name="options"/> by typing its key, which must be an upper-case letter.
	/// </summary>
	public static IField<TOption> Choice<TOption>(IReadOnlyDictionary<char, TOption> options)
		=> options.Keys.All(char.IsUpper)
			? new Choice<TOption>(options)
			: throw new ArgumentException("Every key must be an upper-case letter.", nameof(options));
}
