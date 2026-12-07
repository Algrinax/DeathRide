using Unity.VisualScripting;
using UnityEngine;


public class PathFinder : MonoBehaviour
{
    private static Vector3 defaultVector =  new Vector3 (0, 0, -1);

    private static Vector3 axisVector = Vector3.up;
    private Vector3 pointPos;   
    private Vector3 normalizedVehicleVector = defaultVector;
    private Vector3 normalizedVectorToPoint;

    [SerializeField] private float acceptableAngle; // насколько от точки повернуться можно

    [SerializeField] private float acceptableDisposition; // насколько можно от точки сдвинуться
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CalculateCurrentVehicleVector();
        CalculateVectorToWayWardPoint();
        //Debug.DrawRay(transform.position, normalizedVehicleVector*100);

    }
    private void FixedUpdate()// тут мы считаем вектора в лайве
    {
       
    }

    public void SetWayWardPoint(Vector3 vector)
    {
        pointPos = vector;
    }
    public void CalculateVectorToWayWardPoint()
    {
        normalizedVectorToPoint = (pointPos - transform.position).normalized;
    }
    public float CalculateSignedAngle()
    {
        return Vector3.SignedAngle(normalizedVehicleVector, normalizedVectorToPoint,axisVector);
    }
    public Vector3 CalculateCurrentVehicleVector()
    {
        LocalVector lv= GetComponentInChildren<LocalVector>();

        Quaternion rot = Quaternion.Euler(lv.LocalVectorEuler());
        normalizedVehicleVector = (rot * defaultVector).normalized;
      
        return normalizedVehicleVector;

    }

    public WayWardEnum DefineRotation() // куда машинке поворачивать
    {

        float angle = CalculateSignedAngle();
        if(angle> 0 && Mathf.Abs(angle)>acceptableAngle) { return WayWardEnum.Right; }
        if(angle<0 && Mathf.Abs(angle)>acceptableAngle) { return WayWardEnum.Left; }
        return WayWardEnum.Neutral;
       
    }


  
    public WayWardEnum DefineAcceleration() // газовать или нет
        // для упрощения жизни себе и игроку представим что машинка ездить задом
        //не могет (так более предсказуемо)
    {
       

        if (( new Vector2(pointPos.x,pointPos.z) -  new Vector2(transform.position.x,transform.position.z)).magnitude > acceptableDisposition) {  return WayWardEnum.Gas; }
        else
        { return WayWardEnum.Stop; }
    }
}
