using System.Reflection;
using UnityEngine;
using PowerTools.Quest;

/// Sets the distance between the rows of the dialog option list when a language uses its own font (see LanguageFonts).
///
/// PowerQuest's dialog tree gui stacks its options by the height of each text's mesh, which depends on the font:
/// a full line of the font for most, less than a line for some, and a font with tall lines gives rows that are far apart.
/// While a language font is in use, this corrects the gui's "Item Spacing" so that a row is exactly one line of the text,
/// including the font entry's Line Spacing Scale. In any other language the gui keeps the spacing its prefab has.
///
/// "Item Spacing" is a private field of GuiDialogTreeComponent, reached here by name. If a PowerQuest update renames it,
/// this logs one warning and does nothing.
[RequireComponent(typeof(GuiDialogTreeComponent))]
public class DialogOptionSpacing : MonoBehaviour
{
	static readonly FieldInfo s_spacingField = typeof(GuiDialogTreeComponent).GetField("m_itemSpacing", BindingFlags.NonPublic | BindingFlags.Instance);

	GuiDialogTreeComponent m_gui = null;
	float m_baseSpacing = 0;
	float m_currentSpacing = 0;

	void Awake()
	{
		m_gui = GetComponent<GuiDialogTreeComponent>();
		if ( s_spacingField == null )
		{
			Debug.LogWarning("DialogOptionSpacing: GuiDialogTreeComponent has no m_itemSpacing field any more, so dialog option rows are not adjusted.");
			enabled = false;
			return;
		}
		m_baseSpacing = (float)s_spacingField.GetValue(m_gui);
		m_currentSpacing = m_baseSpacing;
	}

	void LateUpdate()
	{
		float extra = 0;
		if ( LanguageFonts.Current != null )
		{
			foreach ( QuestText text in GetComponentsInChildren<QuestText>(false) )
			{
				TextMesh mesh = text.GetComponent<TextMesh>();
				Renderer textRenderer = text.GetComponent<Renderer>();
				if ( mesh == null || textRenderer == null || mesh.font == null || mesh.font.fontSize <= 0 || string.IsNullOrEmpty(mesh.text) )
					continue;

				int lines = 1;
				foreach ( char c in mesh.text )
				{
					if ( c == '\n' )
						++lines;
				}
				int fontSize = mesh.fontSize > 0 ? mesh.fontSize : mesh.font.fontSize;
				// TextMesh draws a font pixel as a tenth of a unit at character size 1
				float lineHeight = mesh.font.lineHeight * ((float)fontSize / mesh.font.fontSize) * mesh.characterSize * 0.1f * mesh.lineSpacing * mesh.transform.lossyScale.y;
				float singleLine = textRenderer.bounds.size.y - (lines - 1) * lineHeight;
				extra = lineHeight - singleLine;
				break;
			}
		}

		float spacing = m_baseSpacing + extra;
		if ( Mathf.Approximately(spacing, m_currentSpacing) == false )
		{
			m_currentSpacing = spacing;
			s_spacingField.SetValue(m_gui, spacing);
		}
	}
}
