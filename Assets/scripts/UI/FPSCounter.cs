using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour
{
    public float timer, refresh, avgFramerate;
    public string display = "{0} FPS";
    public Text m_Text;
    public Text depthText;
    public GameObject spawn;
    public GameObject player;

    public void Start()
    {
        InvokeRepeating("SetDepth", 0f, 1f); ;  //co pół sekunde wywyołaj funkcje SetDepth
    }

    void Update()
    {
        float timelapse = Time.smoothDeltaTime;
        timer = timer <= 0 ? refresh : timer -= timelapse;
        if (timer <= 0) avgFramerate = (int)(1f / timelapse);
        m_Text.text = string.Format(display, avgFramerate.ToString());
    }

    public void SetDepth()//głębokość
    {
        depthText.text = "depth: " + Mathf.RoundToInt(
            player.transform.position.y - spawn.transform.position.y).ToString();

    }








}
