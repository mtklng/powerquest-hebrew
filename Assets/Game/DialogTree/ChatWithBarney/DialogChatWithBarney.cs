using UnityEngine;
using System.Collections;
using PowerTools.Quest;
using PowerScript;
using static GlobalScript;

public class DialogChatWithBarney : DialogTreeScript<DialogChatWithBarney>
{
	public IEnumerator OnStart()
	{
		yield return C.WalkToClicked();
		C.FaceClicked();
		C.Barney.Face(C.Dave);
		yield return C.Barney.Say("מה יש?", 4);
		yield return E.Break;
		
	}

	public IEnumerator Option1( IDialogOption option )
	{
		yield return C.Dave.Say("מערה מגניבה", 20);
		yield return E.WaitSkip();
		yield return C.Barney.FaceUp();
		yield return E.WaitSkip();
		yield return C.Barney.Say("אהה", 5);
		yield return E.WaitSkip();
		yield return C.Barney.Face(C.Dave);
		yield return E.Break;
	}


	public IEnumerator Option2( IDialogOption option )
	{
		yield return C.Dave.Say("מה הקטע של היער הזה בכלל?", 21);
		yield return C.Barney.Say("מה זאת אומרת?", 6);
		
		// Here we start a seperate branch of dialog (about forests):
		// Turn off the main options
		OptionOff(1,2,3);
		OptionOff("bye");
		// Turn on the 'forest' branch options
		OptionOn("tree","leaf","forestdone");
		
		yield return E.Break;
		
	}


	public IEnumerator Option3( IDialogOption option )
	{
		yield return C.Dave.Say("באר יפה, אה?", 22);
		yield return C.Barney.Say("לא. אני שונא אותה. בוא לא נדבר עליה יותר אף פעם", 7);
		yield return C.Dave.Say("בסדר", 23);
		option.OffForever();
		yield return E.Break;
		
	}



	public IEnumerator OptionForestDone( IDialogOption option )
	{
		// Here we're returning from the 'forest' dialog branch to the main dialog
		
		// Turn off the 'forest' options
		OptionOff("tree","leaf","forestdone");
		
		// Turn on the main options. If they've had 'OptionOffForever' they wont turn on again.
		OptionOn(1,2,3);
		OptionOn("bye");
		
		// Only set the 'Forest' option as used (which changes the color) if all its child options have been used.
		Option(2).Used = Option("tree").Used && Option("leaf").Used;
		yield return E.Break;
		
	}


	public IEnumerator OptionTree( IDialogOption option )
	{
		yield return C.Dave.Say("העצים מגניבים", 24);
		yield return C.Barney.Say("אני מניח", 8);
		yield return E.Break;
		
	}


	public IEnumerator OptionLeaf( IDialogOption option )
	{
		yield return C.Dave.Say("אני אוהב את העלווה", 25);
		yield return C.Barney.Say("כן. זאת עלווה נעימה", 9);
		yield return E.Break;
		
	}

	public IEnumerator OptionBye( IDialogOption option )
	{
		yield return C.Dave.Say("נתראה!", 26);
		yield return E.WaitSkip();
		yield return C.Barney.FaceRight();
		yield return E.WaitSkip();
		yield return C.Barney.Say("שיהיה", 10);
		
		// Don't mark the 'end' option as used
		option.Used = false;
		
		// stop the dialog
		Stop();
	}
}
