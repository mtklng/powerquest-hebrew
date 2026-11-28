using UnityEngine;

namespace PowerTools.Quest
{

/// Right-to-left text and per-language fonts for every text PowerQuest shows, added from the game side so that Assets/PowerQuest stays untouched.
///
/// QuestText wraps the line and hands it to Unity's TextMesh, which draws glyphs left to right in string order.
/// This part of the class listens for the end of SetText and
///  - switches the text to the current language's font (see LanguageFonts), wrapping it again with the new letter widths;
///  - replaces what the TextMesh (and its outline copies) show with the same lines in display order.
/// QuestText.text still returns the original string.
///
/// Not covered: the typewriter effect. Its two writers (UpdateTyping, SkipTyping) bypass the callback,
/// so for text with right-to-left characters the effect is switched off and the line appears at once.
///
/// This relies on private members of QuestText (m_mesh, m_meshRenderer, m_wrappedText, m_textWrapper, m_typeSpeed, m_typeChar,
/// m_materialSet, m_fontPixelStyle, m_outline, m_outlineMeshes, SHADOW_OFFSETS, UpdateOutline, CheckMaterial, RefreshText).
/// A PowerQuest update that renames one shows up as a compile error here.
public partial class QuestText
{
	string m_rtlSource = null;
	string m_rtlVisual = null;
	bool m_rtlSourceBase = false;
	bool m_rtlRefreshing = false;

	// What the prefab came with, so a language without its own font gets it back
	bool m_fontOriginalsKnown = false;
	Font m_fontOriginal = null;
	int m_fontOriginalSize = 0;
	float m_fontOriginalCharacterSize = 1;
	float m_fontOriginalLineSpacing = 1;
	eFontPixelStyle m_fontOriginalStyle = eFontPixelStyle.Auto;

	void OnEnable()
	{
		CallbackOnSetText -= RtlOnSetText;
		CallbackOnSetText += RtlOnSetText;
		// Text that was inactive during a language change missed it. Start() covers the first activation.
		if ( Application.isPlaying && m_mesh != null && m_meshRenderer != null )
			RefreshText();
	}

	void OnDisable()
	{
		CallbackOnSetText -= RtlOnSetText;
	}

	void RtlOnSetText()
	{
		if ( m_rtlRefreshing || m_mesh == null || m_meshRenderer == null || m_wrappedText == null )
			return;

		if ( ApplyLanguageFont() )
		{
			// The font changed, so the line was wrapped with the wrong letter widths. Wrap it again.
			m_rtlRefreshing = true;
			m_textWrapper = null;
			RefreshText();
			m_rtlRefreshing = false;
		}

		if ( BidiText.HasRtl(m_wrappedText) == false )
			return;

		bool rtlBase = RtlText.IsRtlParagraph(m_wrappedText);
		if ( m_rtlVisual == null || m_rtlSource != m_wrappedText || m_rtlSourceBase != rtlBase )
		{
			m_rtlSource = m_wrappedText;
			m_rtlSourceBase = rtlBase;
			m_rtlVisual = BidiText.ToVisual(m_wrappedText, rtlBase);
		}

		// Stop the typewriter effect from writing the unordered line back
		if ( m_typeSpeed > 0 )
			m_typeChar = int.MaxValue;

		UpdateOutline(m_rtlVisual);
		m_mesh.text = m_rtlVisual;
	}

	// Gives the text the current language's font, style and resolution, or what its prefab came with. Returns true if anything changed.
	bool ApplyLanguageFont()
	{
		if ( Application.isPlaying == false )
			return false;

		if ( m_fontOriginalsKnown == false )
		{
			m_fontOriginalsKnown = true;
			m_fontOriginal = m_mesh.font;
			m_fontOriginalSize = m_mesh.fontSize;
			m_fontOriginalCharacterSize = m_mesh.characterSize;
			m_fontOriginalLineSpacing = m_mesh.lineSpacing;
			m_fontOriginalStyle = m_fontPixelStyle;
		}

		Font font = m_fontOriginal;
		int size = m_fontOriginalSize;
		float characterSize = m_fontOriginalCharacterSize;
		float lineSpacing = m_fontOriginalLineSpacing;
		eFontPixelStyle style = m_fontOriginalStyle;

		LanguageFonts.Entry entry = LanguageFonts.Current;
		if ( entry != null )
		{
			font = entry.m_font;
			// A size of 0 on the TextMesh means "the size the font was imported at"
			int baseSize = m_fontOriginalSize > 0 ? m_fontOriginalSize : (m_fontOriginal != null ? m_fontOriginal.fontSize : 16);
			int scale = Mathf.Max(1, entry.m_resolutionScale);
			// More font pixels per letter, the same size on screen
			size = baseSize * scale;
			characterSize = m_fontOriginalCharacterSize / scale * entry.m_sizeScale;
			lineSpacing = m_fontOriginalLineSpacing * entry.m_lineSpacingScale;
			if ( entry.m_smooth )
				style = eFontPixelStyle.HD;
		}

		if ( font == null || (m_mesh.font == font && m_mesh.fontSize == size && Mathf.Approximately(m_mesh.characterSize, characterSize)
			&& Mathf.Approximately(m_mesh.lineSpacing, lineSpacing) && m_fontPixelStyle == style) )
			return false;

		bool fontChanged = m_mesh.font != font;
		m_mesh.font = font;
		m_mesh.fontSize = size;
		m_mesh.characterSize = characterSize;
		m_mesh.lineSpacing = lineSpacing;
		m_fontPixelStyle = style;

		if ( fontChanged )
			m_meshRenderer.sharedMaterial = font.material;
		m_materialSet = false;
		CheckMaterial();

		// The outline copies got their material and their offsets when they were created
		if ( m_outline != null && m_outlineMeshes != null )
		{
			bool pixel = IsPixelStyle;
			int meshId = 0;
			for ( int i = 0; i < 8 && meshId < m_outlineMeshes.Count; ++i )
			{
				if ( PowerTools.Quest.Text.BitMask.IsSet(m_outline.m_directions, i) == false )
					continue;
				TextMesh outline = m_outlineMeshes[meshId++];
				if ( outline == null )
					continue;
				outline.GetComponent<MeshRenderer>().sharedMaterial = m_meshRenderer.sharedMaterial;
				outline.transform.localPosition = (pixel ? SHADOW_OFFSETS : SHADOW_OFFSETS_HD)[i] * m_outline.m_width;
			}
		}
		return true;
	}
}

}
