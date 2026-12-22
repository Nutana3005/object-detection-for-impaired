using UnityEngine;

public class ObstacleDetector : MonoBehaviour
{
     [Header("Environment")]
    public EnvironmentScanner environmentScanner;
    [Header("Detection Settings")]
    public float detectionDistance = 3f;
    public float sideAngle = 30f;
    public float closeDistance = 1f;

    [Header("Floor Settings")]
    public float minimumObstacleHeight = 0.15f;

    [Header("Audio")]
    public AudioSource audioSource;

    public AudioClip obstacleAhead;
    public AudioClip obstacleLeft;
    public AudioClip obstacleRight;
    public AudioClip obstacleVeryClose;

    [Header("Audio Settings")]
    public float directionChangeDelay = 1f;

    private Camera playerCamera;

    private string currentDirection = "";
    private string lastSpokenDirection = "";

    private bool closeWarningPlayed = false;

    private float nextDirectionAudioTime = 0f;

    void Start()
    {
        playerCamera = GetComponentInChildren<Camera>();

        if (playerCamera == null)
        {
            Debug.LogError("No Camera found inside PlayerFPS!");
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.spatialBlend = 0f;
        }
    }

   void Update()
{
    if (environmentScanner == null)
        return;

    if (!environmentScanner.IsScanCompleted())
        return;

    DetectObstacles();
}

    bool IsValidObstacle(RaycastHit hit)
{
    // Ignore the floor and other horizontal surfaces.
    if (Vector3.Dot(hit.normal, Vector3.up) > 0.8f)
    {
        return false;
    }

    // Ignore very small objects.
    if (hit.collider.bounds.size.y < minimumObstacleHeight)
    {
        return false;
    }

    return true;
}
    void DetectObstacles()
    {
        if (playerCamera == null)
            return;

        Vector3 origin = playerCamera.transform.position;

        // =========================
        // CENTER
        // =========================

        RaycastHit centerHit;

        bool centerDetected = Physics.Raycast(
            origin,
            playerCamera.transform.forward,
            out centerHit,
            detectionDistance
        );

        if (centerDetected && !IsValidObstacle(centerHit))
        {
            centerDetected = false;
        }

        // =========================
        // LEFT
        // =========================

        Vector3 leftDirection =
            Quaternion.Euler(0, -sideAngle, 0) *
            playerCamera.transform.forward;

        RaycastHit leftHit;

        bool leftDetected = Physics.Raycast(
            origin,
            leftDirection,
            out leftHit,
            detectionDistance
        );

        if (leftDetected && !IsValidObstacle(leftHit))
        {
            leftDetected = false;
        }

        // =========================
        // RIGHT
        // =========================

        Vector3 rightDirection =
            Quaternion.Euler(0, sideAngle, 0) *
            playerCamera.transform.forward;

        RaycastHit rightHit;

        bool rightDetected = Physics.Raycast(
            origin,
            rightDirection,
            out rightHit,
            detectionDistance
        );

        if (rightDetected && !IsValidObstacle(rightHit))
        {
            rightDetected = false;
        }

        // =========================
        // FIND CLOSEST OBSTACLE
        // =========================

        float closestDistance = detectionDistance;

        string closestDirection = "";

        if (centerDetected && centerHit.distance < closestDistance)
        {
            closestDistance = centerHit.distance;
            closestDirection = "CENTER";
        }

        if (leftDetected && leftHit.distance < closestDistance)
        {
            closestDistance = leftHit.distance;
            closestDirection = "LEFT";
        }

        if (rightDetected && rightHit.distance < closestDistance)
        {
            closestDistance = rightHit.distance;
            closestDirection = "RIGHT";
        }

        // =========================
        // NO OBSTACLE
        // =========================

        if (closestDirection == "")
        {
            currentDirection = "";
            lastSpokenDirection = "";
            closeWarningPlayed = false;

            return;
        }

        currentDirection = closestDirection;

        Debug.Log(
            "Obstacle | Direction: " +
            currentDirection +
            " | Distance: " +
            closestDistance.ToString("F2") +
            " m"
        );

        // =========================
        // VERY CLOSE
        // =========================

        if (closestDistance <= closeDistance)
        {
            if (!closeWarningPlayed)
            {
                if (audioSource.isPlaying)
                {
                    audioSource.Stop();
                }

                PlayAudio(obstacleVeryClose);

                closeWarningPlayed = true;
            }

            return;
        }

        // Player moved away
        if (closestDistance > closeDistance)
        {
            closeWarningPlayed = false;
        }

        // =========================
        // FIRST DETECTION
        // =========================

        if (lastSpokenDirection == "")
        {
            if (Time.time >= nextDirectionAudioTime)
            {
                PlayDirectionalAudio(currentDirection);

                lastSpokenDirection = currentDirection;

                nextDirectionAudioTime =
                    Time.time + directionChangeDelay;
            }

            return;
        }

        // =========================
        // DIRECTION CHANGED
        // =========================

        if (currentDirection != lastSpokenDirection)
        {
            if (Time.time >= nextDirectionAudioTime)
            {
                if (audioSource.isPlaying)
                {
                    return;
                }

                PlayDirectionalAudio(currentDirection);

                lastSpokenDirection = currentDirection;

                nextDirectionAudioTime =
                    Time.time + directionChangeDelay;
            }
        }
    }

    // =========================
    // DIRECTIONAL AUDIO
    // =========================

    void PlayDirectionalAudio(string direction)
    {
        if (direction == "CENTER")
        {
            PlayAudio(obstacleAhead);
        }
        else if (direction == "LEFT")
        {
            PlayAudio(obstacleLeft);
        }
        else if (direction == "RIGHT")
        {
            PlayAudio(obstacleRight);
        }
    }

    // =========================
    // PLAY AUDIO
    // =========================

    void PlayAudio(AudioClip clip)
    {
        if (audioSource == null)
        {
            Debug.LogWarning("Audio Source is missing!");
            return;
        }

        if (clip == null)
        {
            Debug.LogWarning("Audio clip is not assigned!");
            return;
        }

        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        audioSource.PlayOneShot(clip);
    }

    // =========================
    // DEBUG RAYS
    // =========================

    void OnDrawGizmos()
    {
        if (playerCamera == null)
            return;

        Gizmos.color = Color.red;

        // Center
        Gizmos.DrawRay(
            playerCamera.transform.position,
            playerCamera.transform.forward * detectionDistance
        );

        // Left
        Vector3 leftDirection =
            Quaternion.Euler(0, -sideAngle, 0) *
            playerCamera.transform.forward;

        Gizmos.DrawRay(
            playerCamera.transform.position,
            leftDirection * detectionDistance
        );

        // Right
        Vector3 rightDirection =
            Quaternion.Euler(0, sideAngle, 0) *
            playerCamera.transform.forward;

        Gizmos.DrawRay(
            playerCamera.transform.position,
            rightDirection * detectionDistance
        );
    }
}