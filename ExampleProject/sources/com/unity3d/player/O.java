package com.unity3d.player;

/* JADX INFO: loaded from: classes.dex */
class O implements K {
    final /* synthetic */ P a;

    O(P p) {
        this.a = p;
    }

    public void a(int i) {
        this.a.h.e.lock();
        U u = this.a.h;
        u.g = i;
        if (i == 3 && u.i) {
            u.runOnUiThread(new N(this));
        }
        if (i != 0) {
            this.a.h.d.release();
        }
        this.a.h.e.unlock();
    }
}
