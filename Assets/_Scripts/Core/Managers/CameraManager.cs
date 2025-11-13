using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set; }

    #region Virtual Cameras
    [Header("Virtual Cameras")]
    [SerializeField] private CinemachineVirtualCamera spaceCamera;
    [SerializeField] private CinemachineVirtualCamera planetCamera;
    private CinemachineVirtualCamera currentCamera;
    #endregion

    #region Camera Settings
    [Header("Space Camera Settings")]
    [SerializeField] private float spaceZoomMin = 5f;
    [SerializeField] private float spaceZoomMax = 20f;
    [SerializeField] private float spaceZoomDefault = 10f;

    [Header("Planet Camera Settings")]
    [SerializeField] private float planetZoomMin = 3f;
    [SerializeField] private float planetZoomMax = 8f;
    [SerializeField] private float planetZoomDefault = 5f;
    #endregion

    #region Target References
    private Transform spaceTarget;
    private Transform planetTarget;
    #endregion

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        InitializeCameras();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
        }
    }

    private void InitializeCameras()
    {
        if (spaceCamera == null)
        {
            spaceCamera = CreateSpaceCamera();
        }

        if (planetCamera == null)
        {
            planetCamera = CreatePlanetCamera();
        }

        spaceCamera.gameObject.SetActive(false);
        planetCamera.gameObject.SetActive(false);

        Debug.Log("CameraManager initialized");
    }

    #region Camera Creation

    private CinemachineVirtualCamera CreateSpaceCamera()
    {
        GameObject camObj = new GameObject("SpaceCamera");
        camObj.transform.SetParent(transform);
        camObj.transform.position = new Vector3(0, 0, -10f);

        var vcam = camObj.AddComponent<CinemachineVirtualCamera>();
        vcam.Priority = 20;

        vcam.m_Lens.OrthographicSize = spaceZoomDefault;
        vcam.m_Lens.NearClipPlane = -100f;
        vcam.m_Lens.FarClipPlane = 100f;

        var composer = camObj.AddComponent<CinemachineFramingTransposer>();
        composer.m_TrackedObjectOffset = Vector3.zero;
        composer.m_XDamping = 1f;
        composer.m_YDamping = 1f;

        if (Camera.main != null && Camera.main.GetComponent<CinemachineBrain>() == null)
            Camera.main.gameObject.AddComponent<CinemachineBrain>();

        Debug.Log("Space camera created");
        return vcam;
    }

    private CinemachineVirtualCamera CreatePlanetCamera()
    {
        GameObject camObj = new GameObject("PlanetCamera");
        camObj.transform.SetParent(transform);
        camObj.transform.position = new Vector3(0, 0, -10f);

        var vcam = camObj.AddComponent<CinemachineVirtualCamera>();
        vcam.Priority = 10;

        var composer = camObj.AddComponent<CinemachineFramingTransposer>();
        composer.m_TrackedObjectOffset = Vector3.zero;
        composer.m_XDamping = 1f;
        composer.m_YDamping = 1f;

        // Ajoute CinemachineBrain si n�cessaire
        if (Camera.main != null && Camera.main.GetComponent<CinemachineBrain>() == null)
            Camera.main.gameObject.AddComponent<CinemachineBrain>();

        Debug.Log("Planet camera created");
        return vcam;
    }

    #endregion

    private void OnGameStateChanged(GameManager.GameState newState)
    {
        switch (newState)
        {
            case GameManager.GameState.SpaceExploration:
                SwitchToSpaceCamera();
                break;
            case GameManager.GameState.PlanetExploration:
                SwitchToPlanetCamera();
                break;
        }
    }

    #region Camera Switching
    public void SwitchToSpaceCamera()
    {
        if (spaceCamera == null)
        {
            Debug.LogError("Space camera is null!");
            return;
        }

        if (spaceTarget == null)
        {
            var shipController = FindObjectOfType<ShipController>();
            if (shipController != null)
                spaceTarget = shipController.transform;
        }

        if (spaceTarget != null)
        {
            spaceCamera.Follow = spaceTarget;
            spaceCamera.LookAt = spaceTarget;
        }

        spaceCamera.gameObject.SetActive(true);
        spaceCamera.Priority = 20;

        if (planetCamera != null)
        {
            planetCamera.Priority = 5;
            planetCamera.gameObject.SetActive(false);
        }

        currentCamera = spaceCamera;
        Debug.Log("Switched to Space Camera");
    }

    public void SwitchToPlanetCamera()
    {
        if (planetCamera == null)
        {
            Debug.LogError("Planet camera is null!");
            return;
        }

        if (planetTarget == null)
        {
            var playerController = FindObjectOfType<PlayerController>();
            if (playerController != null)
                planetTarget = playerController.transform;
        }

        if (planetTarget != null)
        {
            planetCamera.Follow = planetTarget;
            planetCamera.LookAt = planetTarget;
        }

        planetCamera.gameObject.SetActive(true);
        planetCamera.Priority = 20;

        if (spaceCamera != null)
        {
            spaceCamera.Priority = 5;
            spaceCamera.gameObject.SetActive(false);
        }

        currentCamera = planetCamera;
        Debug.Log("Switched to Planet Camera");
    }
    #endregion

    #region Zoom
    public void SetSpaceZoom(float zoom)
    {
        if (spaceCamera != null)
        {
            spaceCamera.m_Lens.OrthographicSize = Mathf.Clamp(zoom, spaceZoomMin, spaceZoomMax);
        }
    }

    public void SetPlanetZoom(float zoom)
    {
        if (planetCamera != null)
        {
            planetCamera.m_Lens.OrthographicSize = Mathf.Clamp(zoom, planetZoomMin, planetZoomMax);
        }
    }
    #endregion

    #region Target Assignment
    public void SetSpaceTarget(Transform target)
    {
        spaceTarget = target;
        if (spaceCamera != null && currentCamera == spaceCamera)
        {
            spaceCamera.Follow = target;
            spaceCamera.LookAt = target;
        }
    }

    public void SetPlanetTarget(Transform target)
    {
        planetTarget = target;
        if (planetCamera != null && currentCamera == planetCamera)
        {
            planetCamera.Follow = target;
            planetCamera.LookAt = target;
        }
    }
    #endregion
}
