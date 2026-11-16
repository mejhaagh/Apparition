using Apparition.Mediation.Forms.Fields;

namespace Apparition.Mediation.Forms;

public static class Field
{
	public static IField<string> Text() => new FreeText();
	public static IField<int> Number() => new Integer();
	public static IField<int> Natural() => new Natural();
}
