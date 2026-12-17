package com.unity3d.player;

/* JADX INFO: loaded from: classes.dex */
class T implements Runnable {
    final /* synthetic */ U a;

    T(U u) {
        this.a = u;
    }

    @Override // java.lang.Runnable
    public void run() {
        this.a.a();
        this.a.a.resume();
    }
}
