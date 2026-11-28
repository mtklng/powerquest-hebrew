using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
using PowerTools;
using UnityEngine.Video;

namespace PowerTools.Quest
{

/// Functions/Properties added here are accessable from the 'E.' object in quest script
public partial interface IPowerQuest
{

}


public partial class PowerQuest
{
	
	//[Header("Videos")]
	[Tooltip("Add videos here, then play them with E.PlayVideo(\"MyVideo\");")]
	[SerializeField,HideInInspector] List<UnityEngine.Video.VideoClip> m_videos = null;

	VideoPlayer m_videoPlayer = null;

	public bool PrepareVideo(string videoClipName)
	{ 
		VideoClip clip = QuestUtils.FindByName(m_videos,videoClipName);
		if ( clip == null )
			return false;

		VideoPlayer video = VideoPlayer;
		if ( video == null )
			return false;

		video.clip = clip;
		video.Prepare();
		return true;
	}

	/// Starts playing the video with the specified name. First add them to the list of videos in PowerQuest. Returns true if succeded to play video.
	/// NB: Video position isn't saved.
	public bool PlayVideoBG(string videoClipName)
	{
		// Find clip in list and set in VideoPlayer
		
		VideoClip clip = QuestUtils.FindByName(m_videos,videoClipName);
		if ( clip == null )
			return false;

		VideoPlayer video = VideoPlayer;
		if ( video == null )
			return false;

		video.clip = clip;
		//video.Prepare();
		video.enabled = true;
		video.Play();
		return true;
	}
	
	/// Starts playing the video with the specified name. First add them to the list of videos in PowerQuest.
	/// Returns once the video has completed, or on mouse click if skippableAfterTime is greater than zero.
	public Coroutine PlayVideo(string videoClipName, float skippableAfterTime = -1) 
	{	
		return PowerQuest.Get.StartCoroutine(CoroutinePlayVideo(videoClipName, skippableAfterTime)); 
	}

	public bool VideoPlaying => m_videoPlayer != null && m_videoPlayer.isPlaying;	

	public void StopVideo()
	{ 
		if ( m_videoPlayer != null )
			m_videoPlayer.Stop();
	}

	public VideoPlayer VideoPlayer { get
	{
		if ( m_videoPlayer == null )
			m_videoPlayer = GetComponentInChildren<VideoPlayer>(true);		
		if ( m_videoPlayer == null )
			m_videoPlayer = SetupVideoPlayer();
		return m_videoPlayer;
	} }

	IEnumerator CoroutinePlayVideo(string videoClipName, float skippableAfterTime = -1) 
	{
		if ( PowerQuest.Get.GetSkippingCutscene() )
			yield break;
		
		if ( PlayVideoBG(videoClipName) == false )
			yield break;			
		
		VideoPlayer video = VideoPlayer;
		yield return PowerQuest.Get.WaitUntil( () => video.isPlaying ); // Wait until video starts playing
		if ( skippableAfterTime >= 0 )
			yield return PowerQuest.Get.Wait( skippableAfterTime );
		yield return PowerQuest.Get.WaitWhile( () => video.isPlaying || Application.isFocused == false, skippableAfterTime >= 0); // Wait until video stops playing
		video.Stop();		
		yield break;
	}


	VideoPlayer SetupVideoPlayer()
	{
		// Create new object for video player on UI layer
		GameObject vidGo = new GameObject("VideoPlayer", typeof(VideoPlayer));
		vidGo.layer = LAYER_UI;
		vidGo.transform.SetParent(transform);
		vidGo.transform.position = Vector3.zero;

		// Set up the video player component
		VideoPlayer player = vidGo.GetComponent<VideoPlayer>();
		player.playOnAwake = false;
		player.waitForFirstFrame = true;
		player.isLooping = false;
		player.skipOnDrop = true;
		player.renderMode = VideoRenderMode.CameraFarPlane;
		player.targetCamera = m_cameraGui;		
		player.targetCamera3DLayout = Video3DLayout.No3D;
		player.aspectRatio = VideoAspectRatio.FitHorizontally;
		player.audioOutputMode = VideoAudioOutputMode.Direct;
		player.SetDirectAudioVolume(0, Settings.Volume);
		return player;
	}

}

}
