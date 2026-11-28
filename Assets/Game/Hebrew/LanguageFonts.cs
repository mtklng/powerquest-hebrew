using UnityEngine;
using PowerTools.Quest;

/// Chooses the font each language is shown in. Lives on the SystemText prefab, next to the language list.
/// A language with no entry here (or an entry with no font) is shown in whatever font each text prefab already has.
///
/// PowerQuest has no font-per-language setting of its own, so this is read by the game-side text hook (QuestTextRtl).
public class LanguageFonts : MonoBehaviour
{
	[System.Serializable]
	public class Entry
	{
		[Tooltip("The language's Code from the Languages list in Game Text Tools, for example HE")]
		public string m_languageCode = "";
		[Tooltip("The font this language is shown in. It has to contain the language's letters. Leave empty to keep each text's own font.")]
		public Font m_font = null;
		[Tooltip("On: the letters are drawn smooth at screen resolution (PowerQuest's HD text style). Off: the text keeps the style its prefab has, which is right for a pixel font.")]
		public bool m_smooth = true;
		[Tooltip("How many times finer than the game's pixel grid the letters are drawn. 1 keeps the prefab's own resolution. 4 suits a smooth font in a 180 pixel high game.")]
		[Range(1, 8)] public int m_resolutionScale = 4;
		[Tooltip("Text size compared with the prefab's own font. 1 keeps the same size.")]
		[Range(0.5f, 2f)] public float m_sizeScale = 1f;
		[Tooltip("Distance between lines compared with the font's own. 1 keeps the font's line distance; lower it for a font with tall lines.")]
		[Range(0.5f, 1.5f)] public float m_lineSpacingScale = 1f;
	}

	[SerializeField] Entry[] m_fonts = new Entry[0];

	static LanguageFonts s_instance = null;
	static SystemText s_owner = null;
	static string s_cachedCode = null;
	static Entry s_cachedEntry = null;

	/// The entry of the game's current language, or null when it has none
	public static Entry Current
	{
		get
		{
			if ( Application.isPlaying == false || SystemText.Exists == false )
				return null;
			SystemText text = SystemText.Get;
			if ( s_owner != text )
			{
				s_owner = text;
				s_instance = text.GetComponent<LanguageFonts>();
				s_cachedCode = null;
			}
			if ( s_instance == null )
				return null;
			string code = text.GetLanguageData().m_code;
			if ( code != s_cachedCode )
			{
				s_cachedCode = code;
				s_cachedEntry = null;
				foreach ( Entry entry in s_instance.m_fonts )
				{
					if ( entry != null && entry.m_font != null && string.Equals(entry.m_languageCode, code, System.StringComparison.OrdinalIgnoreCase) )
					{
						s_cachedEntry = entry;
						break;
					}
				}
			}
			return s_cachedEntry;
		}
	}

	// Inspector edits during play take effect at the next text change
	void OnValidate()
	{
		s_cachedCode = null;
	}
}
