using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using PowerTools.Quest;
using PowerTools;
using UnityEditor.Experimental.SceneManagement;
using System.Text.RegularExpressions;

namespace PowerTools.Quest
{

[CanEditMultipleObjects]
[CustomEditor(typeof(CharacterPreview))]
public class CharacterPreviewEditor : Editor 
{
	//float m_oldYPos = float.MaxValue;
	
	//[SerializeField]PowerSprite m_spriteComponent = null;
	[SerializeField] string[] m_animNames = null;
	[SerializeField] CharacterComponent m_characterCached = null;
	[SerializeField] List<Sprite> m_sprites = new List<Sprite>();


	public override void OnInspectorGUI()
	{
		CharacterPreview preview = (CharacterPreview)target;
		if ( preview == null )
			return;
		CharacterComponent charComponent = preview.Character;		
		
		bool newCharacter = false;
		if ( m_characterCached != charComponent )
		{
			newCharacter = true;
			CreateAnimNamesList();
			m_characterCached = charComponent;
		}

		if ( charComponent != null )
		{
			if ( GUILayout.Button("Find Character in Project") )
			{
				EditorGUIUtility.PingObject(charComponent.gameObject);
			}
			if ( GUILayout.Button("Edit Character Prefab") )
			{ 
				Selection.activeObject = charComponent.gameObject;
				EditorGUIUtility.PingObject(charComponent.gameObject);
				AssetDatabase.OpenAsset(QuestEditorUtils.GetPrefabParent(charComponent.gameObject,true));
			}	
		}
		
		//
		// Sprite/facing 
		//	
		if ( charComponent != null )
		{		
			EditorGUI.BeginChangeCheck();
			EditorGUILayout.Space();
			GUILayout.Label($"Preview Anim", EditorStyles.boldLabel);
			//EditorGUILayout.Space();
			EditorGUILayout.BeginHorizontal();
			//EditorGUILayout.LabelField("Anim", GUILayout.Width(35));
			// Dropdown for anim
			{	
				int index = System.Array.FindIndex(m_animNames,item => IsString.EqualIgnoreCase(item, preview.Anim) );					
				if ( index < 0 || index >= m_animNames.Length) 
					index = 0;
				int newIndex = EditorGUILayout.Popup(index,m_animNames);
				if ( newIndex > 0 )
					preview.Anim=m_animNames[newIndex];
			}
			//preview.Anim = EditorGUILayout.TextField(preview.Anim);
			preview.Face = (eFace)EditorGUILayout.EnumPopup((System.Enum)preview.Face);

			EditorGUILayout.EndHorizontal();
			//EditorGUILayout.PropertyField( serializedObject.FindProperty("m_face") );
			if ( EditorGUI.EndChangeCheck() )
			{
				//serializedObject.ApplyModifiedProperties();	
				UpdateSprite();
			}
			
			GUILayout.BeginHorizontal();
			if ( GUILayout.Button("Select Importer") )
				QuestEditorUtils.SelectImporter( charComponent.gameObject, charComponent.GetData() );
			if ( GUILayout.Button("Edit Source Art") )
				QuestEditorUtils.OpenImporterSourceArt( charComponent.gameObject, charComponent.GetData() );
			GUILayout.EndHorizontal();
						
			EditorGUILayout.Space();			

		}
		
		//
		// Position
		//
		if ( charComponent != null )
		{
			EditorGUILayout.Space();
			GUILayout.Label($"Position: {preview.transform.position.x:0}, {preview.transform.position.y:0}", EditorStyles.boldLabel);
		
			// script
			EditorGUILayout.Space();
			EditorGUILayout.BeginHorizontal();
			GUILayout.Label("Script:");
			string function = $"C.{charComponent.GetData().ScriptName}.Show({preview.transform.position.x:0}, {preview.transform.position.y:0}, eFace.{preview.Face});"; 
			GUILayout.TextField(function);
			//if ( GUILayout.Button($"Copy '{function}' to clipboard") )
			if ( GUILayout.Button($"Copy to clipboard", EditorStyles.miniButton) )
			{
				EditorGUIUtility.systemCopyBuffer = function;
				Debug.Log($"Copied script to clipboard");
			}
			EditorGUILayout.EndHorizontal();

			// Set position thing
			bool isCharacterStartingPos = Vector2.Distance( charComponent.GetData().Position, preview.transform.position) < 1f;
			bool wasCharacterStartingPos = isCharacterStartingPos;
			
			EditorGUI.BeginDisabledGroup(isCharacterStartingPos);
			//if ( GUILayout.Toggle(isCharacterStartingPos,"Start Character at this Position") )
			if ( GUILayout.Button($"Start {charComponent.GetData().ScriptName} at ({preview.transform.position.x:0}, {preview.transform.position.y:0})") )
			{
				if ( isCharacterStartingPos == false )
				{
					charComponent.GetData().Position = preview.transform.position;
					EditorUtility.SetDirty(charComponent);
				}
				/*
				Selection.activeObject = charComponent;
				EditorGUIUtility.PingObject(charComponent);
				AssetDatabase.OpenAsset(QuestEditorUtils.GetPrefabParent(charComponent.gameObject,true));
				*/
			}
			EditorGUI.EndDisabledGroup();
		}
		EditorGUILayout.Space();
		
			
		DrawDefaultInspector();

		if ( newCharacter )
			UpdateSprite();
	}

	void CreateAnimNamesList()
	{
		List<string> animNames = new List<string>();
		animNames.Add("<None>");

		CharacterPreview preview = (CharacterPreview)target;
		if ( preview == null )
		{
			m_animNames = animNames.ToArray();
			return;
		}
		CharacterComponent charComponent = preview.Character;
	
		GameObject prefabGO = QuestEditorUtils.GetPrefabParent(charComponent.gameObject,true);
		CharacterComponent charPrefab = null;
		if ( prefabGO != null ) 
			charPrefab = prefabGO.GetComponent<CharacterComponent>();
		if ( charPrefab != null )
		{
			string path = AssetDatabase.GetAssetPath(prefabGO);		
			List<Sprite> spritesList = CreateCharacterSpriteList( Path.GetDirectoryName(path) );
			spritesList.ForEach( item =>
			{				
				// Add name with stripped R,L,U,D,UR,UL,DR,UL					
				string anim = item.name;
				int underIndex = item.name.IndexOf('_');
				if ( underIndex > 0 )
					anim = anim.Substring(0,underIndex);
					
				int sublen = anim.Length-1;
				char lastC = anim[sublen];
				if ( lastC=='R' || lastC=='L' )
					sublen--;
				lastC = anim[sublen];
				if ( lastC=='U' || lastC=='D' )
					sublen--;
				bool foundNonDirectional = false;
				if ( sublen != anim.Length-1 )	
				{
					anim = anim.Substring(0,sublen+1);
					if ( animNames.Contains(anim) == false )
					{
						animNames.Add( anim); 
					}
					foundNonDirectional = true;
				}
				// Add the directional name if no non-directional found
				if ( foundNonDirectional == false )
					animNames.Add(anim); 
			});
			
		}
		m_animNames = animNames.ToArray();
	}


	void UpdateSprite()
	{		
		CharacterPreview preview = (CharacterPreview)target;
		if ( preview == null || m_characterCached == null )
			return;
		
		// Find list of sprites in folder
		GameObject gameObject = m_characterCached.gameObject;
		if ( gameObject != null )
			gameObject = QuestEditorUtils.GetPrefabParent(gameObject, true);
		string path = AssetDatabase.GetAssetPath(gameObject);		

		m_sprites = CreateCharacterSpriteList( Path.GetDirectoryName(path) );
			//m_sprites.Sort();
		
		string animName = m_characterCached.FindDirectionalAnimationName(preview.Face, preview.Anim, out bool flip, out eFace animFacing);		
		if ( IsString.Valid(animName) )
			preview.GetComponent<SpriteRenderer>().flipX = flip;
		
		Sprite sprite = null;
		Regex regex = null;
		if ( IsString.Valid(animName) )
			regex = new Regex("^"+animName+"_0",RegexOptions.Compiled);
		else
			regex = new Regex("^"+preview.Anim+"[UD]?[RL]?_0",RegexOptions.Compiled);
			
		//Regex regex = new Regex("^"+animName_0",RegexOptions.Compiled);
		sprite = m_sprites.Find( item=>regex.IsMatch(item.name) );
		if ( sprite == null )
			return;
		PowerSprite spriteComponent = preview.GetComponent<PowerSprite>();
		if ( spriteComponent != null)
			spriteComponent.Sprite = sprite;
	}

	static List<Sprite> CreateCharacterSpriteList(string path)
	{
		List<Sprite> list = new List<Sprite>();
		if ( AssetDatabase.IsValidFolder(path) == false  )
			return null;

		string[] assets = AssetDatabase.FindAssets("t:sprite", new string[]{path});
		for (int i = 0; i < assets.Length; ++i)
		{		    
			Sprite clip = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(assets[i]));
			if ( clip != null && clip.name.EndsWith("_0"))
				list.Add( clip );
		}
		return list;
	}


	/*
	public void OnSceneGUI()
	{		
		CharacterComponent component = (CharacterComponent)target;
		QuestClickableEditorUtils.OnSceneGUI( component, component.GetData(),false );
		
		if ( component.GetData().EditorGetSolid() )
		{
			Handles.color = Color.yellow;
			Vector2[] points = component.CalcSolidPoly();		
			Vector2 pos = component.transform.position;
			for (int i = 0; i < points.Length; i++)
				Handles.DrawLine( pos+points[i], pos+(points[(i + 1) % points.Length]) );
		}
	}*/


}

}
