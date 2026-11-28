using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
using PowerTools;

/// Extension for nicer verion of "HandleInteract" etc
namespace PowerTools.Quest
{
	/// Functions/Properties added here are accessable from the 'Props.<name>.' object in quest script
	
	public partial interface IProp
	{			
		Coroutine OnInteract();
		Coroutine OnLookAt();
		Coroutine OnUseInv(IInventory item);
	}

	public partial class Prop
	{
		public Coroutine DoInteract() => PowerQuest.Get.HandleInteract(this);
		public Coroutine DoLookAt() => PowerQuest.Get.HandleLookAt(this);
		public Coroutine DoUseInv(IInventory item) => PowerQuest.Get.HandleInventory(this, item);	
		
		public Coroutine OnInteract() => PowerQuest.Get.HandleInteract(this);
		public Coroutine OnLookAt() => PowerQuest.Get.HandleLookAt(this);
		public Coroutine OnUseInv(IInventory item) => PowerQuest.Get.HandleInventory(this, item);	
	}

	public partial interface IHotspot
	{
		Coroutine OnInteract();
		Coroutine OnLookAt();
		Coroutine OnUseInv(IInventory item);
	}

	public partial class Hotspot
	{
		public Coroutine DoInteract() => PowerQuest.Get.HandleInteract(this);
		public Coroutine DoLookAt() => PowerQuest.Get.HandleLookAt(this);
		public Coroutine DoUseInv(IInventory item) => PowerQuest.Get.HandleInventory(this, item);	
		
		public Coroutine OnInteract() => PowerQuest.Get.HandleInteract(this);
		public Coroutine OnLookAt() => PowerQuest.Get.HandleLookAt(this);
		public Coroutine OnUseInv(IInventory item) => PowerQuest.Get.HandleInventory(this, item);	
	}

	public partial interface ICharacter
	{
		Coroutine OnInteract();
		Coroutine OnLookAt();
		Coroutine OnUseInv(IInventory item);	
	}

	public partial class Character
	{
		public Coroutine DoInteract() => PowerQuest.Get.HandleInteract(this);
		public Coroutine DoLookAt() => PowerQuest.Get.HandleLookAt(this);
		public Coroutine DoUseInv(IInventory item) => PowerQuest.Get.HandleInventory(this, item);		

		public Coroutine OnInteract() => PowerQuest.Get.HandleInteract(this);
		public Coroutine OnLookAt() => PowerQuest.Get.HandleLookAt(this);
		public Coroutine OnUseInv(IInventory item) => PowerQuest.Get.HandleInventory(this, item);				
	}
	
	public partial interface IInventory
	{	
		Coroutine OnInteract();
		Coroutine OnLookAt();
		Coroutine OnUseInv(IInventory item);
	}

	public partial class Inventory
	{
		public Coroutine DoInteract() => PowerQuest.Get.HandleInteract(this);
		public Coroutine DoLookAt() => PowerQuest.Get.HandleLookAt(this);
		public Coroutine DoUseInv(IInventory item) => PowerQuest.Get.HandleInventory(this, item);

		public Coroutine OnInteract() => PowerQuest.Get.HandleInteract(this);
		public Coroutine OnLookAt() => PowerQuest.Get.HandleLookAt(this);
		public Coroutine OnUseInv(IInventory item) => PowerQuest.Get.HandleInventory(this, item);
	}

	public partial interface IDialogTree
	{	
		Coroutine OnOption(string optionName);
		Coroutine OnOption(IDialogOption option);	
	}

	public partial class DialogTree
	{
		public Coroutine DoOption(string optionName) => PowerQuest.Get.HandleOption(this, optionName);
		public Coroutine DoOption(IDialogOption option) => PowerQuest.Get.HandleOption(this, option.ScriptName);	
		
		public Coroutine OnOption(string optionName) => PowerQuest.Get.HandleOption(this, optionName);
		public Coroutine OnOption(IDialogOption option) => PowerQuest.Get.HandleOption(this, option.ScriptName);	
	}
	
	public partial interface IDialogOption
	{
		Coroutine OnOption();
	}

	public partial class DialogOption
	{
		public Coroutine DoOption()
		{
			// Find who's option it is... slow and dumb ha ha
			DialogTree tree = PowerQuest.Get.GetDialogTrees_SaveFlagNotDirtied().Find(item=>item.Options.Exists(item=>item == this));
			return PowerQuest.Get.HandleOption(tree, this.ScriptName);
		} 
		
		public Coroutine OnOption()
		{
			// Find who's option it is... slow and dumb ha ha
			DialogTree tree = PowerQuest.Get.GetDialogTrees_SaveFlagNotDirtied().Find(item=>item.Options.Exists(item=>item == this));
			return PowerQuest.Get.HandleOption(tree, this.ScriptName);
		} 
	}
}



