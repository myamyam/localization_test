using UnityEngine;
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Newtonsoft.Json.Linq;

public class TranscriptionUDPReceiver : MonoBehaviour
{
    public string serverIP = "192.168.0.32"; // PC의 IP (필요시)
    public int port = 9091; // 텍스트 전용 포트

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
                // JSON에서 text 필드만 추출하여 화면에 표시
                JObject o = JObject.Parse(lastReceivedPacket);
                string text = o["text"]?.ToString();

                if (!string.IsNullOrEmpty(text))
                {
                    TranscriptionDisplay.instance.DisplaySimpleText(text);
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
