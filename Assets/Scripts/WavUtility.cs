using System;
using System.IO;
using UnityEngine;

public static class WavUtility
{
    public static void SaveAudioClipToWav(AudioClip clip, string filePath)
    {
        if (clip == null)
        {
            Debug.LogWarning("WavUtility: AudioClip is null.");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(filePath));

        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        byte[] wavData = ConvertAudioClipToWav(samples, clip.channels, clip.frequency);

        File.WriteAllBytes(filePath, wavData);

        Debug.Log("WAV saved to: " + filePath);
    }

    private static byte[] ConvertAudioClipToWav(float[] samples, int channels, int sampleRate)
    {
        int sampleCount = samples.Length;
        int byteCount = sampleCount * 2;

        byte[] wav = new byte[44 + byteCount];

        WriteString(wav, 0, "RIFF");
        WriteInt(wav, 4, 36 + byteCount);
        WriteString(wav, 8, "WAVE");

        WriteString(wav, 12, "fmt ");
        WriteInt(wav, 16, 16);
        WriteShort(wav, 20, 1);
        WriteShort(wav, 22, (short)channels);
        WriteInt(wav, 24, sampleRate);
        WriteInt(wav, 28, sampleRate * channels * 2);
        WriteShort(wav, 32, (short)(channels * 2));
        WriteShort(wav, 34, 16);

        WriteString(wav, 36, "data");
        WriteInt(wav, 40, byteCount);

        int offset = 44;

        for (int i = 0; i < sampleCount; i++)
        {
            float sample = Mathf.Clamp(samples[i], -1f, 1f);
            short intSample = (short)(sample * short.MaxValue);

            wav[offset++] = (byte)(intSample & 0xff);
            wav[offset++] = (byte)((intSample >> 8) & 0xff);
        }

        return wav;
    }

    public static AudioClip LoadWavFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogWarning("WavUtility: WAV file does not exist: " + filePath);
            return null;
        }

        byte[] fileBytes = File.ReadAllBytes(filePath);

        int channels = BitConverter.ToInt16(fileBytes, 22);
        int sampleRate = BitConverter.ToInt32(fileBytes, 24);
        int dataSize = BitConverter.ToInt32(fileBytes, 40);

        int sampleCount = dataSize / 2;
        float[] samples = new float[sampleCount];

        int offset = 44;

        for (int i = 0; i < sampleCount; i++)
        {
            short intSample = BitConverter.ToInt16(fileBytes, offset);
            samples[i] = intSample / 32768f;
            offset += 2;
        }

        int lengthSamples = sampleCount / channels;

        AudioClip clip = AudioClip.Create(
            Path.GetFileNameWithoutExtension(filePath),
            lengthSamples,
            channels,
            sampleRate,
            false
        );

        clip.SetData(samples, 0);

        return clip;
    }

    private static void WriteString(byte[] data, int offset, string value)
    {
        byte[] bytes = System.Text.Encoding.ASCII.GetBytes(value);
        Array.Copy(bytes, 0, data, offset, bytes.Length);
    }

    private static void WriteInt(byte[] data, int offset, int value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        Array.Copy(bytes, 0, data, offset, 4);
    }

    private static void WriteShort(byte[] data, int offset, short value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        Array.Copy(bytes, 0, data, offset, 2);
    }
}