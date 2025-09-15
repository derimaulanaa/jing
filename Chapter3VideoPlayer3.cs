using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Chapter3VideoPlayer3 : MonoBehaviour
{
    public string nextSceneName = "MainMenu";

    private VideoPlayer videoPlayer;
    private bool isSkipped = false;
    private bool isPrepared = false;

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        videoPlayer.loopPointReached += OnVideoEnd;
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.Prepare(); // Mulai mempersiapkan video
    }

    void OnPrepared(VideoPlayer vp)
    {
        isPrepared = true;
        videoPlayer.Play(); // Mainkan setelah siap
    }

    void Update()
    {
        if (!isPrepared || isSkipped) return;

        if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
        {
            SkipIntro();
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        if (!isSkipped)
        {
            LoadNextScene();
        }
    }

    void SkipIntro()
    {
        isSkipped = true;
        if (videoPlayer.isPlaying)
            videoPlayer.Stop();

        LoadNextScene();
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(16);
    }
}
