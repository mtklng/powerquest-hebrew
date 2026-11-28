using UnityEngine;

namespace PowerTools.Quest
{

/**
	Quest Mouse provides functions to access mouse input, while allowing the input system being used to change when necessary.

	eg. 
	if ( QuestMouse.LeftButtonUp )
		Display: The player left clicked.

	Advanced: 
	Use an alternative input system by implementing the IQuestMouseHandler function and calling QuestMouse.SetHandler<MyOwnInputSystem>();
		
*/
public static class QuestMouse
{
	static IQuestMouseHandler s_handler = new QuestMouseHandlerLegacy();
	
	/// Sets the mouse handler to the default (Unity's legacy input system)
	public static void SetHandlerToDefault() 
	{
		if ( s_handler is QuestMouseHandlerLegacy )
			return;
		s_handler = new QuestMouseHandlerLegacy(); 
	}
	/// Allows you to override the input system used for the mouse with a different IQuestMouseHandler
	public static void SetHandler<MOUSEHANDLER>() where MOUSEHANDLER : IQuestMouseHandler, new()
	{
		if ( s_handler is MOUSEHANDLER )
			return;
		s_handler = new MOUSEHANDLER(); 
	}

	public static IQuestMouseHandler Handler => s_handler;
		
	/// The current mouse position in pixel coordinates. (Read Only).
	public static Vector2 mousePosition => s_handler.mousePosition;
	/// The change in mouse position since last frame in pixel coordinates. (Unity 2022.2 and later only) (Read Only).
	public static Vector2 mousePositionDelta => s_handler.mousePositionDelta;
	/// The current mouse position scroll wheel offset (Read Only).
	public static Vector2 mouseScrollDelta => s_handler.mouseScrollDelta;
	/// Returns whether the given mouse button is held down.
	public static bool GetMouseButton(int button) => s_handler.GetMouseButton(button);
	/// Returns whether the given mouse button is pressed this frame.
	public static bool GetMouseButtonDown(int button) => s_handler.GetMouseButtonDown(button);
	/// Returns whether the given mouse button is released this frame.
	public static bool GetMouseButtonUp(int button) => s_handler.GetMouseButtonUp(button);
	
	/// The current mouse position in pixel coordinates. (Read Only).
	public static Vector2 Position => s_handler.mousePosition;
	/// The change in mouse position since last frame in pixel coordinates. (Unity 2022.2 and later only) (Read Only).
	public static Vector2 PositionDelta => s_handler.mousePositionDelta;
	/// The current mouse position scroll wheel offset (Read Only).
	public static Vector2 ScrollDelta => s_handler.mouseScrollDelta;

	/// Returns whether the given mouse button is held down.
	public static bool GetButton(int button) => s_handler.GetMouseButton(button);
	/// Returns whether the given mouse button is pressed this frame.
	public static bool GetButtonDown(int button) => s_handler.GetMouseButtonDown(button);
	/// Returns whether the given mouse button is released this frame.
	public static bool GetButtonUp(int button) => s_handler.GetMouseButtonUp(button);
	
	/// Returns whether the left mouse button is held down.
	public static bool LeftButton => s_handler.GetMouseButton(0);
	/// Returns whether the left mouse button was pressed this frame.
	public static bool LeftButtonDown => s_handler.GetMouseButtonDown(0);
	/// Returns whether the left mouse button was released this frame.
	public static bool LeftButtonUp => s_handler.GetMouseButtonUp(0);
	
	/// Returns whether the right mouse button is held down.
	public static bool RightButton => s_handler.GetMouseButton(1);
	/// Returns whether the right mouse button was pressed this frame.
	public static bool RightButtonDown => s_handler.GetMouseButtonDown(1);
	/// Returns whether the right mouse button was released this frame.
	public static bool RightButtonUp => s_handler.GetMouseButtonUp(1);
	
	/// Returns whether the middle mouse button is held down.
	public static bool MiddleButton => s_handler.GetMouseButton(2);
	/// Returns whether the middle mouse button was pressed this frame.
	public static bool MiddleButtonDown => s_handler.GetMouseButtonDown(2);
	/// Returns whether the middle mouse button was released this frame.
	public static bool MiddleButtonUp => s_handler.GetMouseButtonUp(2);
}

/// Implement this interface with your own and call QuestMouse.SetHandler<...>() to use it.
public interface IQuestMouseHandler
{ 
	Vector2 mousePosition {get;}
	Vector2 mousePositionDelta {get;}
	Vector2 mouseScrollDelta {get;}
	bool GetMouseButton(int button);
	bool GetMouseButtonDown(int button);
	bool GetMouseButtonUp(int button);
}

// A mouse handler that uses Unity's legacy input system
public class QuestMouseHandlerLegacy : IQuestMouseHandler
{ 
	public Vector2 mousePosition => Input.mousePosition;
	#if ( UNITY_2023_2_OR_NEWER )
	public Vector2 mousePositionDelta => Input.mousePositionDelta;
	#else 
	public Vector2 mousePositionDelta { get {Debug.LogAssertion("Error: Sorry, 'Input.mousePositionDelta' is not defined in this version of unity, you can't use it!"); return Vector2.zero;}}
	#endif
	public Vector2 mouseScrollDelta => Input.mouseScrollDelta;
	public bool GetMouseButton(int button) => Input.GetMouseButton(button);
	public bool GetMouseButtonDown(int button) => Input.GetMouseButtonDown(button);
	public bool GetMouseButtonUp(int button) => Input.GetMouseButtonUp(button);	
}

}