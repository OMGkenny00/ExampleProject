package com.unity3d.player;

import android.content.Context;
import android.os.Handler;
import android.os.Looper;
import android.provider.Settings;

/* JADX INFO: loaded from: classes.dex */
class F {
    private Context a;
    private E b;

    public F(Context context) {
        this.a = context;
    }

    public void a() {
        if (this.b != null) {
            this.a.getContentResolver().unregisterContentObserver(this.b);
            this.b = null;
        }
    }

    public void a(D d, String str) {
        this.b = new E(this, new Handler(Looper.getMainLooper()), d);
        this.a.getContentResolver().registerContentObserver(Settings.System.getUriFor(str), true, this.b);
    }
}
