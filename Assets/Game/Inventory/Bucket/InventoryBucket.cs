using UnityEngine;
using System.Collections;
using PowerTools.Quest;
using PowerScript;

public class InventoryBucket : InventoryScript<InventoryBucket>
{

	public IEnumerator OnLookAtInventory( IInventory thisItem )
	{
		yield return C.Display("זאת כוס כחולה", 5);
		yield return C.Display("כלומר... דלי", 6);
		yield return E.Break;
		
	}
}
