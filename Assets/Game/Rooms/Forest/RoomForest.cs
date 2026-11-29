using UnityEngine;
using System.Collections;
using PowerTools.Quest;
using PowerScript;
using static GlobalScript;

public class RoomForest : RoomScript<RoomForest>
{
	// This area is where you can put variables you want to use for game logic in your room
	
	// Here's an example variable, an integer which is used when clicking the sky.
	// The 'm_' at the start is just a naming convention so you can tell it's not just a 'local' variable
	int m_timesClickedSky = 0;
	
	// enums like this are a nice way of keeping track of what's happened in a room. eg. `E.Set(eThingsYouveDone.LoadedCrossbow)` or `if (E.At(eThingsYouveDone.Start) )...`
	public enum eThingsYouveDone { Start, InsultedChimp, EatenSandwich, LoadedCrossbow, AttackedFlyingNun, PhonedAlbatross }
	public eThingsYouveDone m_thingsDone = eThingsYouveDone.Start;
	
	public void OnEnterRoom()
	{
		// Put things here that you need to set up BEFORE the room fades in (but nothing "blocking")
		// Note, you can also just do this at the top of OnEnterRoomAfterFade
	}

	public IEnumerator OnEnterRoomAfterFade()
	{
		// Put things here that happen when you enter a room
		
		if ( FirstTimeVisited && EnteredFromEditor == false ) // Only run this part the first time you visit, and not when debugging
		{
			yield return E.WaitSkip();
			yield return C.Dave.Say("טוב, נראה לי שזה פרויקט ניסיון למשחק הרפתקאות...", 0);
			yield return C.Dave.WalkTo(Point("EntryWalk"));
			yield return C.Dave.Say("בהחלט נראה הרפתקני!", 1);
			Audio.PlayMusic("MusicExample");
			yield return E.WaitSkip();
			yield return C.Display("קליק שמאלי: ללכת, להשתמש\nקליק ימני: להסתכל", 0);
		}
		
		
		C.Dave.WalkToBG(Point("EntryWalk"));
		
		yield return E.Break;
	}

	public IEnumerator OnInteractHotspotForest( Hotspot hotspot )
	{
		// Here the player just walks to where the mouse is, rather than a particular walk-to point
		yield return C.Plr.WalkTo( E.GetMousePosition() );
		yield return C.Plr.FaceUp();
		
		yield return C.Dave.Say("אני לא עובר שם", 2);
		
		// Use to quickly check if something's been done before. See also E.FirstOccurrence(...)
		// The string "useForest" can be anything you want, as long as it's unique the the "occurrence'
		if ( E.Occurrence("useForest") == 2 )
		{
			yield return C.Dave.Say("בדיוק כמו בפעמיים הקודמות", 3);
		}
		
		yield return E.Break;
		
	}

	public IEnumerator OnInteractPropWell( Prop prop )
	{
		yield return C.WalkToClicked();
		yield return C.FaceClicked();
		E.StartCutscene();
		yield return E.WaitSkip();
		yield return C.Dave.Say("אני לא רואה כלום בבאר", 4);
		yield return E.WaitSkip();
		yield return C.Dave.Say("ואני בטוח לא יורד לשם", 5);
		yield return E.WaitSkip();
		yield return C.Barney.Face(C.Dave);
		yield return C.Barney.Say("נו בחייאת", 0);
		yield return C.Dave.Face(C.Barney);
		yield return C.Dave.Say("אממממ...", 6);
		yield return E.WaitSkip();
		yield return C.FaceClicked();
		yield return E.WaitSkip(1.0f);
		yield return C.Dave.Face(C.Barney);
		yield return E.WaitSkip();
		yield return C.FaceClicked();
		yield return E.WaitSkip(1.0f);
		yield return C.Dave.Face(C.Barney);
		yield return E.WaitSkip(1.0f);
		yield return C.Dave.Say("לא", 7);
		yield return E.WaitSkip();
		E.EndCutscene();
		
		yield return E.Break;
		
	}

	public IEnumerator OnInteractHotspotCave( Hotspot hotspot )
	{
		yield return C.WalkToClicked();
		yield return C.FaceClicked();
		yield return E.WaitSkip();
		yield return C.Dave.Say("אין מצב שאני נכנס לשם!", 8);
		yield return C.Dave.FaceDown();
		yield return E.WaitSkip();
		yield return C.Dave.Say("אולי יש שם חרקים", 9);
		yield return E.Break;
	}


	public IEnumerator OnInteractPropBucket( Prop prop )
	{
		yield return C.WalkToClicked();
		yield return C.FaceClicked();
		yield return C.Display("משה מתכופף ומרים את הדלי", 1);
		Audio.Play("Bucket");
		prop.Disable();
		I.Bucket.AddAsActive();
		yield return E.WaitSkip();
		yield return C.Plr.FaceDown();
		yield return C.Dave.Say("יששש! יש לי דלי!", 10);
		yield return E.WaitSkip();
		yield return C.Display("החפצים שלך נמצאים בחלק העליון של המסך", 2);
		
		yield return E.Break;
		
	}

	public IEnumerator OnUseInvPropWell( Prop prop, Inventory item )
	{
		// NB: You need to check they used the correct item!
		if ( item == I.Bucket )
		{ 
			yield return C.WalkToClicked();
			yield return C.FaceClicked();
			yield return C.Display("משה מוריד את הדלי למטה ואוסף קצת מי באר עסיסיים", 3);
			Globals.m_progressExample = eProgress.GotWater;
			yield return C.Dave.Say("יששש! פתרתי את החידה הממש קשה!", 11);
			yield return E.Wait(1);
			yield return C.Display("סוף", 4);
			yield return E.WaitSkip();
			yield return C.Dave.FaceDown();
			yield return E.WaitSkip();
			yield return C.Dave.Say("ישש!", 12);

			// Here we're setting a custom 'enum' so we could check it somewhere else to see if the player won yet
			Globals.m_progressExample = eProgress.WonGame; 		
		}
		yield return E.Break;
		
	}

	public IEnumerator OnInteractHotspotSky( Hotspot hotspot )
	{
		// Increment the room's variable
		m_timesClickedSky++;
		// Show some text including the variable. Use {braces} to include variables in text
		// A translated line cannot carry a C# {value}, so the number goes in through string.Format
		yield return C.Display( string.Format( SystemText.Localize("לחצת על השמיים: {0} פעמים", 2), m_timesClickedSky ) );
		
	}


	public IEnumerator OnLookAtHotspotForest( IHotspot hotspot )
	{
		yield return C.Dave.FaceUp();

		// YOu can use FirstLook, FirstUse, LookCount, and UseCount to change what happens on subsequent clicks
		if ( hotspot.FirstLook )
			yield return C.Dave.Say("נראה לי שאני לא עובר שם", 13);
		else 
			yield return C.Dave.Say("עדיין נראה לי שאני לא עובר שם", 14);
		yield return E.Break;
	}

	public IEnumerator OnEnterRegionCorner( IRegion region, ICharacter character )
	{
		// Here the player has entered a region. Regions can also just be used to scale or tint the character
		
		yield return E.WaitSkip();
		C.Dave.StopWalking();
		yield return E.WaitSkip();
		yield return C.Dave.FaceDown();
		yield return E.WaitSkip();
		yield return C.Dave.Say("הפינה הזאת עושה לי צמרמורת", 15);
		yield return E.WaitSkip(0.25f);
		yield return C.Barney.Face(C.Dave);
		yield return C.Barney.Say("כן, תתרחק מהפינה הזאת אחי, היא עושה Tint לצבע", 1);
		yield return E.WaitSkip(0.25f);
		yield return C.Dave.FaceUp();
		yield return C.Dave.Say("רעיון טוב, בוא נשנה את המאפיין Walkable שלה ל-false כדי שלא אחזור על הטעות הזאת", 16);
		yield return C.Plr.WalkTo(124, -67);
		
		// Setting a region's Walkable" as false will stop the player walking there
		Region("Corner").Walkable = false;
	}

	public IEnumerator OnLookAtPropWell( IProp prop )
	{
		yield return C.FaceClicked();
		yield return C.Dave.Say("וואי וואי וואי, איזה באר", 17);
		yield return E.Break;
	}


	IEnumerator OnInteractCharacterBarney( ICharacter character )
	{
		// You can add character interactions like this one to a room script
		
		// In that room, clicking the character will call the room script first
		// If the room script doesn't do anything, it will fall back to the Charcter Script
		
		// In this case you're haven't 'EatenSandwich', so nothing happens here,
		// and the OnInteract function in Barney's main script will be called instead
		if ( E.Reached(eThingsYouveDone.EatenSandwich) )
		{
			yield return C.Dave.Say("אכלתי את הסנדוויץ׳ שלך", 18);
			yield return C.Barney.Say("יא מפלצת", 2);
		}
		
		yield return E.Break;
	}
}
