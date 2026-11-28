using UnityEngine;
using PowerTools.Quest;

/// Put this on a left-aligned QuestText (for example the option text of the dialog tree gui).
/// While the current language is right-to-left it right-aligns the text and moves it to the right edge of its wrap width.
/// Sprites nested under the text (the option's bullet marker) move to the mirrored side.
/// In any other language everything sits where the prefab put it.
[RequireComponent(typeof(TextMesh))]
public class RtlAlignText : MonoBehaviour
{
	TextMesh m_mesh = null;
	QuestText m_text = null;
	float m_baseX = 0;
	TextAnchor m_baseAnchor = TextAnchor.UpperLeft;
	TextAlignment m_baseAlignment = TextAlignment.Left;
	SpriteRenderer[] m_sprites = null;
	float[] m_spriteBaseX = null;

	void Awake()
	{
		m_mesh = GetComponent<TextMesh>();
		m_text = GetComponent<QuestText>();
		m_baseX = transform.localPosition.x;
		m_baseAnchor = m_mesh.anchor;
		m_baseAlignment = m_mesh.alignment;
		m_sprites = GetComponentsInChildren<SpriteRenderer>(true);
		m_spriteBaseX = new float[m_sprites.Length];
		for ( int i = 0; i < m_sprites.Length; ++i )
			m_spriteBaseX[i] = m_sprites[i].transform.localPosition.x;
	}

	// LateUpdate, because the dialog tree gui puts its options back in place in every Update
	void LateUpdate()
	{
		bool rtl = RtlText.IsRtlLanguage;
		float width = m_text != null ? m_text.GetWrapWidth() : 0;

		TextAnchor anchor = m_baseAnchor;
		TextAlignment alignment = m_baseAlignment;
		if ( rtl )
		{
			// The left anchors are 0, 3 and 6; the matching right anchors are two further on
			if ( (int)m_baseAnchor % 3 == 0 )
				anchor = (TextAnchor)((int)m_baseAnchor + 2);
			if ( m_baseAlignment == TextAlignment.Left )
				alignment = TextAlignment.Right;
		}
		if ( m_mesh.anchor != anchor )
			m_mesh.anchor = anchor;
		if ( m_mesh.alignment != alignment )
			m_mesh.alignment = alignment;

		Vector3 position = transform.localPosition;
		float x = rtl ? m_baseX + width : m_baseX;
		if ( position.x != x )
		{
			position.x = x;
			transform.localPosition = position;
		}

		for ( int i = 0; i < m_sprites.Length; ++i )
		{
			if ( m_sprites[i] == null )
				continue;
			Vector3 spritePosition = m_sprites[i].transform.localPosition;
			float spriteX = rtl ? -m_spriteBaseX[i] : m_spriteBaseX[i];
			if ( spritePosition.x != spriteX )
			{
				spritePosition.x = spriteX;
				m_sprites[i].transform.localPosition = spritePosition;
			}
		}
	}
}
