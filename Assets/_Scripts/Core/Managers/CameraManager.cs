using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set; }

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

    #region Virtual Cameras (Runtime)
    private CinemachineCamera spaceCamera;
    private CinemachineCamera planetCamera;
    private CinemachineCamera currentCamera;
    #endregion

    #region Target References
    private Transform spaceTarget;
    private Transform planetTarget;
    #endregion

    #region State
    private Camera mainCamera;
    private CinemachineBrain cinemachineBrain;
    private bool isInitializedForCurrentScene = false;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[CameraManager] Created in Bootstrap (DontDestroyOnLoad)");
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
            Debug.Log("[CameraManager] Subscribed to GameManager events");
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
            }
        }
    }

    private void OnGameStateChanged(GameManager.GameState newState)
    {
        Debug.Log($"[CameraManager] Received state change: {newState}");

        switch (newState)
        {
            case GameManager.GameState.SpaceExploration:
                InitializeForSpaceExploration().Forget();
                break;

            case GameManager.GameState.PlanetExploration:
                InitializeForPlanetExploration().Forget();
                break;

            case GameManager.GameState.MainMenu:
                CleanupCameras();
                break;
        }
    }

    #region Space Exploration Initialization

    private async UniTaskVoid InitializeForSpaceExploration()
    {
        Debug.Log("[CameraManager] Initializing for Space Exploration...");

        await WaitForMainCamera();

        if (spaceCamera == null)
        {
            spaceCamera = CreateSpaceCamera();
        }
        else
        {
            Debug.Log("[CameraManager] Reusing existing Space Camera");
        }

        await WaitForShipController();

        ActivateSpaceCamera();

        isInitializedForCurrentScene = true;
        Debug.Log("[CameraManager] Space Exploration initialization complete!");
    }

    private CinemachineCamera CreateSpaceCamera()
    {
        GameObject camObj = new GameObject("SpaceCamera_Runtime");
        camObj.transform.SetParent(transform);
        camObj.transform.position = new Vector3(0, 0, -10f);

        var vcam = camObj.AddComponent<CinemachineCamera>();

        vcam.Lens.OrthographicSize = spaceZoomDefault;
        vcam.Lens.NearClipPlane = -100f;
        vcam.Lens.FarClipPlane = 100f;

        var composer = camObj.AddComponent<CinemachinePositionComposer>();
        composer.TargetOffset = Vector3.zero;
        composer.Damping = new Vector3(1f, 1f, 0f);
        composer.CameraDistance = 10f;

        vcam.Priority.Value = 20;
        vcam.Priority.Enabled = false;

        camObj.SetActive(false);

        Debug.Log("[CameraManager] Space Camera created with CinemachinePositionComposer (V3)");
        return vcam;
    }

    private async UniTask WaitForShipController()
    {
        int maxAttempts = 50;
        int attempts = 0;

        while (attempts < maxAttempts)
        {
            var shipController = FindObjectOfType<ShipController>();
            if (shipController != null)
            {
                spaceTarget = shipController.transform;
                Debug.Log($"[CameraManager] ShipController found after {attempts} attempts at position {spaceTarget.position}");
                return;
            }

            attempts++;
            await UniTask.Delay(100);
        }

        Debug.LogError("[CameraManager] ShipController NOT FOUND after 5 seconds!");
    }

    private async Task ActivateSpaceCamera()
    {
        if (spaceCamera == null)
        {
            Debug.LogError("[CameraManager] Cannot activate Space Camera - it's null!");
            return;
        }

        if (spaceTarget != null)
        {
            spaceCamera.Follow = spaceTarget;
            spaceCamera.LookAt = spaceTarget;
            Debug.Log($"[CameraManager] Space Camera target set to: {spaceTarget.name} at {spaceTarget.position}");
        }
        else
        {
            Debug.LogError("[CameraManager] Cannot set target - spaceTarget is null!");
        }

        spaceCamera.gameObject.SetActive(true);
        spaceCamera.Priority.Value = 20;
        spaceCamera.Priority.Enabled = true;

        if (planetCamera != null)
        {
            planetCamera.gameObject.SetActive(false);
            planetCamera.Priority.Enabled = false;
        }

        currentCamera = spaceCamera;

        if (cinemachineBrain != null)
        {
            cinemachineBrain.enabled = false;
            cinemachineBrain.enabled = true;

            Debug.Log("[CameraManager] CinemachineBrain forced refresh");
        }

        await UniTask.DelayFrame(1);

        Debug.Log($"[CameraManager] Space Camera ACTIVATED:");
        Debug.Log($"  - Priority: {spaceCamera.Priority.Value}, Enabled: {spaceCamera.Priority.Enabled}");
        Debug.Log($"  - Follow: {spaceCamera.Follow?.name}, LookAt: {spaceCamera.LookAt?.name}");
        Debug.Log($"  - Camera Position: {spaceCamera.transform.position}");
        Debug.Log($"  - Active: {spaceCamera.gameObject.activeSelf}");

        if (cinemachineBrain != null)
        {
            var activeCamera = cinemachineBrain.ActiveVirtualCamera;
            Debug.Log($"  - CinemachineBrain Active Camera: {activeCamera?.Name ?? "NULL"}");
            Debug.Log($"  - Is Active Camera our SpaceCamera: {activeCamera == spaceCamera}");
        }
    }

    #endregion

    #region Planet Exploration Initialization

    private async UniTaskVoid InitializeForPlanetExploration()
    {
        Debug.Log("[CameraManager] Initializing for Planet Exploration...");

        await WaitForMainCamera();

        if (planetCamera == null)
        {
            planetCamera = CreatePlanetCamera();
        }

        await WaitForPlayerController();

        ActivatePlanetCamera();

        isInitializedForCurrentScene = true;
        Debug.Log("[CameraManager] Planet Exploration initialization complete!");
    }

    private CinemachineCamera CreatePlanetCamera()
    {
        GameObject camObj = new GameObject("PlanetCamera_Runtime");
        camObj.transform.SetParent(transform);
        camObj.transform.position = new Vector3(0, 0, -10f);

        var vcam = camObj.AddComponent<CinemachineCamera>();

        vcam.Lens.OrthographicSize = planetZoomDefault;

        var composer = camObj.AddComponent<CinemachinePositionComposer>();
        composer.TargetOffset = Vector3.zero;
        composer.Damping = new Vector3(1f, 1f, 0f);
        composer.CameraDistance = 10f;

        vcam.Priority.Value = 20;
        vcam.Priority.Enabled = false;

        camObj.SetActive(false);

        Debug.Log("[CameraManager] Planet Camera created with CinemachinePositionComposer (V3)");
        return vcam;
    }

    private async UniTask WaitForPlayerController()
    {
        int maxAttempts = 50;
        int attempts = 0;

        while (attempts < maxAttempts)
        {
            var playerController = FindObjectOfType<PlayerController>();
            if (playerController != null)
            {
                planetTarget = playerController.transform;
                Debug.Log($"[CameraManager] PlayerController found after {attempts} attempts");
                return;
            }

            attempts++;
            await UniTask.Delay(100);
        }

        Debug.LogError("[CameraManager] PlayerController NOT FOUND after 5 seconds!");
    }

    private void ActivatePlanetCamera()
    {
        if (planetCamera == null)
        {
            Debug.LogError("[CameraManager] Cannot activate Planet Camera - it's null!");
            return;
        }

        if (planetTarget != null)
        {
            planetCamera.Follow = planetTarget;
            planetCamera.LookAt = planetTarget;
            Debug.Log($"[CameraManager] Planet Camera target set to: {planetTarget.name}");
        }

        planetCamera.gameObject.SetActive(true);
        planetCamera.Priority.Value = 20;
        planetCamera.Priority.Enabled = true;

        if (spaceCamera != null)
        {
            spaceCamera.gameObject.SetActive(false);
            spaceCamera.Priority.Enabled = false;
        }

        currentCamera = planetCamera;
        Debug.Log($"[CameraManager] Planet Camera ACTIVATED (Priority: {planetCamera.Priority.Value})");
    }

    #endregion

    #region Utilities

    private async UniTask WaitForMainCamera()
    {
        int maxAttempts = 50;
        int attempts = 0;

        while (attempts < maxAttempts)
        {
            mainCamera = Camera.main;

            if (mainCamera != null)
            {
                cinemachineBrain = mainCamera.GetComponent<CinemachineBrain>();

                if (cinemachineBrain != null)
                {
                    Debug.Log($"[CameraManager] Main Camera and CinemachineBrain found after {attempts} attempts");
                    Debug.Log($"[CameraManager] CinemachineBrain Update Method: {cinemachineBrain.UpdateMethod}");
                    return;
                }

                Debug.LogWarning("[CameraManager] CinemachineBrain not found, adding it...");
                cinemachineBrain = mainCamera.gameObject.AddComponent<CinemachineBrain>();

                await UniTask.Delay(100);

                Debug.Log("[CameraManager] CinemachineBrain added successfully");
                return;
            }

            attempts++;
            await UniTask.Delay(100);
        }

        Debug.LogError("[CameraManager] Failed to find Main Camera after 5 seconds!");
    }

    private void CleanupCameras()
    {
        Debug.Log("[CameraManager] Cleaning up cameras for Main Menu");

        if (spaceCamera != null)
        {
            spaceCamera.gameObject.SetActive(false);
            spaceCamera.Priority.Enabled = false;
        }

        if (planetCamera != null)
        {
            planetCamera.gameObject.SetActive(false);
            planetCamera.Priority.Enabled = false;
        }

        spaceTarget = null;
        planetTarget = null;
        isInitializedForCurrentScene = false;
    }

    #endregion

    #region Public API

    public void SetSpaceZoom(float zoom)
    {
        if (spaceCamera != null)
        {
            spaceCamera.Lens.OrthographicSize = Mathf.Clamp(zoom, spaceZoomMin, spaceZoomMax);
        }
    }

    public void SetPlanetZoom(float zoom)
    {
        if (planetCamera != null)
        {
            planetCamera.Lens.OrthographicSize = Mathf.Clamp(zoom, planetZoomMin, planetZoomMax);
        }
    }

    public void SetSpaceTarget(Transform target)
    {
        spaceTarget = target;
        if (spaceCamera != null && currentCamera == spaceCamera)
        {
            spaceCamera.Follow = target;
            spaceCamera.LookAt = target;
            Debug.Log($"[CameraManager] Space target updated to: {target?.name}");
        }
    }

    public void SetPlanetTarget(Transform target)
    {
        planetTarget = target;
        if (planetCamera != null && currentCamera == planetCamera)
        {
            planetCamera.Follow = target;
            planetCamera.LookAt = target;
            Debug.Log($"[CameraManager] Planet target updated to: {target?.name}");
        }
    }

    #endregion
}