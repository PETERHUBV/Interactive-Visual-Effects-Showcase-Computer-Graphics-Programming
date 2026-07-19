using UnityEngine;

public class QuitButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Thank You");
    }
        // Update is called once per frame
        void Update()
    {
        
    }
}
