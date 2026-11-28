using NUnit.Framework;

/// Edit Mode tests for BidiText. Expected strings are written in display order, left to right.
/// Rev() reverses a Hebrew word, so the expectation stays readable: Rev("שלום") is the word as a left-to-right renderer must receive it.
public class BidiTextTests
{
	static string Rev(string s)
	{
		char[] chars = s.ToCharArray();
		System.Array.Reverse(chars);
		return new string(chars);
	}

	[Test]
	public void TextWithoutHebrew_IsReturnedUntouched()
	{
		string text = "Hello, <color=#ff0000>world</color> (3 times).";
		Assert.AreSame(text, BidiText.ToVisual(text, true));
		Assert.AreSame(text, BidiText.ToVisual(text, false));
		Assert.IsNull(BidiText.ToVisual(null, true));
		Assert.AreEqual("", BidiText.ToVisual("", true));
	}

	[Test]
	public void HasRtl_FindsHebrewOnly()
	{
		Assert.IsTrue(BidiText.HasRtl("abc ש"));
		Assert.IsFalse(BidiText.HasRtl("abc 123 ?!"));
		Assert.IsFalse(BidiText.HasRtl(null));
		Assert.IsTrue(BidiText.FirstStrongIsRtl("3 שלום Dave"));
		Assert.IsFalse(BidiText.FirstStrongIsRtl("Dave שלום"));
	}

	[Test]
	public void HebrewWord_IsReversed()
	{
		Assert.AreEqual(Rev("שלום"), BidiText.ToVisual("שלום", true));
		Assert.AreEqual(Rev("שלום עולם"), BidiText.ToVisual("שלום עולם", true));
	}

	[Test]
	public void EnglishName_KeepsItsOrder_AndMovesToTheLeft()
	{
		Assert.AreEqual("Dave " + Rev("שלום"), BidiText.ToVisual("שלום Dave", true));
		// A line that starts with the English name still reads right to left in a Hebrew game
		Assert.AreEqual(Rev("הוא חבר שלי") + " Dave", BidiText.ToVisual("Dave הוא חבר שלי", true));
	}

	[Test]
	public void Numbers_KeepTheirOrder()
	{
		Assert.AreEqual(Rev("תפוחים") + " 3 " + Rev("יש לי"), BidiText.ToVisual("יש לי 3 תפוחים", true));
		Assert.AreEqual("21:30 " + Rev("בשעה"), BidiText.ToVisual("בשעה 21:30", true));
		Assert.AreEqual("1,250.50 " + Rev("המחיר"), BidiText.ToVisual("המחיר 1,250.50", true));
		Assert.AreEqual("50% " + Rev("הנחה של"), BidiText.ToVisual("הנחה של 50%", true));
	}

	[Test]
	public void MixedSentence_NameNumberAndHyphens()
	{
		string logical = "אמרתי ל-Dave שנפגש ב-21:30";
		string expected = "21:30-" + Rev("ב") + " " + Rev("שנפגש") + " Dave-" + Rev("ל") + " " + Rev("אמרתי");
		Assert.AreEqual(expected, BidiText.ToVisual(logical, true));
	}

	[Test]
	public void Punctuation_FollowsTheLineDirection()
	{
		Assert.AreEqual("!" + Rev("שלום"), BidiText.ToVisual("שלום!", true));
		Assert.AreEqual("?" + Rev("מה השעה"), BidiText.ToVisual("מה השעה?", true));
		Assert.AreEqual("..." + Rev("רגע"), BidiText.ToVisual("רגע...", true));
		// The same Hebrew word inside an English line: the mark stays on the right
		Assert.AreEqual(Rev("שלום") + "!", BidiText.ToVisual("שלום!", false));
	}

	[Test]
	public void Brackets_AreMirrored()
	{
		Assert.AreEqual("(" + Rev("עולם") + ") " + Rev("שלום"), BidiText.ToVisual("שלום (עולם)", true));
		// Brackets around an English name inside Hebrew still open towards the right
		Assert.AreEqual(Rev("בבית") + " (Dave) " + Rev("החבר שלי"), BidiText.ToVisual("החבר שלי (Dave) בבית", true));
	}

	[Test]
	public void QuoteInsideAnAbbreviation_StaysInsideTheWord()
	{
		Assert.AreEqual(Rev("דו\"ח המצפה"), BidiText.ToVisual("דו\"ח המצפה", true));
		// The Hebrew gershayim character, which is what dialogue lines should use
		Assert.AreEqual(Rev("דו״ח המצפה"), BidiText.ToVisual("דו״ח המצפה", true));
	}

	[Test]
	public void EnglishLine_WithOneHebrewWord()
	{
		Assert.AreEqual("Hello " + Rev("שלום") + " world", BidiText.ToVisual("Hello שלום world", false));
	}

	[Test]
	public void EachLine_IsReorderedOnItsOwn()
	{
		Assert.AreEqual(Rev("שלום") + "\n" + Rev("עולם"), BidiText.ToVisual("שלום\nעולם", true));
		Assert.AreEqual("Dave " + Rev("שלום") + "\n3 " + Rev("שעות"), BidiText.ToVisual("שלום Dave\nשעות 3", true));
	}

	[Test]
	public void ColourTag_StaysOnTheSameWord()
	{
		Assert.AreEqual("Dave <color=#ff0000>" + Rev("שלום") + "</color>", BidiText.ToVisual("<color=#ff0000>שלום</color> Dave", true));
	}

	[Test]
	public void QuadTag_TravelsAsOneUnit()
	{
		string quad = "<quad material=1 size=8 x=0 y=0 width=1 height=1 />";
		Assert.AreEqual(Rev("עולם") + " " + quad + " " + Rev("שלום"), BidiText.ToVisual("שלום " + quad + " עולם", true));
	}

	[Test]
	public void TypewriterTag_HidesTheLogicalTail()
	{
		// PowerQuest hides the untyped tail with a transparent colour tag that runs to the end of the text.
		// After reordering, the hidden part is the left end of the current line plus every later line.
		string logical = "שלו<color=#fff0>ם\nעולם</color>";
		string expected = "<color=#fff0>ם</color>" + Rev("שלו") + "\n<color=#fff0>" + Rev("עולם") + "</color>";
		Assert.AreEqual(expected, BidiText.ToVisual(logical, true));
	}

	[Test]
	public void LessThanSign_IsNotTakenForATag()
	{
		Assert.AreEqual("5 > 3 " + Rev("כי"), BidiText.ToVisual("כי 3 < 5", true));
	}
}
