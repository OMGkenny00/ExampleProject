package com.oculus.utilities;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.media.AudioManager;
import android.util.Log;

/* JADX INFO: loaded from: classes.dex */
class VolumeReceiver extends BroadcastReceiver {
    private static final boolean DEBUG = false;
    private static String STREAM_TYPE = "android.media.EXTRA_VOLUME_STREAM_TYPE";
    private static String STREAM_VALUE = "android.media.EXTRA_VOLUME_STREAM_VALUE";
    private static final String TAG = "UnityVolumeReceiver";
    private static String VOLUME_CHANGED_ACTION = "android.media.VOLUME_CHANGED_ACTION";
    private static IntentFilter filter;
    private static VolumeReceiver receiver;

    private static native void volumeChanged(int i);

    VolumeReceiver() {
    }

    private static void startReceiver(Context context) {
        Log.d(TAG, "Registering volume receiver");
        if (filter == null) {
            IntentFilter intentFilter = new IntentFilter();
            filter = intentFilter;
            intentFilter.addAction(VOLUME_CHANGED_ACTION);
        }
        if (receiver == null) {
            receiver = new VolumeReceiver();
        }
        context.registerReceiver(receiver, filter);
        Log.d(TAG, "startVolumeReceiver: " + ((AudioManager) context.getSystemService("audio")).getStreamVolume(3));
    }

    private static void stopReceiver(Context context) {
        Log.d(TAG, "Unregistering volume receiver");
        context.unregisterReceiver(receiver);
    }

    @Override // android.content.BroadcastReceiver
    public void onReceive(Context context, Intent intent) {
        Log.d(TAG, "OnReceive VOLUME_CHANGED_ACTION");
        int iIntValue = ((Integer) intent.getExtras().get(STREAM_TYPE)).intValue();
        int iIntValue2 = ((Integer) intent.getExtras().get(STREAM_VALUE)).intValue();
        if (iIntValue == 3) {
            volumeChanged(iIntValue2);
        } else {
            Log.d(TAG, "skipping volume change from stream " + iIntValue);
        }
    }
}
