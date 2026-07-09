using UnityEngine;
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Newtonsoft.Json.Linq;

public class TranscriptionUDPReceiver : MonoBehaviour
{
    public int port = 9091; // 의성어 전사 전용 포트

    private UdpClient client;
    private IPEndPoint remoteEndPoint;
    private Thread receiveThread;
    private string lastReceivedPacket = "";
    private bool hasNewData = false;

    void Start()
    {
        remoteEndPoint = new IPEndPoint(IPAddress.Any, port);
        client = new UdpClient(port);

        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();

        Debug.Log($"Transcription UDP Receiver started on port {port}");
    }

    private void ReceiveData()
    {
        while (true)
        {
            try
            {
                byte[] data = client.Receive(ref remoteEndPoint);
                lastReceivedPacket = Encoding.UTF8.GetString(data);
                hasNewData = true;
            }
            catch (Exception e) { Debug.LogError($"UDP Error: {e.Message}"); }
        }
    }

    void Update()
    {
        if (hasNewData)
        {
            try
            {
                JObject o = JObject.Parse(lastReceivedPacket);
                string text = o["caption"]?.ToString();

                if (!string.IsNullOrEmpty(text))
                {
                    // UI 컴포넌트의 Transcription 영역만 업데이트
                    TranscriptionDisplay.instance.UpdateTranscription(text);
                }
            }
            catch (Exception e) { Debug.LogWarning("JSON Error: " + e.Message); }

            hasNewData = false;
        }
    }

    void OnApplicationQuit()
    {
        if (receiveThread != null) receiveThread.Abort();
        if (client != null) client.Close();
    }
}