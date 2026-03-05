package com.ohaola.sdk.unity3d.listener;

import com.ohaola.sdk.tool.wrapper.tools.utils.Hashon;
import com.ohaola.sdk.push.OHLPushCallback;
import com.unity3d.player.UnityPlayer;

import java.util.HashMap;

public class OHLPushBindPhoneNumCallback implements OHLPushCallback<Boolean> {
	private String u3dBindPhoneNumCallback;
	private String u3dGameObject;
	private Hashon hashon;

	public OHLPushBindPhoneNumCallback(String u3dGameObject, String u3dBindPhoneNumCallback) {
		this.u3dGameObject = u3dGameObject;
		this.u3dBindPhoneNumCallback = u3dBindPhoneNumCallback;
		hashon = new Hashon();
	}

	@Override
	public void onCallback(Boolean b) {
		HashMap<String, Object> result = new HashMap<String, Object>();
		result.put("result", b ? 1 : 0);
		System.out.println("MobPushBindPhoneNumCallback-result:" + result);
		UnityPlayer.UnitySendMessage(u3dGameObject, u3dBindPhoneNumCallback, hashon.fromHashMap(result));
	}
}
