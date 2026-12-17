package com.unity3d.player;

/* JADX INFO: loaded from: classes.dex */
class Q implements Runnable {
    final /* synthetic */ U a;

    Q(U u) {
        this.a = u;
    }

    @Override // java.lang.Runnable
    public void run() {
        this.a.a.pause();
    }
}
