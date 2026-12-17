package com.unity3d.player;

import android.os.Handler;
import android.os.Looper;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.RuntimeExecutionException;
import com.google.android.gms.tasks.Task;
import com.google.android.play.core.assetpacks.AssetPackState;
import com.google.android.play.core.assetpacks.AssetPackStates;
import java.util.Collections;
import java.util.Map;

/* JADX INFO: renamed from: com.unity3d.player.f, reason: case insensitive filesystem */
/* JADX INFO: loaded from: classes.dex */
class C0012f implements OnCompleteListener {
    private IAssetPackManagerDownloadStatusCallback a;
    private Looper b = Looper.myLooper();
    private String c;

    public C0012f(IAssetPackManagerDownloadStatusCallback iAssetPackManagerDownloadStatusCallback, String str) {
        this.a = iAssetPackManagerDownloadStatusCallback;
        this.c = str;
    }

    private void a(String str, int i, int i2, long j) {
        new Handler(this.b).post(new RunnableC0008b(Collections.singleton(this.a), str, i, j, i == 4 ? j : 0L, 0, i2));
    }

    public void onComplete(Task task) {
        try {
            AssetPackStates assetPackStates = (AssetPackStates) task.getResult();
            Map mapPackStates = assetPackStates.packStates();
            if (mapPackStates.size() == 0) {
                return;
            }
            for (AssetPackState assetPackState : mapPackStates.values()) {
                if (assetPackState.errorCode() != 0 || assetPackState.status() == 4 || assetPackState.status() == 5 || assetPackState.status() == 0) {
                    a(assetPackState.name(), assetPackState.status(), assetPackState.errorCode(), assetPackStates.totalBytes());
                } else {
                    C0015i c0015i = C0015i.d;
                    String strName = assetPackState.name();
                    IAssetPackManagerDownloadStatusCallback iAssetPackManagerDownloadStatusCallback = this.a;
                    Looper looper = this.b;
                    c0015i.getClass();
                    synchronized (C0015i.d) {
                        Object obj = c0015i.c;
                        if (obj == null) {
                            C0009c c0009c = new C0009c(c0015i, iAssetPackManagerDownloadStatusCallback, looper);
                            c0015i.a.registerListener(c0009c);
                            c0015i.c = c0009c;
                        } else {
                            C0009c c0009c2 = (C0009c) obj;
                            synchronized (c0009c2) {
                                c0009c2.a.add(iAssetPackManagerDownloadStatusCallback);
                            }
                        }
                        c0015i.b.add(strName);
                        c0015i.a.fetch(Collections.singletonList(strName));
                    }
                }
            }
        } catch (RuntimeExecutionException e) {
            a(this.c, 0, C0015i.a((Throwable) e), 0L);
        }
    }
}
