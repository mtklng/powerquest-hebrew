using UnityEngine;
using System.Collections;
using PowerTools.Quest;
using PowerScript;
using static GlobalScript;

public class GuiToolbar : GuiScript<GuiToolbar>
{
	
	IEnumerator OnAnyClick( IGuiControl control )
	{

		yield return E.Break;
	}

	void Update()
	{
	}


	void OnPostRestore( int version )
	{	
	}


	void OnShow()
	{
		// Disable 'save' button in title screen
		if ( R.Current != null && R.Current.ScriptName.Contains("Title") )
			Button("Save").Clickable = false;
		else
			Button("Save").Clickable = true;
	}

	IEnumerator OnClickQuit( IGuiControl control )
	{
		
		// One SystemText.Localize per line, or Game Text Tools reads the three texts as one
		GuiPrompt.Script.Show(
			SystemText.Localize("לשמור ולצאת?", 44),
			SystemText.Localize("כן", 45),
			SystemText.Localize("ביטול", 46), ()=>
		{
			if ( R.Current != R.Title )
				E.Save(1,"Autosave");
		
			Application.Quit();
		});
		yield return E.Break;
	}

	IEnumerator OnClickOptions( IGuiControl control )
	{
		G.Options.Show();
		yield return E.Break;
	}

	IEnumerator OnClickSave( IGuiControl control )
	{
		GuiSave.Script.ShowSave();
		yield return E.Break;
	}

	IEnumerator OnClickRestore( IGuiControl control )
	{
		GuiSave.Script.ShowRestore();
		yield return E.Break;
	}
}
