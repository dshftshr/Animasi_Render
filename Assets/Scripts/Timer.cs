using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float WaitSec = 20f; 
    private int WaitSecInt;
    
    private TextMeshProUGUI text; 
    
    private bool isTimerRunning = true; 

    private void Start()
    {
        text = GameObject.Find("Timer2").GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (isTimerRunning)
        {
            if (WaitSec > 0)
            {
                WaitSec -= Time.deltaTime;
                WaitSecInt = (int)WaitSec;

                if (text != null)
                {
                    text.text = WaitSecInt.ToString();
                }
                else
                {
                    Debug.LogWarning("Komponen teks tidak ditemukan!");
                }
            }
            else
            {
                WaitSec = 0; 
                isTimerRunning = false; 

                if (text != null)
                {
         
                    text.text = "Waktu Selesai"; 
                }
                
       
            }
        }
    }
}