package com.unity3d.player;

import android.graphics.Bitmap;
import android.os.Handler;
import android.os.Looper;
import android.view.PixelCopy;
import android.view.SurfaceHolder;

/* JADX INFO: loaded from: classes.dex */
class H implements SurfaceHolder.Callback {
    final /* synthetic */ I a;

    H(I i) {
        this.a = i;
    }

    @Override // android.view.SurfaceHolder.Callback
    public void surfaceChanged(SurfaceHolder surfaceHolder, int i, int i2, int i3) {
        this.a.b.updateGLDisplay(0, surfaceHolder.getSurface());
        this.a.b.sendSurfaceChangedEvent();
    }

    @Override // android.view.SurfaceHolder.Callback
    public void surfaceCreated(SurfaceHolder surfaceHolder) {
        this.a.b.updateGLDisplay(0, surfaceHolder.getSurface());
        I i = this.a;
        w wVar = i.c;
        UnityPlayer unityPlayer = i.b;
        v vVar = wVar.b;
        if (vVar == null || vVar.getParent() != null) {
            return;
        }
        unityPlayer.addView(wVar.b);
        unityPlayer.bringChildToFront(wVar.b);
        unityPlayer.bringToFront();
        unityPlayer.forceLayout();
    }

    @Override // android.view.SurfaceHolder.Callback
    public void surfaceDestroyed(SurfaceHolder surfaceHolder) {
        I i = this.a;
        w wVar = i.c;
        C0007a c0007a = i.a;
        wVar.getClass();
        if (PlatformSupport.NOUGAT_SUPPORT) {
            if (wVar.b == null) {
                wVar.b = new v(wVar, wVar.a);
            }
            v vVar = wVar.b;
            vVar.getClass();
            Bitmap bitmapCreateBitmap = Bitmap.createBitmap(c0007a.getWidth(), c0007a.getHeight(), Bitmap.Config.ARGB_8888);
            vVar.a = bitmapCreateBitmap;
            PixelCopy.request(c0007a, bitmapCreateBitmap, vVar, new Handler(Looper.getMainLooper()));
        }
        this.a.b.updateGLDisplay(0, null);
    }
}
