using UnityEngine;

public class sliderMove : MonoBehaviour
{
    public Transform skeleton;
    private float sliderX;
    private float sliderY;
    private float sliderZ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        sliderX = skeleton.position.x;
        sliderY = skeleton.position.y;
        sliderZ = skeleton.position.z;
        transform.position = new Vector3(sliderX, sliderY, sliderZ);
    }
}
