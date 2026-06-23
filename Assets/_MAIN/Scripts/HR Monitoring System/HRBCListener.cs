using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HRBCListener : SingletonMonoBehaviour<HRBCListener>
{
    public bool isScanningDevices = false;
    public bool isListening = false;
    
    public Text deviceScanButtonText;
    public Text deviceScanStatusText;
    public GameObject deviceScanResultProto;
    
    public Button listenButton;
    public Text hrOutputText;
    public Text errorText;

    Transform scanResultRoot;
    public string selectedDeviceId;
    Dictionary<string, Dictionary<string, string>> devices = new Dictionary<string, Dictionary<string, string>>();
    string lastError;

    const string targetServiceUuid = "0000180d-0000-1000-8000-00805f9b34fb";
    const string targetCharacteristicUuid = "00002a37-0000-1000-8000-00805f9b34fb";

    // Start is called before the first frame update
    void Start()
    {
        scanResultRoot = deviceScanResultProto.transform.parent;
        deviceScanResultProto.transform.SetParent(null);
    }

    // Update is called once per frame
    void Update()
    {
        BleApi.ScanStatus status;
        if (isScanningDevices)
        {
            BleApi.DeviceUpdate res = new BleApi.DeviceUpdate();
            do
            {
                status = BleApi.PollDevice(ref res, false);
                if (status == BleApi.ScanStatus.AVAILABLE)
                {
                    if (!devices.ContainsKey(res.id))
                        devices[res.id] = new Dictionary<string, string>() {
                            { "name", "" },
                            { "isConnectable", "False" }
                        };
                    if (res.nameUpdated)
                        devices[res.id]["name"] = res.name;
                    if (res.isConnectableUpdated)
                        devices[res.id]["isConnectable"] = res.isConnectable.ToString();
                    
                    // consider devices which have a name (both connectable and broadcast-only)
                    if (devices[res.id]["name"] != "")
                    {
                        // add new device to list
                        GameObject g = Instantiate(deviceScanResultProto, scanResultRoot);
                        g.name = res.id;
                        
                        string connectableSuffix = devices[res.id]["isConnectable"] == "True" ? "" : " (Broadcast)";
                        g.transform.GetChild(0).GetComponent<Text>().text = devices[res.id]["name"] + connectableSuffix;
                        g.transform.GetChild(1).GetComponent<Text>().text = res.id;
                    }
                }
                else if (status == BleApi.ScanStatus.FINISHED)
                {
                    isScanningDevices = false;
                    deviceScanButtonText.text = "Scan devices";
                    deviceScanStatusText.text = "finished";
                }
            } while (status == BleApi.ScanStatus.AVAILABLE);
        }
        
        if (isListening)
        {
            BleApi.BLEData res = new BleApi.BLEData();
            while (BleApi.PollData(out res, false))
            {
                if (res.size >= 2)
                {
                    byte flags = res.buf[0];
                    bool isUint16 = (flags & 0x01) != 0;
                    int heartRate = 0;
                    
                    if (isUint16 && res.size >= 3)
                    {
                        heartRate = BitConverter.ToUInt16(res.buf, 1);
                    }
                    else
                    {
                        heartRate = res.buf[1];
                    }
                    
                    hrOutputText.text = hrOutputText.text + "\n" + heartRate.ToString() + " bpm";
                }
                else
                {
                    hrOutputText.text = "Invalid data";
                }
            }
        }
        
        {
            // log potential errors
            BleApi.ErrorMessage res = new BleApi.ErrorMessage();
            BleApi.GetError(out res);
            if (lastError != res.msg)
            {
                Debug.LogError(res.msg);
                if (errorText != null) errorText.text = res.msg;
                lastError = res.msg;
            }
        }
    }

    private void OnApplicationQuit()
    {
        BleApi.Quit();
    }

    private void OnDestroy()
    {
        BleApi.StopDeviceScan();
        BleApi.Quit();
    }

    public void StartStopDeviceScan()
    {
        if (!isScanningDevices)
        {
            // start new scan
            for (int i = scanResultRoot.childCount - 1; i >= 0; i--)
                Destroy(scanResultRoot.GetChild(i).gameObject);
            BleApi.StartDeviceScan();
            isScanningDevices = true;
            deviceScanButtonText.text = "Stop scan";
            deviceScanStatusText.text = "scanning";
        }
        else
        {
            // stop scan
            isScanningDevices = false;
            BleApi.StopDeviceScan();
            deviceScanButtonText.text = "Start scan";
            deviceScanStatusText.text = "stopped";
        }
    }

    public void SelectDevice(GameObject data)
    {
        for (int i = 0; i < scanResultRoot.transform.childCount; i++)
        {
            var child = scanResultRoot.transform.GetChild(i).gameObject;
            child.transform.GetChild(0).GetComponent<Text>().color = child == data ? Color.red :
                deviceScanResultProto.transform.GetChild(0).GetComponent<Text>().color;
        }
        selectedDeviceId = data.name;
        if (listenButton != null) listenButton.interactable = true;
    }

    public void ToggleListen()
    {
        if (!isListening)
        {
            // Start listening to the specific HR service and characteristic
            BleApi.SubscribeCharacteristic(selectedDeviceId, targetServiceUuid, targetCharacteristicUuid, false);
            isListening = true;
            if (listenButton != null) listenButton.GetComponentInChildren<Text>().text = "Stop Listening";
        }
        else
        {
            // Stop listening (assuming the API doesn't have an explicit unsubscribe, we just stop polling)
            isListening = false;
            if (listenButton != null) listenButton.GetComponentInChildren<Text>().text = "Listen";
        }
    }
}
