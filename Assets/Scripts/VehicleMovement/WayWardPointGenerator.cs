using UnityEngine;

public class WayWardPointGenerator: MonoBehaviour
{
    [SerializeField] private LayerMask interactiveLayer = 3;
    public GameObject pointPrefab;
    public PathFinder pathFinder;
    [SerializeField] private Camera cam;

    void Update()
    {
    
        if (Input.GetMouseButtonDown(0))
        {
            // 1. Создаём луч из камеры через позицию курсора


            Ray ray =cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // 2. Проверяем пересечение с объектами
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, interactiveLayer))
            {

               var point = Instantiate(pointPrefab, hit.point, Quaternion.identity);

                pathFinder.SetWayWardPoint(point.GetComponent<WayWardPoint>().WayWardPointPosition());

                  
                    //Debug.Log("Клик по координатам: " + hit.point);
                   
                
            }
        }
    }
}