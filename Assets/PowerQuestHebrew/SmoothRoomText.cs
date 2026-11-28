using UnityEngine;
using PowerTools.Quest;

/// Put this on a QuestText that sits inside a room (for example the title screen's buttons).
///
/// PowerQuest draws a room through its pixel camera at the game's own resolution, so a smooth language font
/// (see LanguageFonts) comes out blocky there. While the current language uses a smooth font, this hands the text
/// to the gui camera, which draws at screen resolution, and keeps it over the same spot of the room.
/// In any other language the text stays in the room exactly as the prefab has it.
[RequireComponent(typeof(QuestText))]
public class SmoothRoomText : MonoBehaviour
{
	QuestText m_text = null;
	int m_roomLayer = 0;
	Vector3 m_localPosition = Vector3.zero;
	bool m_onGui = false;

	void Awake()
	{
		m_text = GetComponent<QuestText>();
		m_roomLayer = gameObject.layer;
		m_localPosition = transform.localPosition;
	}

	void LateUpdate()
	{
		LanguageFonts.Entry font = LanguageFonts.Current;
		bool smooth = font != null && font.m_smooth && PowerQuest.Exists && PowerQuest.Get.GetCameraGui() != null;
		if ( smooth == m_onGui )
		{
			// Outline copies are created after the text is first set, so they may still be on the old layer
			if ( m_onGui )
				SetLayer(LayerMask.NameToLayer("UI"));
			return;
		}

		m_onGui = smooth;
		if ( smooth )
		{
			Vector3 roomPosition = transform.parent != null ? transform.parent.TransformPoint(m_localPosition) : m_localPosition;
			SetLayer(LayerMask.NameToLayer("UI"));
			m_text.AttachTo((Vector2)roomPosition);
		}
		else
		{
			m_text.AttachTo(Vector2.zero); // lets go of the room position
			SetLayer(m_roomLayer);
			transform.localPosition = m_localPosition;
		}
	}

	void SetLayer(int layer)
	{
		if ( layer < 0 || gameObject.layer == layer && transform.childCount == 0 )
			return;
		foreach ( Transform child in GetComponentsInChildren<Transform>(true) )
		{
			if ( child.gameObject.layer != layer )
				child.gameObject.layer = layer;
		}
	}
}
