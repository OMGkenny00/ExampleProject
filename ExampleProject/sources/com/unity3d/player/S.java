package com.unity3d.player;

/* JADX INFO: loaded from: classes.dex */
class S implements Runnable {
    final /* synthetic */ U a;

    S(U u) {
        this.a = u;
    }

    @Override // java.lang.Runnable
    public void run() {
        U u = this.a;
        M m = u.f;
        if (m != null) {
            u.a.addViewToPlayer(m, true);
            U u2 = this.a;
            u2.i = true;
            u2.f.requestFocus();
        }
    }
}
