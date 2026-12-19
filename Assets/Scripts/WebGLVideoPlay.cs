using System.IO;
using UnityEngine;
using UnityEngine.Video;

public class WebGLVideoPlay : MonoBehaviour
{
    [SerializeField] private string fileName = "news.mp4"; 

    private void Start()
    {
        VideoPlayer vp = GetComponent<VideoPlayer>();
        if (vp == null) return;

        vp.source = VideoSource.Url;
        vp.url = Path.Combine(Application.streamingAssetsPath, fileName);
        vp.isLooping = true;
        vp.Play();
    }
}