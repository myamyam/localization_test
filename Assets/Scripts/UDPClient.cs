using UnityEngine;
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Newtonsoft.Json.Linq;
using UnityEngine.Android;

public class UDPReceiver : MonoBehaviour
{
    [Header("Network Settings")]
    public string serverIP = "192.168.0.32"; // PC의 IP (필요시)
    public int port = 9090;               // 데이터를 받을 포트

    private UdpClient client;
    private IPEndPoint remoteEndPoint;
    private Thread receiveThread;

    // 메인 스레드로 데이터를 넘기기 위한 버퍼
    private string lastReceivedPacket = "";
    private bool hasNewData = false;

    void Start()
    {
        // 서버 모드(포트 열기)로 시작
        remoteEndPoint = new IPEndPoint(IPAddress.Any, port);
        client = new UdpClient(port);

        // 성능을 위해 수신은 별도 스레드에서 진행
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();

        Debug.Log($"UDP Receiver started on port {port}");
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
            catch (Exception e)
            {
                Debug.LogError($"UDP Receive Error: {e.Message}");
            }
        }
    }

    void Update()
    {
        // 새로운 데이터가 있으면 시각화 스크립트로 전달
        if (hasNewData)
        {
            ArrowLocalization.instance.ProcessLocalizationData(lastReceivedPacket);

            hasNewData = false;
        }
    }

    void OnApplicationQuit()
    {
        if (receiveThread != null) receiveThread.Abort();
        if (client != null) client.Close();
    }
}