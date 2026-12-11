using System.Collections;
using UnityEngine;

public class CutsceneController : MonoBehaviour
{
    [System.Serializable]
    public class Shot
    {
        public Camera camera;
        public Vector3 startingPosition;
        public Vector3 startingRotation;
        public Vector3 endingPosition;
        public Vector3 endingRotation;
        [Min(0f)] public float movementDuration;
    }

    [SerializeField] private Shot[] shots;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Behaviour[] playerControls;

    private bool playerCameraWasEnabled;

    private void Start()
    {
        StartCoroutine(PlayCutscene());
    }

    private IEnumerator PlayCutscene()
    {
        SetPlayerControls(false);

        if (playerCamera != null)
        {
            playerCameraWasEnabled = playerCamera.enabled;
            playerCamera.enabled = false;
        }

        if (shots != null)
        {
            for (int i = 0; i < shots.Length; i++)
            {
                Shot shot = shots[i];
                if (shot == null)
                {
                    continue;
                }

                SetActiveCamera(shot.camera);

                if (shot.camera != null && shot.movementDuration > 0f)
                {
                    yield return MoveCamera(shot);
                }

                while (!Input.anyKeyDown)
                {
                    yield return null;
                }

                yield return null;
            }
        }

        SetActiveCamera(null);

        if (playerCamera != null)
        {
            playerCamera.enabled = playerCameraWasEnabled;
        }

        SetPlayerControls(true);
    }

    private IEnumerator MoveCamera(Shot shot)
    {
        Transform cameraTransform = shot.camera.transform;
        Quaternion startingRotation = Quaternion.Euler(shot.startingRotation);
        Quaternion endingRotation = Quaternion.Euler(shot.endingRotation);
        float elapsedTime = 0f;

        cameraTransform.position = shot.startingPosition;
        cameraTransform.rotation = startingRotation;

        while (elapsedTime < shot.movementDuration)
        {
            float progress = Mathf.Clamp01(elapsedTime / shot.movementDuration);
            cameraTransform.position = Vector3.Lerp(shot.startingPosition, shot.endingPosition, progress);
            cameraTransform.rotation = Quaternion.Slerp(startingRotation, endingRotation, progress);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        cameraTransform.position = shot.endingPosition;
        cameraTransform.rotation = endingRotation;
    }

    private void SetActiveCamera(Camera activeCamera)
    {
        if (shots == null)
        {
            return;
        }

        foreach (Shot shot in shots)
        {
            if (shot == null || shot.camera == null)
            {
                continue;
            }

            bool isActiveCamera = shot.camera == activeCamera;
            shot.camera.gameObject.SetActive(isActiveCamera);
            shot.camera.enabled = isActiveCamera;
        }
    }

    private void SetPlayerControls(bool enabled)
    {
        if (playerControls == null)
        {
            return;
        }

        foreach (Behaviour control in playerControls)
        {
            if (control != null)
            {
                control.enabled = enabled;
            }
        }
    }
}
