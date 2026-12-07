using UnityEngine;

public class MontageRotate : MonoBehaviour
{

    [SerializeField] private float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(ChangeScenes.instance.gameMode == GameMode.Montage && Input.GetKey(KeyCode.Mouse1)) 
        {
       
            transform.Rotate( new Vector3(0,Input.GetAxis("Mouse Y"),0) * Time.unscaledDeltaTime * -speed);

        }



    }
}
