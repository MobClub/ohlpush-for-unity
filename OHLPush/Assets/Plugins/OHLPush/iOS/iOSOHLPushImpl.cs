using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace com.ohaola.sdk.unity3d
{
	#if UNITY_IPHONE
	public class iOSOHLPushImpl : OHLPushImpl {
		private static string _gameObjectName;

		[DllImport("__Internal")]
		private static extern void __iosOHLPushSetAPNsForProduction(bool isPro);

		[DllImport("__Internal")]
		private static extern void __iosOHLAddPushReceiver(string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushSetupNotification(string notification);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushAddLocalNotification(string message);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushGetTags(string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushAddTags(string tags, string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushDeleteTags(string tags, string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushCleanAllTags(string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushGetAlias(string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushSetAlias(string alias, string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushDeleteAlias(string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushGetRegistrationID(string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushSetBadge(int badge);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushClearBadge();

		[DllImport("__Internal")]
		private static extern void __iosOHLPushBindPhoneNum(string phoneNum, string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushStopPush();

		[DllImport("__Internal")]
		private static extern void __iosOHLPushRestartPush();

		[DllImport("__Internal")]
		private static extern void __iosOHLPushIsPushStopped(string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushInitPushSDK(string appKey, string appScrect);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushSendMessage(int type, string content, int space, string extras, string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushSetAppForegroundHidden(bool hidden);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushDeleteLocalNotification(string[] ids);

		[DllImport("__Internal")]
		private static extern void __iosUpdatePrivacyPermissionStatus(bool agree);

		[DllImport("__Internal")]
		private static extern void __iosGetPrivacyPolicy(string type, string language, string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushSetupUserLan(string lan, string observer);

		[DllImport("__Internal")]
		private static extern void __iosOHLPushSetupDataNode();

		public iOSOHLPushImpl (GameObject go)
		{
			Debug.Log("iosOHLPushImpl  ===>>>  iosOHLPushImpl" + go.name);
			_gameObjectName = go.name;

			__iosOHLPushSetupDataNode();
		}

		public override void deleteLocalNotification (string[] ids)
		{
			__iosOHLPushDeleteLocalNotification(ids);
		}

		public override void setAppForegroundHiddenNotification (bool hidden)
		{
			__iosOHLPushSetAppForegroundHidden(hidden);
		}

		public override void updatePrivacyPermissionStatus (bool agree)
		{
			__iosUpdatePrivacyPermissionStatus(agree);
		}

		public override void initPushSDK (string appKey, string appScrect)
		{
			 __iosOHLPushInitPushSDK(appKey, appScrect);
		}
		
		public override void setAPNsForProduction (bool isPro)
		{
			__iosOHLPushSetAPNsForProduction(isPro);
		}

		public override void addPushReceiver ()
		{
			Debug.Log("iOSImpl  ===>>>  addPushReceiver === ");
			__iosOHLAddPushReceiver(_gameObjectName);
		}

		public override void getRegistrationId ()
		{
			__iosOHLPushGetRegistrationID(_gameObjectName);
		}

		public override void addTags (string[] tags)
		{
			string stringTags = String.Join (",", tags);
			__iosOHLPushAddTags(stringTags, _gameObjectName);
		}

		public override void getTags ()
		{
			__iosOHLPushGetTags(_gameObjectName);
		}

		public override void deleteTags (string[] tags)
		{
			string stringTags = String.Join (",", tags);
			__iosOHLPushDeleteTags(stringTags, _gameObjectName);
		}

		public override void cleanAllTags ()
		{
			__iosOHLPushCleanAllTags(_gameObjectName);
		}
			
		public override void addAlias (string alias)
		{
			__iosOHLPushSetAlias(alias, _gameObjectName);
		}

		public override void getAlias ()
		{
			__iosOHLPushGetAlias(_gameObjectName);
		}

		public override void cleanAllAlias ()
		{
			__iosOHLPushDeleteAlias(_gameObjectName);
		}

		public override void setMobPushLocalNotification (LocalNotifyStyle style)
		{
			String reqJson = style.getStyleParamsStr ();
			Debug.Log("iOSImpl  ===>>>  setMobPushLocalNotification === " + reqJson);
			__iosOHLPushAddLocalNotification(reqJson);
		}

		public override void setCustomNotification (CustomNotifyStyle style)
		{
			String reqJson = style.getStyleParamsStr ();
			Debug.Log("iOSImpl  ===>>>  setCustomNotification === " + reqJson);
			__iosOHLPushSetupNotification(reqJson);
		}

		public override void req (int type, string content, int space, string extras)
		{
			__iosOHLPushSendMessage(type, content, space, extras, _gameObjectName);
		}

		public override void setBadge(int badge) 
		{
			__iosOHLPushSetBadge(badge);
		}

		public override void clearBadge() 
		{
			__iosOHLPushClearBadge();
		} 

		public override void bindPhoneNum(string phoneNum)
		{
			__iosOHLPushBindPhoneNum(phoneNum, _gameObjectName);
		}

		public override void stopPush()
		{
			__iosOHLPushStopPush();
		}

		public override void restartPush()
		{
			__iosOHLPushRestartPush();
		}

		public override void isPushStopped()
		{
			__iosOHLPushIsPushStopped(_gameObjectName);
		}

		public override void getPrivacyPolicy (string type, string language)
		{
			__iosGetPrivacyPolicy(type, language, _gameObjectName);
		}

		public override void setUserLanguage(string language)
		{
			__iosOHLPushSetupUserLan(language, _gameObjectName);
		}
	}
	#endif
}