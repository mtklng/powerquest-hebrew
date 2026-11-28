using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using PowerTools.Quest;

/// Menu commands that wire the Hebrew support into a PowerQuest project's prefabs, so nobody has to do it by hand:
///
///  - the language list (Tools > Game Text Tools > Languages) gets a Hebrew entry marked right-to-left;
///  - the SystemText prefab gets a Language Fonts list with a font for Hebrew;
///  - the dialog tree gui's option text gets the helpers that right-align it and keep its rows apart;
///  - text that sits inside a room (a title screen's buttons) gets the helper that keeps a smooth font smooth.
///
/// Every step checks what is already there, so the commands are safe to run more than once.
public static class HebrewSetup
{
	const string MENU = "Tools/PowerQuest Hebrew/";
	const string LANGUAGE_CODE = "HE";
	const string LANGUAGE_NAME = "עברית"; // "Hebrew", in Hebrew
	const string FONT_NAME = "Heebo-Regular";

	[MenuItem(MENU + "Set up, with Hebrew as the language written in the scripts")]
	public static void SetUpHebrewFirst() { SetUp(true); }

	[MenuItem(MENU + "Set up, with Hebrew as a translation")]
	public static void SetUpHebrewAsTranslation() { SetUp(false); }

	/// Runs the whole setup and returns a line per step saying what it did
	public static string SetUp(bool hebrewFirst)
	{
		List<string> log = new List<string>();
		if ( EditorApplication.isPlaying )
		{
			log.Add("Stop the game first.");
		}
		else
		{
			SystemText systemText = FindSystemText(log);
			if ( systemText != null )
			{
				SetUpLanguage(systemText, hebrewFirst, log);
				SetUpFont(systemText, log);
				EditorUtility.SetDirty(systemText.gameObject);
				PrefabUtility.SavePrefabAsset(systemText.transform.root.gameObject);
			}
			SetUpDialogGui(log);
			SetUpRoomTexts(log);
			AssetDatabase.SaveAssets();
		}
		string result = string.Join("\n", log);
		Debug.Log("PowerQuest Hebrew setup:\n" + result);
		return result;
	}

	static SystemText FindSystemText(List<string> log)
	{
		foreach ( string guid in AssetDatabase.FindAssets("t:Prefab SystemText") )
		{
			GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
			SystemText text = prefab != null ? prefab.GetComponent<SystemText>() : null;
			if ( text != null )
				return text;
		}
		log.Add("No SystemText prefab found. Is PowerQuest set up in this project?");
		return null;
	}

	static void SetUpLanguage(SystemText systemText, bool hebrewFirst, List<string> log)
	{
		SerializedObject so = new SerializedObject(systemText);
		SerializedProperty languages = so.FindProperty("m_languages");

		int index = -1;
		for ( int i = 0; i < languages.arraySize; ++i )
		{
			if ( string.Equals(languages.GetArrayElementAtIndex(i).FindPropertyRelative("m_code").stringValue, LANGUAGE_CODE, System.StringComparison.OrdinalIgnoreCase) )
				index = i;
		}

		if ( index < 0 )
		{
			index = hebrewFirst ? 0 : languages.arraySize;
			languages.InsertArrayElementAtIndex(index);
			SerializedProperty added = languages.GetArrayElementAtIndex(index);
			added.FindPropertyRelative("m_code").stringValue = LANGUAGE_CODE;
			added.FindPropertyRelative("m_description").stringValue = LANGUAGE_NAME;
			added.FindPropertyRelative("m_customData").arraySize = 0;
			log.Add("Languages: added " + LANGUAGE_CODE + " at position " + (index + 1) + " of " + languages.arraySize + ".");
		}
		else if ( hebrewFirst && index != 0 )
		{
			languages.MoveArrayElement(index, 0);
			index = 0;
			log.Add("Languages: moved " + LANGUAGE_CODE + " to the first position. Text already translated keeps its old column order: export and import the text again.");
		}
		else
		{
			log.Add("Languages: " + LANGUAGE_CODE + " was already in the list.");
		}

		SerializedProperty data = languages.GetArrayElementAtIndex(index).FindPropertyRelative("m_customData");
		bool marked = false;
		for ( int i = 0; i < data.arraySize; ++i )
		{
			if ( string.Equals(data.GetArrayElementAtIndex(i).stringValue, RtlText.DATA_RTL, System.StringComparison.OrdinalIgnoreCase) )
				marked = true;
		}
		if ( marked == false )
		{
			data.InsertArrayElementAtIndex(data.arraySize);
			data.GetArrayElementAtIndex(data.arraySize - 1).stringValue = RtlText.DATA_RTL;
			log.Add("Languages: marked " + LANGUAGE_CODE + " as right-to-left (Custom Data \"" + RtlText.DATA_RTL + "\").");
		}
		so.ApplyModifiedPropertiesWithoutUndo();
	}

	static void SetUpFont(SystemText systemText, List<string> log)
	{
		LanguageFonts fonts = systemText.GetComponent<LanguageFonts>();
		if ( fonts == null )
		{
			fonts = systemText.gameObject.AddComponent<LanguageFonts>();
			log.Add("Fonts: added the Language Fonts list to " + systemText.name + ".");
		}

		SerializedObject so = new SerializedObject(fonts);
		SerializedProperty list = so.FindProperty("m_fonts");
		for ( int i = 0; i < list.arraySize; ++i )
		{
			if ( string.Equals(list.GetArrayElementAtIndex(i).FindPropertyRelative("m_languageCode").stringValue, LANGUAGE_CODE, System.StringComparison.OrdinalIgnoreCase) )
			{
				log.Add("Fonts: " + LANGUAGE_CODE + " already has a font entry; left as it is.");
				return;
			}
		}

		Font font = null;
		foreach ( string guid in AssetDatabase.FindAssets(FONT_NAME + " t:Font") )
		{
			font = AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(guid));
			if ( font != null )
				break;
		}

		list.InsertArrayElementAtIndex(list.arraySize);
		SerializedProperty entry = list.GetArrayElementAtIndex(list.arraySize - 1);
		entry.FindPropertyRelative("m_languageCode").stringValue = LANGUAGE_CODE;
		entry.FindPropertyRelative("m_font").objectReferenceValue = font;
		entry.FindPropertyRelative("m_smooth").boolValue = true;
		entry.FindPropertyRelative("m_resolutionScale").intValue = 4;
		// Heebo's letters and lines are larger than the template's pixel fonts at the same size
		entry.FindPropertyRelative("m_sizeScale").floatValue = 0.85f;
		entry.FindPropertyRelative("m_lineSpacingScale").floatValue = 0.8f;
		so.ApplyModifiedPropertiesWithoutUndo();
		log.Add(font != null
			? "Fonts: " + LANGUAGE_CODE + " is shown in " + font.name + "."
			: "Fonts: no font named " + FONT_NAME + " in the project. Drag a font with Hebrew letters into the " + LANGUAGE_CODE + " entry of Language Fonts on " + systemText.name + ".");
	}

	static void SetUpDialogGui(List<string> log)
	{
		int found = 0;
		foreach ( string guid in AssetDatabase.FindAssets("t:Prefab") )
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			if ( path.StartsWith("Assets/") == false )
				continue;
			GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
			GuiDialogTreeComponent gui = prefab != null ? prefab.GetComponentInChildren<GuiDialogTreeComponent>(true) : null;
			if ( gui == null )
				continue;
			++found;

			bool changed = false;
			if ( gui.GetComponent<DialogOptionSpacing>() == null )
			{
				gui.gameObject.AddComponent<DialogOptionSpacing>();
				changed = true;
			}
			// The option text the gui copies for every option
			GameObject optionText = new SerializedObject(gui).FindProperty("m_textInstance").objectReferenceValue as GameObject;
			if ( optionText == null )
			{
				log.Add("Dialog gui " + path + ": no option text is assigned, so it could not be right-aligned.");
			}
			else if ( optionText.GetComponent<RtlAlignText>() == null )
			{
				optionText.AddComponent<RtlAlignText>();
				changed = true;
			}

			if ( changed )
			{
				EditorUtility.SetDirty(prefab);
				PrefabUtility.SavePrefabAsset(prefab);
				log.Add("Dialog gui " + path + ": option list now follows the language's direction.");
			}
			else
			{
				log.Add("Dialog gui " + path + ": already set up.");
			}
		}
		if ( found == 0 )
			log.Add("No dialog tree gui found, so nothing was right-aligned.");
	}

	static void SetUpRoomTexts(List<string> log)
	{
		int added = 0;
		foreach ( string guid in AssetDatabase.FindAssets("t:Prefab") )
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			if ( path.StartsWith("Assets/") == false )
				continue;
			GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
			if ( prefab == null || prefab.GetComponent<RoomComponent>() == null )
				continue;
			bool changed = false;
			foreach ( QuestText text in prefab.GetComponentsInChildren<QuestText>(true) )
			{
				if ( text.GetComponent<SmoothRoomText>() == null )
				{
					text.gameObject.AddComponent<SmoothRoomText>();
					changed = true;
					++added;
				}
			}
			if ( changed )
			{
				EditorUtility.SetDirty(prefab);
				PrefabUtility.SavePrefabAsset(prefab);
			}
		}
		log.Add(added > 0 ? "Room texts: " + added + " text(s) inside rooms will be drawn smooth in a language with a smooth font." : "Room texts: nothing to add.");
	}
}
