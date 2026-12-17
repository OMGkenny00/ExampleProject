package com.unity3d.player;

/* JADX INFO: loaded from: classes.dex */
public class L implements Runnable {
    private M a;
    private boolean b = false;

    public L(M m, M m2) {
        this.a = m2;
    }

    @Override // java.lang.Runnable
    public void run() {
        try {
            Thread.sleep(5000L);
        } catch (InterruptedException unused) {
            Thread.currentThread().interrupt();
        }
        if (this.b) {
            return;
        }
        int i = M.y;
        this.a.cancelOnPrepare();
    }
}
