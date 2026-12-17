package com.unity3d.player;

import android.database.ContentObserver;
import android.os.Handler;

/* JADX INFO: loaded from: classes.dex */
class E extends ContentObserver {
    private D a;

    public E(F f, Handler handler, D d) {
        super(handler);
        this.a = d;
    }

    @Override // android.database.ContentObserver
    public boolean deliverSelfNotifications() {
        return super.deliverSelfNotifications();
    }

    @Override // android.database.ContentObserver
    public void onChange(boolean z) {
        D d = this.a;
        if (d != null) {
            ((OrientationLockListener) d).a(z);
        }
    }
}
