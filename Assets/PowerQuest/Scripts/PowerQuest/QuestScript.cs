using UnityEngine;
using System.Collections;
using PowerScript;
using System.Reflection;
using System.Runtime.Serialization;
namespace PowerTools.Quest
{

/// All quest object scripts inherit from this, it provides some convenient functions (along with the PowerScript namespace) 
[System.Serializable]
public partial class QuestScript
{	
	#region Functions: Static functions for convenience

	/// Access to [PowerQuest Engine functions](@ref IPowerQuest). Eg. `E.FadeIn();` `E.ChangeRoom(R.Kitchen);`
	protected static IPowerQuest E { get {return PowerQuest.Get as IPowerQuest; } }
	/// Access to [Cursor functions](@ref ICursor). eg. `Cursor.Hide();` `Cursor.PlayAnimation("Sparkle");`
	protected static ICursor Cursor { get {return PowerQuest.Get.Cursor; } }
	/// Access to [Camera functions](@ref ICamera). eg. `Camera.Shake(4);` `Camera.Zoom = 1.5f;`
	protected static ICamera Camera { get {return PowerQuest.Get.Camera; } }
	/// Access to [Settings](@ref QuestSettings). Eg. `Settings.Volume = 0.5f`
	protected static QuestSettings Settings { get {return PowerQuest.Get.Settings; } }

	/// Access to your [global script](@ref GlobalScript). Use this to access your own variables and functions in your globals script. Eg. `Globals.MyCustomFunction();`
	protected static GlobalScript Globals { get { return GlobalScript.Script; } }

	/// Get a hotspot in the current room. Shortcut to R.Current.GetHotspot(...). In the quest script editor, this is shortened to "H". Eg. `H.Tree`
	protected static IHotspot Hotspot(string name) { return PowerQuest.Get.GetCurrentRoom().GetHotspot(name); }

	/// Get a prop in the current room. Shortcut to R.Current.GetProp(...). In the quest script editor, this is shortened to "P". Eg. `P.Door.PlayAnimation("Open");`
	protected static IProp Prop(string name) { return PowerQuest.Get.GetCurrentRoom().GetProp(name); }

	/// Get a region in the current room. Shortcut to R.Current.GetRegion(...). In the quest script editor, this is shortened to "Regions". Eg. `Regions.Puddle`
	protected static IRegion Region(string name) { return PowerQuest.Get.GetCurrentRoom().GetRegion(name); }

	/// Get a point in the current room. Shortcut to R.Current.GetPoint(...). In the quest script editor, this is shortened to "Points". Eg. `Points.Entry`
	protected static Vector2 Point(string name) { return PowerQuest.Get.GetCurrentRoom().GetPoint(name); }

	#endregion
	#region Functions: Private utils

	[System.Runtime.Serialization.OnDeserializing]
	void CopyDefaults( System.Runtime.Serialization.StreamingContext sc )
	{
		QuestUtils.InitWithDefaults(this);
	}
	#endregion

}

}
