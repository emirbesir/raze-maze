using UnityEngine;

public static class InputUtils
{
    private static Camera _mainCamera;

    public static Camera MainCamera
    {
        get
        {
            if (_mainCamera == null || !_mainCamera.gameObject.activeInHierarchy)
            {
                _mainCamera = Camera.main;
            }
            return _mainCamera;
        }
    }

    /// <summary>
    /// Clears cached references. Call on scene transitions if needed.
    /// </summary>
    public static void ClearCache()
    {
        _mainCamera = null;
    }
}

