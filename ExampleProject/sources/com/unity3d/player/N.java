package com.unity3d.player;

/* JADX INFO: loaded from: classes.dex */
class N implements Runnable {
    final /* synthetic */ O a;

    N(O o) {
        this.a = o;
    }

    @Override // java.lang.Runnable
    public void run() {
        this.a.a.h.a();
        this.a.a.h.a.resume();
    }
}
