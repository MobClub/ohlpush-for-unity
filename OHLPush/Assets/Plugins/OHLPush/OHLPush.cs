using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace com.ohaola.sdk.unity3d
{
	public class OHLPush : MonoBehaviour
	{
		public static string version = "1.0.0";

		public OHLPushImpl ohlPushImpl;
		public OnNotifyCallback onNotifyCallback;
		public OnTagsCallback onTagsCallback;
		public OnAliasCallback onAliasCallback;
		public OnRegIdCallback onRegIdCallback;
		public OnDemoReqCallback onDemoReqCallback;
		public OnBindPhoneNumCallback onBindPhoneNumCallback;

		public OnIsPushStopped onIsPushStopped;
		public OnGetDeviceToken onGetDeviceToken;
		public OnCheckTcpStatus onCheckTcpStatus;
		public OnIsNotificationEnabled onIsNotificationEnabled;


		public delegate void OnNotifyCallback(int action, Hashtable resulte);

		public delegate void OnTagsCallback(int action, string[] tags, int operation, int errorCode);

		public delegate void OnAliasCallback(int action, string alias, int operation, int errorCode);

		public delegate void OnRegIdCallback(string regId);

		public delegate void OnDemoReqCallback(bool isSuccess);

		public delegate void OnBindPhoneNumCallback(bool isSuccess);

		public delegate void OnIsPushStopped(bool isStopped);

		public delegate void OnGetDeviceToken(string token);

		public delegate void OnCheckTcpStatus(bool status);

		public delegate void OnIsNotificationEnabled(bool enabled);


		void Awake()
		{
#if UNITY_ANDROID
				ohlPushImpl = new AndroidImpl(gameObject);
#else
				ohlPushImpl = new iOSOHLPushImpl(gameObject);
#endif

			ohlPushImpl.addPushReceiver();
		}

		private void _OHLPushCallback(string data)
		{
			if (data == null)
			{
				return;
			}

			Hashtable res = (Hashtable)MiniJSON.jsonDecode(data);

			if (res == null || res.Count <= 0)
			{
				return;
			}

			int action = Convert.ToInt32(res["action"]);

			if (action == ResponseState.CoutomMessage || action == ResponseState.MessageRecvice || action == ResponseState.MessageOpened)
			{
				if (onNotifyCallback != null)
				{
					Hashtable result = (Hashtable)res["result"];
					onNotifyCallback(action, result);
				}
			}
			else if (action == 3)
			{
				if (onTagsCallback != null)
				{
					string stringTags = Convert.ToString(res["tags"]);
					ArrayList array = new ArrayList(stringTags.Split(','));
					string[] tags = (string[])array.ToArray(typeof(string));
					int operation = Convert.ToInt32(res["operation"]);
					int errorCode = Convert.ToInt32(res["errorCode"]);
					onTagsCallback(action, tags, operation, errorCode);
				}
			}
			else if (action == 4)
			{
				if (onAliasCallback != null)
				{
					string alias = Convert.ToString(res["alias"]);
					int operation = Convert.ToInt32(res["operation"]);
					int errorCode = Convert.ToInt32(res["errorCode"]);
					onAliasCallback(action, alias, operation, errorCode);
				}
			}
		}

		private void _OHLPushDemoCallback(string data)
		{
			if (data == null)
			{
				return;
			}
			Debug.Log("_OHLPushDemoCallback:" + data);
			Hashtable res = (Hashtable)MiniJSON.jsonDecode(data);
			if (res == null || res.Count <= 0)
			{
				return;
			}
			int action = Convert.ToInt32(res["action"]);
			bool isSuccess;
			if (action == 1)
			{
				isSuccess = true;
			}
			else
			{
				isSuccess = false;
			}
			if (onDemoReqCallback != null)
			{
				onDemoReqCallback(isSuccess);
			}
		}

		private void _OHLPushRegIdCallback(string regId)
		{
			if (regId == null)
			{
				return;
			}
			Debug.Log("_OHLPushRegIdCallback-regId:" + regId);
			if (onRegIdCallback != null)
			{
				onRegIdCallback(regId);
			}
		}

		private void _OHLPushBindPhoneNumCallback(string result)
		{
			if (result == null)
			{
				return;
			}
			Debug.Log("_OHLPushBindPhoneNumCallback-result:" + result);

			Hashtable res = (Hashtable)MiniJSON.jsonDecode(result);
			if (res == null || res.Count <= 0)
			{
				return;
			}
			int isSuccess = Convert.ToInt32(res["result"]);
			if (onBindPhoneNumCallback != null)
			{
				onBindPhoneNumCallback(isSuccess == 1 ? true : false);
			}
		}

		private void _OHLPushIsPushStoppedCallback(string result)
		{
			if (result == null)
			{
				return;
			}
			Debug.Log("_OHLPushIsPushStoppedCallback-result:" + result);
			Hashtable res = (Hashtable)MiniJSON.jsonDecode(result);
			if (res == null || res.Count <= 0)
			{
				return;
			}
			int isStopped = Convert.ToInt32(res["isStopped"]);
			if (onIsPushStopped != null)
			{
				onIsPushStopped(isStopped == 1 ? true : false);
			}
		}

		private void _OHLPushGetDeviceTokenCallback(string result)
		{
			if (result == null)
			{
				return;
			}
			Debug.Log("_OHLPushGetDeviceTokenCallback-result:" + result);
			Hashtable res = (Hashtable)MiniJSON.jsonDecode(result);
			if (res == null || res.Count <= 0)
			{
				return;
			}
			string deviceToken = Convert.ToString(res["deviceToken"]);
			if (onGetDeviceToken != null)
			{
				onGetDeviceToken(deviceToken);
			}
		}

		private void _OHLPushCheckTcpStatusCallback(string result)
		{
			if (result == null)
			{
				return;
			}
			Debug.Log("_OHLPushCheckTcpStatusCallback-result:" + result);
			Hashtable res = (Hashtable)MiniJSON.jsonDecode(result);
			if (res == null || res.Count <= 0)
			{
				return;
			}
			int tcpStatus = Convert.ToInt32(res["tcpStatus"]);
			if (onCheckTcpStatus != null)
			{
				onCheckTcpStatus(tcpStatus == 1 ? true : false);
			}
		}

		private void _OHLPushIsNotificationEnabledCallback(string result)
		{
			if (result == null)
			{
				return;
			}
			Debug.Log("_OHLPushIsNotificationEnabledCallback-result:" + result);
			Hashtable res = (Hashtable)MiniJSON.jsonDecode(result);
			if (res == null || res.Count <= 0)
			{
				return;
			}
			int enabled = Convert.ToInt32(res["notificationsEnabled"]);
			if (onIsNotificationEnabled != null)
			{
				onIsNotificationEnabled(enabled == 1 ? true : false);
			}
		}


		public void initPushSDK(string appKey, string appSecret)
		{
			ohlPushImpl.initPushSDK(appKey, appSecret);
		}

		public void updatePrivacyPermissionStatus(bool agree)
		{
			ohlPushImpl.updatePrivacyPermissionStatus(agree);
		}

		public void stopPush()
		{
			ohlPushImpl.stopPush();
		}

		public void restartPush()
		{
			ohlPushImpl.restartPush();
		}

		public void isPushStopped()
		{
			ohlPushImpl.isPushStopped();
		}


		public void addPushReceiver()
		{
			ohlPushImpl.addPushReceiver();
		}

		public void setAppForegroundHiddenNotification(bool hidden)
		{
			ohlPushImpl.setAppForegroundHiddenNotification(hidden);
		}

		public void getRegistrationId()
		{
			ohlPushImpl.getRegistrationId();
		}

		public void addTags(string[] tags)
		{
			ohlPushImpl.addTags(tags);
		}

		public void getTags()
		{
			ohlPushImpl.getTags();
		}

		public void deleteTags(string[] tags)
		{
			ohlPushImpl.deleteTags(tags);
		}

		public void cleanAllTags()
		{
			ohlPushImpl.cleanAllTags();
		}

		public void addAlias(string alias)
		{
			ohlPushImpl.addAlias(alias);
		}

		public void getAlias()
		{
			ohlPushImpl.getAlias();
		}

		public void cleanAllAlias()
		{
			ohlPushImpl.cleanAllAlias();
		}

		public void setOHLPushLocalNotification(LocalNotifyStyle style)
		{
			ohlPushImpl.setMobPushLocalNotification(style);
		}

		public void setCustomNotification(CustomNotifyStyle style)
		{
			ohlPushImpl.setCustomNotification(style);
		}

		public void bindPhoneNum(string phoneNum)
		{
			ohlPushImpl.bindPhoneNum(phoneNum);
		}

		public void req(int type, string content, int space, Hashtable extras)
		{
			String jsonStr = MiniJSON.jsonEncode(extras);
			ohlPushImpl.req(type, content, space, jsonStr);
		}

		public void deleteLocalNotification(string[] ids)
		{
			ohlPushImpl.deleteLocalNotification(ids);
		}
#if UNITY_IPHONE || UNITY_IOS
		public void getPrivacyPolicy(string type, string language) {
			ohlPushImpl.getPrivacyPolicy(type, language);
		}

		public void setAPNsForProduction(bool isPro) {
			ohlPushImpl.setAPNsForProduction(isPro);
		}

		public void setBadge(int badge) {
			ohlPushImpl.setBadge(badge);
		}

		public void clearBadge() {
			ohlPushImpl.clearBadge();
		}
#endif

#if UNITY_ANDROID
		public void setClickNotificationToLaunchPage(bool isOpen) {
			ohlPushImpl.setClickNotificationToLaunchPage(isOpen);
		}

		public void setNotifyIcon(string resIcon) {
			ohlPushImpl.setNotifyIcon(resIcon);
		}

		public void setShowBadge(bool show) {
			ohlPushImpl.setShowBadge(show);
		}

		public void setDeviceToken(string channel,string token) {
			ohlPushImpl.setDeviceToken(channel,token);
		}

		public void getDeviceToken() {
			ohlPushImpl.getDeviceToken();
		}

		public void startNotificationMonitor() {
			ohlPushImpl.startNotificationMonitor();
		}
		
		public void stopNotificationMonitor() {
			ohlPushImpl.stopNotificationMonitor();
		}

		public void checkTcpStatus() {
			ohlPushImpl.checkTcpStatus();
		}

		public void isNotificationEnabled() {
			ohlPushImpl.isNotificationEnabled();
		}

		public void setUserLanguage(string language) {
			ohlPushImpl.setUserLanguage(language);
		}
#endif

	}
}