package com.ohaola.sdk.unity3d.listener;

import com.ohaola.sdk.tool.wrapper.tools.utils.Hashon;
import com.ohaola.sdk.push.OHLPushCallback;
import com.unity3d.player.UnityPlayer;

import java.util.HashMap;

/**
 * Created by jychen on 2018/5/8.
 */

public class OHLPushRegIdCallback implements OHLPushCallback<String> {

	private String u3dDemoCallback;
	private String u3dGameObject;
	private Hashon hashon;

	public OHLPushRegIdCallback(String u3dGameObject, String u3dDemoCallback) {
		this.u3dGameObject = u3dGameObject;
		this.u3dDemoCallback = u3dDemoCallback;
		hashon = new Hashon();
	}

	@Override
	public void onCallback(String regId) {
		HashMap<String, Object> result = new HashMap<String, Object>();
		result.put("RegId", regId);
		System.out.println("MobPushRegIdCallback-getRegId:" + result);
		UnityPlayer.UnitySendMessage(u3dGameObject, u3dDemoCallback, hashon.fromHashMap(result));
	}
}
