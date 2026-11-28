//#define ENABLE_REPEATS_LOGGING
//#define ENABLE_REPEATS_LOGGING_EX

using UnityEngine;
using PowerTools.Quest;
using System.Collections;

namespace PowerTools
{

public partial class SpriteAnim  
{
	static readonly string TAG_REPEATMIN = "AnimRepeatMin";
		
	int m_repeatMin = -1;
	int m_repeatRemaining = -1;
	float m_repeatFrame = 0;
	//float m_repeatTime = 0;
	AnimationClip m_repeatClip = null;

	void PrepareRepeats(AnimationClip anim)
	{
		// normalized length of 1 frame
		m_nFrame = 1f / (anim.frameRate * anim.length);		
		m_repeatClip = m_currAnim;
	}


	// Animation event handler
	//void AnimRepeatMin() { Debug.Log("zero"); AnimRepeatMin(0); }
	void AnimRepeatMin(int min)
	{
		// check if already repeating
		if ( m_repeatFrame > 0 )
			return;

		if ( m_repeatClip != m_currAnim )
			PrepareRepeats(m_currAnim);
			

		int eventFrame = Mathf.RoundToInt(Mathf.Repeat(NormalizedTime, 1f) / m_nFrame);

		float offset = Mathf.Repeat(NormalizedTime, 1f) - eventFrame * m_nFrame;
		
		var oldNormalizedTime = Mathf.Repeat(NormalizedTime, 1f);
		var time = Mathf.Max(0,Time);

		AnimationEvent animEvent = null;
		foreach (var ae in m_currAnim.events)
		{		
			// break once we find an anim event that's past the start time
			if ( ae.time > time )
				break;

			if (ae.functionName.EqualsIgnoreCase(TAG_REPEATMIN))
				animEvent = ae;
		}
		if ( animEvent == null )
		{ 
			Debug.LogWarning("Didn't find repeat min event");
			return;
		}
		//m_repeatTime = animEvent.time;
		m_repeatFrame = Mathf.RoundToInt((animEvent.time / m_currAnim.length) / m_nFrame);
		
		m_repeatMin = min;
		
		#if ENABLE_REPEATS_LOGGING_EX
		Debug.Log($"Repeat Min({m_repeatMin}) at {m_repeatFrame}");
		#endif
	} 

	void AnimRepeatMax(int max)
	{ 
		// do nothing if min not set
		if ( m_repeatFrame < 0 )
			return;

		// check if first time hit max
		if ( m_repeatRemaining < 0 )
		{
			m_repeatRemaining = Random.Range(m_repeatMin, max+1);
			#if ENABLE_REPEATS_LOGGING
			Debug.Log($"Repeat ({m_repeatMin} to {max}) times. Remaining: {m_repeatRemaining}." );
			#endif
		}
				
		--m_repeatRemaining;

		if ( m_repeatRemaining <= 0 )
		{ 
			// finished- reset and continue
			m_repeatMin = -1;
			m_repeatRemaining = -1;
			m_repeatFrame = -1;
			#if ENABLE_REPEATS_LOGGING
			Debug.Log($"Repeat Finished");
			#endif
			return;
		}
		
		
		int eventFrame = Mathf.RoundToInt(Mathf.Repeat(NormalizedTime, 1f) / m_nFrame);
		float offset = Mathf.Repeat(NormalizedTime, 1f) - eventFrame * m_nFrame;
		
		//SetTime(m_repeatTime);
		SetNormalizedTime(m_repeatFrame * m_nFrame + offset);
		m_animator.Update(0);
		
		#if ENABLE_REPEATS_LOGGING_EX
		Debug.Log($"... Repeating. {m_repeatRemaining} remaining. New Frame: {m_repeatFrame} New Time: {m_repeatFrame * m_nFrame + offset}");		
		#elif ENABLE_REPEATS_LOGGING
		Debug.Log($"... Repeating. {m_repeatRemaining} remaining");
		#endif

	}

	void AnimPauseFor(float time)
	{ 
		Pause();
		StartCoroutine(CoroutineUnPause(time));
	}
	void AnimPauseForMax(float maxTime)
	{ 
		Pause();
		StartCoroutine(CoroutineUnPause(Random.Range(0,maxTime)));
	}

	IEnumerator CoroutineUnPause(float time)
	{ 
		yield return new WaitForSeconds(time);
		Resume();
	}

	}

}
