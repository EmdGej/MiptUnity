using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{

    Vector3 startPos;


    float startFov;

    Camera mainCamera;

    public float cameraSpeed;

    public float scrollSpeed;
    public GameManager gameManager;

    private float cameraMinRange = 1;

    private float cameraMaxRange;
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        mainCamera = GetComponent<Camera>();
        startFov = mainCamera.fieldOfView;
        cameraMaxRange = gameManager.yRange;
    }
    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");


        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if(!gameManager.IsPaused()) {
            transform.Translate(cameraSpeed * (Vector3.right * horizontalInput + Vector3.up * verticalInput) * Time.deltaTime);
            mainCamera.orthographicSize -= scrollSpeed * scrollInput * Time.deltaTime;
        }
        

        CheckBoundaries();
    }

    private void CheckBoundaries() {

        if(mainCamera.orthographicSize < cameraMinRange) {
            mainCamera.orthographicSize = cameraMinRange;
        }

        if(mainCamera.orthographicSize > cameraMaxRange) {
            mainCamera.orthographicSize = cameraMaxRange;
        }

        if(transform.position.x + mainCamera.orthographicSize*mainCamera.aspect > gameManager.xRange) {
            transform.position = new Vector3 (gameManager.xRange - mainCamera.orthographicSize*mainCamera.aspect, transform.position.y, transform.position.z);
        }
        if(transform.position.x - mainCamera.orthographicSize*mainCamera.aspect < -gameManager.xRange) {
            transform.position = new Vector3 (-gameManager.xRange + mainCamera.orthographicSize*mainCamera.aspect, transform.position.y, transform.position.z);
        }
        if(transform.position.y + mainCamera.orthographicSize > gameManager.yRange) {
            transform.position = new Vector3 (transform.position.x, -mainCamera.orthographicSize + gameManager.yRange, transform.position.z);
        }
        if(transform.position.y - mainCamera.orthographicSize < -gameManager.yRange) {
            transform.position = new Vector3 (transform.position.x, mainCamera.orthographicSize - gameManager.yRange, transform.position.z);
        }
    }

    public void ResetCamera() {
        mainCamera.fieldOfView = startFov;
        transform.position = startPos;
    }
}
