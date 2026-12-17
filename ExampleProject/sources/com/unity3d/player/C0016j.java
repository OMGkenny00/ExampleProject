package com.unity3d.player;

import android.database.ContentObserver;
import android.media.AudioManager;
import android.net.Uri;
import android.os.Handler;

/* JADX INFO: renamed from: com.unity3d.player.j, reason: case insensitive filesystem */
/* JADX INFO: loaded from: classes.dex */
class C0016j extends ContentObserver {
    private final InterfaceC0017k a;
    private final AudioManager b;
    private final int c;
    private int d;

    public C0016j(C0018l c0018l, Handler handler, AudioManager audioManager, int i, InterfaceC0017k interfaceC0017k) {
        super(handler);
        this.b = audioManager;
        this.c = i;
        this.a = interfaceC0017k;
        this.d = audioManager.getStreamVolume(i);
    }

    @Override // android.database.ContentObserver
    public boolean deliverSelfNotifications() {
        return super.deliverSelfNotifications();
    }

    @Override // android.database.ContentObserver
    public void onChange(boolean z, Uri uri) {
        int streamVolume;
        AudioManager audioManager = this.b;
        if (audioManager == null || this.a == null || (streamVolume = audioManager.getStreamVolume(this.c)) == this.d) {
            return;
        }
        this.d = streamVolume;
        ((AudioVolumeHandler) this.a).onAudioVolumeChanged(streamVolume);
    }
}
