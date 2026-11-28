using System;
using System.IO;
using UnityEngine;

namespace PowerTools.Quest
{

/// Save file reading and writing for WebGL builds.
///
/// PowerQuest 0.20.13 compiles its own file strategy (SaveIoStrategyPC) only for
/// standalone and editor: see "#if UNITY_STANDALONE || UNITY_EDITOR" in QuestSaveManager.cs.
/// Everywhere else it compiles a stub that writes nothing and logs nothing, so in a
/// browser the Save menu says "Game Saved" while no save or settings file exists.
///
/// This strategy keeps the files in Application.persistentDataPath, which a browser backs
/// with IndexedDB. The web page has to set config.autoSyncPersistentDataPath = true
/// (Tools/pack_webgl.py does); without it the files last only until the page is closed.
public class SaveIoStrategyWebGL : ISaveIoStrategy
{
	string m_log = null;

	public string Log => m_log;
	public QuestSaveManager.eStatus Status => QuestSaveManager.eStatus.None;

	public string GetSaveDirectory() => Application.persistentDataPath + "/";

	// PowerQuest passes bare file names ("Save1.sav", "Settings.sav")
	string FullPath(string fileName) => GetSaveDirectory() + Path.GetFileName(fileName);

	public string[] ReadFileNames()
	{
		try
		{
			string directory = GetSaveDirectory();
			if ( Directory.Exists(directory) == false )
				return new string[]{};
			return Directory.GetFiles(directory, QuestSaveManager.FILE_NAME_WILDCARD);
		}
		catch ( Exception e )
		{
			m_log = "Reading save file names failed: " + e.Message;
			Debug.LogWarning(m_log);
			return new string[]{};
		}
	}

	/// Returns null when the file does not exist: PowerQuest reports that itself as "File not found".
	public byte[] ReadFromFile(string fileName)
	{
		string path = FullPath(fileName);
		if ( File.Exists(path) == false )
			return null;
		return File.ReadAllBytes(path);
	}

	public bool WriteToFile(string fileName, byte[] bytes)
	{
		try
		{
			Directory.CreateDirectory(GetSaveDirectory());
			File.WriteAllBytes(FullPath(fileName), bytes);
			return true;
		}
		catch ( Exception e )
		{
			m_log = "Writing " + fileName + " failed: " + e.Message;
			Debug.LogWarning(m_log);
			return false;
		}
	}

	public bool DeleteFile(string fileName)
	{
		string path = FullPath(fileName);
		if ( File.Exists(path) == false )
			return false;
		File.Delete(path);
		return true;
	}

	/// Runs after the first scene's Awake calls and before any Start. PowerQuest reads
	/// Settings.sav in its Start, so the strategy has to be in place by then.
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	static void Install()
	{
		if ( Application.platform != RuntimePlatform.WebGLPlayer )
			return;

		if ( PowerQuest.Exists == false )
		{
			Debug.LogWarning("SaveIoStrategyWebGL: PowerQuest was not created by the first scene, so saves stay disabled in this build.");
			return;
		}
		PowerQuest.Get.SetSaveIoStrategy(new SaveIoStrategyWebGL());
		Debug.Log("SaveIoStrategyWebGL: saves go to " + Application.persistentDataPath);
	}
}

}
