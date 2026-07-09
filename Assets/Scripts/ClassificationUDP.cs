using UnityEngine;
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Newtonsoft.Json.Linq;

public class ClassificationUDPReceiver : MonoBehaviour
{
    public int port = 9092; // BEATs 분류 전용 포트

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

        Debug.Log($"Classification UDP Receiver started on port {port}");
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
                JArray top3arr = (JArray)o["top3"];

                if (top3arr != null && top3arr.Count > 0)
                {
                    string uiDisplayText = "";

                    for (int i = 0; i < top3arr.Count; i++)
                    {
                        string class_name = top3arr[i]["class_name"]?.ToString();
                        float confidence = (float)top3arr[i]["confidence"];
                        int rank = (int)top3arr[i]["rank"];

                        uiDisplayText += $"{rank}위: {class_name} ({confidence:F1}%)\n";
                    }
                    if (!string.IsNullOrEmpty(uiDisplayText))
                    {
                        TranscriptionDisplay.instance.UpdateIdentity(uiDisplayText);
                    }

                    //string class_name = o["class_name"]?.ToString();

                    //if (!string.IsNullOrEmpty(classname))
                    //{
                    //    TranscriptionDisplay.instance.UpdateIdentity(classname);
                    //}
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