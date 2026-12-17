package com.unity3d.player.a;

/* JADX INFO: loaded from: classes.dex */
class b implements Runnable {
    final /* synthetic */ String[] a;
    final /* synthetic */ d b;

    b(d dVar, String[] strArr) {
        this.b = dVar;
        this.a = strArr;
    }

    @Override // java.lang.Runnable
    public void run() {
        d dVar = this.b;
        String[] strArr = this.a;
        dVar.getClass();
        for (String str : strArr) {
            dVar.a.onPermissionDenied(str);
        }
    }
}
