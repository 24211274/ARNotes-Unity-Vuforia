using UnityEngine;
using Vuforia;

public class CameraHandWaveDetector : MonoBehaviour
{
    [Header("References")]
    public SmartReloadManager smartReloadManager;

    [Header("Motion Detection Settings")]
    public PixelFormat pixelFormat = PixelFormat.RGB888;
    public int sampleStep = 12;
    public int motionThreshold = 35;
    public float minMotionAmount = 0.015f;
    public float swipeDistanceThreshold = 0.25f;
    public float gestureCooldown = 1.2f;

    private byte[] previousPixels;
    private int previousWidth;
    private int previousHeight;

    private float motionStartX = -1f;
    private float lastMotionX = -1f;
    private float lastGestureTime = -10f;

    private bool isTrackingMotion = false;

    private void OnEnable()
    {
        VuforiaApplication.Instance.OnVuforiaStarted += OnVuforiaStarted;
    }

    private void OnDisable()
    {
        VuforiaApplication.Instance.OnVuforiaStarted -= OnVuforiaStarted;
    }

    private void OnVuforiaStarted()
    {
        bool success = VuforiaBehaviour.Instance.CameraDevice.SetFrameFormat(pixelFormat, true);
        Debug.Log("CameraHandWaveDetector frame format enabled: " + success);
    }

    private void Update()
    {
        if (smartReloadManager == null)
        {
            return;
        }

        if (!smartReloadManager.IsReloadPanelOpen())
        {
            ResetMotionTracking();
            return;
        }

        if (Time.time - lastGestureTime < gestureCooldown)
        {
            return;
        }

        Vuforia.Image image = VuforiaBehaviour.Instance.CameraDevice.GetCameraImage(pixelFormat);

        if (image == null)
        {
            return;
        }

        ProcessCameraImage(image);
    }

    private void ProcessCameraImage(Vuforia.Image image)
    {
        int width = image.Width;
        int height = image.Height;
        byte[] pixels = image.Pixels;

        if (pixels == null || pixels.Length == 0)
        {
            return;
        }

        if (previousPixels == null || previousWidth != width || previousHeight != height)
        {
            previousPixels = new byte[pixels.Length];
            System.Array.Copy(pixels, previousPixels, pixels.Length);
            previousWidth = width;
            previousHeight = height;
            return;
        }

        float motionX;
        float motionAmount;

        CalculateMotionCentroid(pixels, previousPixels, width, height, out motionX, out motionAmount);

        System.Array.Copy(pixels, previousPixels, pixels.Length);

        if (motionAmount < minMotionAmount)
        {
            if (isTrackingMotion)
            {
                EvaluateGesture();
            }

            ResetMotionTracking();
            return;
        }

        if (!isTrackingMotion)
        {
            isTrackingMotion = true;
            motionStartX = motionX;
            lastMotionX = motionX;
        }
        else
        {
            lastMotionX = motionX;
        }
    }

    private void CalculateMotionCentroid(
        byte[] currentPixels,
        byte[] previousPixels,
        int width,
        int height,
        out float normalizedMotionX,
        out float normalizedMotionAmount)
    {
        float weightedXSum = 0f;
        int changedCount = 0;
        int totalSamples = 0;

        int bytesPerPixel = 3;

        for (int y = 0; y < height; y += sampleStep)
        {
            for (int x = 0; x < width; x += sampleStep)
            {
                int index = (y * width + x) * bytesPerPixel;

                if (index + 2 >= currentPixels.Length || index + 2 >= previousPixels.Length)
                {
                    continue;
                }

                int currentGray =
                    (currentPixels[index] + currentPixels[index + 1] + currentPixels[index + 2]) / 3;

                int previousGray =
                    (previousPixels[index] + previousPixels[index + 1] + previousPixels[index + 2]) / 3;

                int difference = Mathf.Abs(currentGray - previousGray);

                totalSamples++;

                if (difference > motionThreshold)
                {
                    changedCount++;
                    weightedXSum += (float)x / width;
                }
            }
        }

        if (changedCount == 0)
        {
            normalizedMotionX = 0.5f;
            normalizedMotionAmount = 0f;
            return;
        }

        normalizedMotionX = weightedXSum / changedCount;
        normalizedMotionAmount = (float)changedCount / totalSamples;
    }

    private void EvaluateGesture()
    {
        float deltaX = lastMotionX - motionStartX;

        if (Mathf.Abs(deltaX) < swipeDistanceThreshold)
        {
            return;
        }

        lastGestureTime = Time.time;

        if (deltaX > 0)
        {
            Debug.Log("Camera hand wave detected: RIGHT");
            smartReloadManager.ShowNext();
        }
        else
        {
            Debug.Log("Camera hand wave detected: LEFT");
            smartReloadManager.ShowPrevious();
        }
    }

    private void ResetMotionTracking()
    {
        isTrackingMotion = false;
        motionStartX = -1f;
        lastMotionX = -1f;
    }
}