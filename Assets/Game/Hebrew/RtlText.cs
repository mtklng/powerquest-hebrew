using UnityEngine;
using PowerTools.Quest;

/// Reads the right-to-left setting from PowerQuest's language list (Tools > Game Text Tools > Languages).
/// A language is right-to-left when its Custom Data holds the entry "rtl".
/// The font a language is shown in is a separate setting: see LanguageFonts.
public static class RtlText
{
	public const string DATA_RTL = "rtl";

	/// True while the game's current language is marked right-to-left
	public static bool IsRtlLanguage
	{
		get
		{
			if ( Application.isPlaying == false || SystemText.Exists == false )
				return false;
			LanguageData language = SystemText.Get.GetLanguageData();
			if ( language == null || language.m_customData == null )
				return false;
			foreach ( string entry in language.m_customData )
			{
				if ( string.Equals(entry, DATA_RTL, System.StringComparison.OrdinalIgnoreCase) )
					return true;
			}
			return false;
		}
	}

	/// The paragraph direction to use for a piece of text. In the running game the language decides,
	/// so a Hebrew line that starts with an English name still reads right to left. In the editor the first letter decides.
	public static bool IsRtlParagraph(string text)
	{
		if ( Application.isPlaying && SystemText.Exists )
			return IsRtlLanguage;
		return BidiText.FirstStrongIsRtl(text);
	}
}
