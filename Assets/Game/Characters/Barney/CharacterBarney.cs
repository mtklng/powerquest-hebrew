using UnityEngine;
using System.Collections;
using PowerTools.Quest;
using PowerScript;
using static GlobalScript;

public class CharacterBarney : CharacterScript<CharacterBarney>
{


	public IEnumerator OnInteract()
	{
		yield return C.FaceClicked();
		yield return C.Dave.Say("היי יוסי!", 19);
		yield return C.Barney.Face(C.Dave);
		yield return C.Barney.Say("כן?", 3);
		yield return C.WalkToClicked();
		D.ChatWithBarney.Start();
		Globals.m_spokeToBarney = true;
		yield return E.Break;
		
	}
}
