/* 
 * Experimenting with potential tween api
 * 
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PowerTools;

namespace PowerTools.Quest
{

public interface IQuestTween
{ 
	float Ratio {get;}
	void Update();
	bool Finished {get;}
	//void ApplyValue(Object obj);
}

public static class QuestTween
{
	public static QuestTweenFloat Start(float origin, float destination, float duration, eEaseCurve curve = eEaseCurve.Smooth)
	{
		QuestTweenFloat result = new QuestTweenFloat();
		//Debug.Log($"Tween start: {origin} -> {destination} over {duration}");
		result.Setup(origin,destination,duration,curve);
		return result;
	}

	public static QuestTweenVector2 Start(Vector2 origin, Vector2 destination, float duration, eEaseCurve curve = eEaseCurve.Smooth)
	{
		QuestTweenVector2 result = new QuestTweenVector2();
		//Debug.Log($"Tween start: {origin} -> {destination} over {duration}, curve {curve}");
		result.Setup(origin,destination,duration,curve);
		return result;
	}
	
	// Skips to the end of the tween and ends sets the passed in variable to null
	public static float Skip(float currentValue, ref QuestTweenFloat tween)
	{ 
		if ( tween != null ) tween.Duration = 0; 
		return Update(currentValue, ref tween);
	}

	// Skips to the end of the tween and ends sets the passed in variable to null
	public static Vector2 Skip(Vector2 currentValue, ref QuestTweenVector2 tween)
	{ 
		if ( tween != null ) tween.Duration = 0; 
		return Update(currentValue, ref tween);
	}
	
	// Updates the passed in tween, returning the value if it's changed. The passed in tween will be set null once its finished.
	// Eg. Alpha = QuestTween.Update(ref m_alphaTween, Alpha);
	public static float Update(float currentValue, ref QuestTweenFloat tween)
	{ 
		QuestTween<float> concreteTween = (QuestTween<float>)tween;
		var result = Update(currentValue, ref concreteTween);
		tween = (QuestTweenFloat)concreteTween;
		return result;
	}

	// Updates the passed in tween, returning the value if it's changed. The passed in tween will be set null once its finished.
	// Eg. Alpha = QuestTween.Update(ref m_alphaTween, Alpha);
	public static Vector2 Update(Vector2 currentValue, ref QuestTweenVector2 tween)
	{ 
		QuestTween<Vector2> concreteTween = (QuestTween<Vector2>)tween;
		var result = Update(currentValue, ref concreteTween);
		tween = (QuestTweenVector2)concreteTween;
		return result;
	}
		

	// Updates the passed in tween, returning the value if it's changed. The passed in tween will be set null once its finished.
	// Eg. Alpha = QuestTween.Update(ref m_alphaTween, Alpha);
	public static T Update<T>(T currentValue, ref QuestTween<T> tween)
	{ 
		if ( tween == null )
			return currentValue;
		
		T result = tween.UpdateValue();				
		//Debug.Log($"Tweening: {tween.Value:0.00} - {tween.Timer:0.00}/{tween.Duration:0.00} ({tween.Ratio:0.00}. Delta: {Time.deltaTime:0.00})" + (tween.Finished ? " Finished":""));
		if ( tween.Finished || PowerQuest.Get.GetSkippingCutscene() )
		{ 
			result = tween.End;
			tween = null;			
		}
		return result;
	}
}

[System.Serializable]
public abstract class QuestTween<T> : IQuestTween
{
	// These variables are saved.

	public float Timer = 0;
	public float Duration = 0;
	public eEaseCurve Curve = eEaseCurve.Linear;
	public T Start = default(T);
	public T End = default(T);
	//public string Property = string.Empty;	

	public void Setup(T origin, T destination, float duration, eEaseCurve curve = eEaseCurve.Smooth)
	{
		Curve = curve;
		Duration = duration;		
		Start = origin;
		End = destination;
	}

	/* Could have tween lib that sets properties automatically. Eg. 
	 *		QuestTween.Start( P.Blah, "Alpha", 0, 2.0f, eEaseCurve.Smooth );
	 *		QuestTween.Start( C.Dave, "TextOffset", 0, 2.0f, eEaseCurve.Smooth );
	 * 

	public void Setup(Object obj, string propertyName, T destination, float duration, eEaseCurve curve = eEaseCurve.Smooth)
	{
		Property = propertyName;
		Curve = curve;
		Duration = duration;		
		System.Reflection.PropertyInfo pi = obj.GetType().GetProperty(Property);				
		Start = (T)(pi.GetValue( obj ));
		End = destination;
	}

	public void ApplyValue(Object obj)
	{
		System.Reflection.PropertyInfo pi = obj.GetType().GetProperty(Property);		
		pi.SetValue( obj, Value );		
	}
	/**/

	public float Ratio => QuestUtils.Ease(Timer/Duration, Curve);

	public abstract T Value{get;}
	public bool Finished => Timer >= Duration;	
	
	public void Update() { Timer += Mathf.Min(1f/30f, UnityEngine.Time.deltaTime); }

	// Updates timer, returning value
	public T UpdateValue() { Update(); return Value; }

	
	/* Just messing with API ideas here
	public void Testing()
	{ 	
		
		E.StartTween( P.Blah, "Alpha", 0, 2.0f, eEaseCurve.Smooth );
		E.StartTween( C.Dave, "TextOffset", 0, 2.0f, eEaseCurve.Smooth );
			

		// In to start:
		E.StartTween( "myAlpha", .1f, .6f, 2.0f, eEaseCurve.Smooth );


		// in update
		P.Blah.Alpha = E.GetTweenValue("blahTween");
		
		// could do it always?

	}
	*/
}

[System.Serializable]
public class QuestTweenFloat : QuestTween<float> { public override float Value => Mathf.Lerp(Start,End,Ratio); }
[System.Serializable]
public class QuestTweenVector2 : QuestTween<Vector2> { public override Vector2 Value => Vector2.Lerp(Start,End,Ratio); }


}
