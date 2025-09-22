using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using com.ohaola.sdk.unity3d;

public class Demo : MonoBehaviour
{

	public GUISkin demoSkin;
	public OHLPush ohlPush;

	void Start()
	{
		ohlPush = gameObject.GetComponent<OHLPush>();
		ohlPush.onNotifyCallback = OnNitifyHandler;
		ohlPush.onTagsCallback = OnTagsHandler;
		ohlPush.onAliasCallback = OnAliasHandler;
		ohlPush.onDemoReqCallback = OnDemoReqHandler;
		ohlPush.onRegIdCallback = OnRegIdHandler;
		ohlPush.onBindPhoneNumCallback = OnBindPhoneNumHandler;
		ohlPush.onIsPushStopped = OnIsPushStoppedHandler;
		ohlPush.onGetDeviceToken = OnGetDeviceTokenHandler;
		ohlPush.onCheckTcpStatus = OnCheckTcpStatusHandler;
		ohlPush.onIsNotificationEnabled = OnIsNotificationEnabledHandler;

				// IPHONE 要想收到 APNs 和本地通知，必须先要 setCustom (only ios)
		#if UNITY_IPHONE

		ohlPush.setAPNsForProduction(true);

		CustomNotifyStyle style = new CustomNotifyStyle ();
		style.setType(CustomNotifyStyle.TYPE_BADGE | CustomNotifyStyle.TYPE_SOUND | CustomNotifyStyle.TYPE_ALERT);
		ohlPush.setCustomNotification(style);
		#endif
	}

	// Update is called once per frame
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
		}
	}

	void OnGUI()
	{
		GUI.skin = demoSkin;

		float scale = 1.0f;

		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			scale = Screen.width / 320;
		}

		//float btnWidth = 165 * scale;
		float btnWidth = Screen.width / 5 * 2;
		float btnHeight = Screen.height / 25;
		float btnTop = 30 * scale;
		float btnGap = 20 * scale;
		GUI.skin.button.fontSize = Convert.ToInt32(13 * scale);

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "Send Notify"))
		{
			Hashtable extras = new Hashtable();
			extras.Add("key1", "value1");
			extras.Add("key2", "value2");
			extras.Add("key3", "value3");
			ohlPush.req(1, "content-Send Notify", 0, extras);
		}

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "Send App Notify"))
		{
			ohlPush.req(2, "App Notify", 0, null);
		}

		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "Send Delayed Notify"))
		{
			ohlPush.req(3, "Delayed Notify", 1, null);
		}

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "Send Locat Notify"))
		{
			LocalNotifyStyle style = new LocalNotifyStyle();
			style.setContent("Text");
			style.setTitle("title");
			Hashtable extras = new Hashtable();
			extras["key1"] = "value1";
			extras["key2"] = "value1";
			style.setExtras(extras);
			style.setTimestamp(5000);
			ohlPush.setOHLPushLocalNotification(style);
		}

		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "CustomNotify"))
		{
			CustomNotifyStyle style = new CustomNotifyStyle();

#if UNITY_IPHONE

			style.setType(CustomNotifyStyle.TYPE_BADGE | CustomNotifyStyle.TYPE_SOUND | CustomNotifyStyle.TYPE_ALERT);

#elif UNITY_ANDROID

			style.setContent ("Content");
			style.setTitle ("Title");
			style.setTickerText ("TickerText");

#endif

			ohlPush.setCustomNotification(style);
		}

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "getRegistrationId"))
		{
			ohlPush.getRegistrationId();
		}

		//Test Code
		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "addTags"))
		{
			String[] tags = { "tags1", "tags2", "tags3" };
			ohlPush.addTags(tags);
		}

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "getTags"))
		{
			ohlPush.getTags();
		}


		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "deleteTags"))
		{
			String[] tags = { "tags1", "tags2", "tags3" };
			ohlPush.deleteTags(tags);
		}

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "cleanAllTags"))
		{
			ohlPush.cleanAllTags();
		}


		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "addAlias"))
		{
			ohlPush.addAlias("alias");
		}

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "getAlias"))
		{
			ohlPush.getAlias();
		}


		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "cleanAllAlias"))
		{
			ohlPush.cleanAllAlias();
		}

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "bindPhoneNum"))
		{
			ohlPush.bindPhoneNum("12345678988");
		}


		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "上报隐私授权"))
		{
			ohlPush.updatePrivacyPermissionStatus(true);
		}

#if UNITY_ANDROID

        btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "stopPush"))
		{
			ohlPush.stopPush ();
		}

		
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "restartPush"))
		{
			ohlPush.restartPush ();
		}
        btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "isPushStop"))
		{
			ohlPush.isPushStopped();
		}

		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 + btnGap, btnTop, btnWidth, btnHeight), "setClickNotificationToLaunchPage"))
		{
			ohlPush.setClickNotificationToLaunchPage(false);
		}


         btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "setShowBadge"))
		{
			ohlPush.setShowBadge(true);
		}

		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "getDeviceToken"))
		{
			ohlPush.getDeviceToken();
		}

		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "setDeviceToken"))
		{
			ohlPush.setDeviceToken("huawei","huaweiTest");
		}

		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "checkTcpStatus"))
		{
			ohlPush.checkTcpStatus();
		}

		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "isNotificationEnabled"))
		{
			ohlPush.isNotificationEnabled();
		}

		btnTop += btnHeight + 20 * scale;
		if (GUI.Button(new Rect((Screen.width - btnGap) / 2 - btnWidth, btnTop, btnWidth, btnHeight), "setUserLanguage"))
		{
			ohlPush.setUserLanguage("en");
		}

#endif
	}

	void OnNitifyHandler(int action, Hashtable resulte)
	{
		Debug.Log("OnNitifyHandler");
		if (action == ResponseState.CoutomMessage)
		{
			Debug.Log("CoutomMessage:" + MiniJSON.jsonEncode(resulte));
		}
		else if (action == ResponseState.MessageRecvice)
		{
			Debug.Log("MessageRecvice:" + MiniJSON.jsonEncode(resulte));
		}
		else if (action == ResponseState.MessageOpened)
		{
			Debug.Log("MessageOpened:" + MiniJSON.jsonEncode(resulte));
		}
	}

	void OnTagsHandler(int action, string[] tags, int operation, int errorCode)
	{

		Debug.Log("OnTagsHandler  action:" + action + " tags:" + String.Join(",", tags) + " operation:" + operation + "errorCode:" + errorCode);
	}

	void OnAliasHandler(int action, string alias, int operation, int errorCode)
	{
		Debug.Log("OnAliasHandler action:" + action + " alias:" + alias + " operation:" + operation + "errorCode:" + errorCode);
	}

	void OnRegIdHandler(string regId)
	{
		Debug.Log("OnRegIdHandler-regId:" + regId);
	}

	void OnBindPhoneNumHandler(bool isSuccess)
	{
		Debug.Log("OnBindPhoneNumHandler-result:" + isSuccess);
	}

	void OnDemoReqHandler(bool isSuccess)
	{
		Debug.Log("OnDemoReqHandler:" + isSuccess);
	}

	void OnIsPushStoppedHandler(bool isStopped)
	{
		Debug.Log("OnIsPushStoppedHandler:" + isStopped);
	}

	void OnGetDeviceTokenHandler(string token)
	{
		Debug.Log("OnGetDeviceTokenHandler:" + token);
	}

	void OnCheckTcpStatusHandler(bool token)
	{
		Debug.Log("OnCheckTcpStatusHandler:" + token);
	}

	void OnIsNotificationEnabledHandler(bool enabled)
	{
		Debug.Log("OnIsNotificationEnabledHandler:" + enabled);
	}


	
}
