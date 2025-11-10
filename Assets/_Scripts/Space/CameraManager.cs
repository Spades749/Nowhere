using UnityEngine;
using Unity.Cinemachine;
using Cysharp.Threading.Tasks;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set; }

    #region Virtual Cameras
    [Header("Virtual Cameras")]
    [SerializeField] private CinemachineCamera spaceCamera;
    [SerializeField] private CinemachineCamera planetCamera;

    private CinemachineCamera currentCamera;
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
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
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

    private CinemachineCamera CreateSpaceCamera()
    {
        GameObject camObj = new GameObject("SpaceCamera");
        camObj.transform.SetParent(transform);

        CinemachineCamera vcam = camObj.AddComponent<CinemachineCamera>();

        LensSettings lens = vcam.Lens;
        lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
        lens.OrthographicSize = spaceZoomDefault;
        vcam.Lens = lens;

        var composer = camObj.AddComponent<CinemachinePositionComposer>();
        composer.Damping = new Vector3(1f, 1f, 0f);
        composer.CameraDistance = 10f;

        vcam.Priority.Value = 10;

        Debug.Log("Space camera created");
        return vcam;
    }

    private CinemachineCamera CreatePlanetCamera()
    {
        GameObject camObj = new GameObject("PlanetCamera");
        camObj.transform.SetParent(transform);

        CinemachineCamera vcam = camObj.AddComponent<CinemachineCamera>();

        LensSettings lens = vcam.Lens;
        lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
        lens.OrthographicSize = planetZoomDefault;
        vcam.Lens = lens;

        var composer = camObj.AddComponent<CinemachinePositionComposer>();
        composer.CameraDistance = 10f;
        composer.Damping = new Vector3(1f, 1f, 0f);

        vcam.Priority.Value = 10;

        Debug.Log("Planet camera created");
        return vcam;
    }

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
            {
                spaceTarget = shipController.transform;
            }
        }

        if (spaceTarget != null)
        {
            spaceCamera.Follow = spaceTarget;
            spaceCamera.LookAt = spaceTarget;
        }

        spaceCamera.gameObject.SetActive(true);
        spaceCamera.Priority.Value = 20;

        if (planetCamera != null)
        {
            planetCamera.Priority.Value = 5;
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
            {
                planetTarget = playerController.transform;
            }
        }

        if (planetTarget != null)
        {
            planetCamera.Follow = planetTarget;
            planetCamera.LookAt = planetTarget;
        }

        planetCamera.gameObject.SetActive(true);
        planetCamera.Priority.Value = 20;

        if (spaceCamera != null)
        {
            spaceCamera.Priority.Value = 5;
            spaceCamera.gameObject.SetActive(false);
        }

        currentCamera = planetCamera;
        Debug.Log("Switched to Planet Camera");
    }

    public void SetSpaceZoom(float zoom)
    {
        if (spaceCamera != null)
        {
            LensSettings lens = spaceCamera.Lens;
            lens.OrthographicSize = Mathf.Clamp(zoom, spaceZoomMin, spaceZoomMax);
            spaceCamera.Lens = lens;
        }
    }

    public void SetPlanetZoom(float zoom)
    {
        if (planetCamera != null)
        {
            LensSettings lens = planetCamera.Lens;
            lens.OrthographicSize = Mathf.Clamp(zoom, planetZoomMin, planetZoomMax);
            planetCamera.Lens = lens;
        }
    }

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
}