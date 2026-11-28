//#define ENABLE_SUBLOOPS_LOGGING

using PowerTools.Quest;
using UnityEngine;

namespace PowerTools
{

public partial class SpriteAnim  
{
	static readonly string TAG_SUBLOOP = "AnimSubloop";

	BagOf<int> m_bagOfSubloops = null;
	AnimationClip m_subloopClip = null;

	//bool m_ignoreNextSubloop = false;
	float m_nFrame = 0.1f;

	void PrepareSubloops(AnimationClip anim)
	{
		if ( m_bagOfSubloops == null )
			m_bagOfSubloops = new BagOf<int>();
		m_bagOfSubloops.Clear();
		
		// normalized length of 1 frame
		m_nFrame = 1f / (anim.frameRate * anim.length);
		
		foreach (var ae in anim.events)
		{
			if (ae.functionName.EqualsIgnoreCase(TAG_SUBLOOP))
			{
				int count = ae.intParameter;
				if (count == 0) count = 1; // Treating undefined int parameter as 1
				
				var eventFrame = Mathf.RoundToInt((ae.time / anim.length) / m_nFrame);

				m_bagOfSubloops.Put(eventFrame, count);

				#if ENABLE_SUBLOOPS_LOGGING
					Debug.Log($"{anim.name}: +subloop @ {eventFrame}");
				#endif
			}
		}

		m_subloopClip = m_currAnim;
		//m_ignoreNextSubloop = true;
	}

	// Animation event handler
	void AnimSubloop()
	{
		if ( m_subloopClip != m_currAnim )
			PrepareSubloops(m_currAnim);

		int eventFrame = Mathf.RoundToInt(Mathf.Repeat(NormalizedTime, 1f) / m_nFrame);
		float offset = Mathf.Repeat(NormalizedTime, 1f) - eventFrame * m_nFrame;
		
		var oldNormalizedTime = NormalizedTime;
		SetNormalizedTime(m_bagOfSubloops.Draw() * m_nFrame + offset);
		
		m_animator.Update(0);
		
		#if ENABLE_SUBLOOPS_LOGGING
			Debug.Log($"{m_currAnim.name}: reached subloop @ {(oldNormalizedTime % 1):0.0000}, skipping to {NormalizedTime}");
		#endif
	} 
	
}

}
