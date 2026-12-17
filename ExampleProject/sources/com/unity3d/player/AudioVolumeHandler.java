package com.unity3d.player;

import android.content.Context;

/* JADX INFO: loaded from: classes.dex */
public class AudioVolumeHandler implements InterfaceC0017k {
    private C0018l a;

    AudioVolumeHandler(Context context) {
        C0018l c0018l = new C0018l(context);
        this.a = c0018l;
        c0018l.a(3, this);
    }

    public void a() {
        this.a.a();
        this.a = null;
    }

    public final native void onAudioVolumeChanged(int i);
}
