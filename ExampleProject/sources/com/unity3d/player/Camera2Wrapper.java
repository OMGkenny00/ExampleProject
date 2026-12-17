package com.unity3d.player;

import android.content.Context;
import android.graphics.Rect;
import android.view.Surface;

/* JADX INFO: loaded from: classes.dex */
public class Camera2Wrapper implements com.unity3d.player.a.a {
    private Context a;
    private C0025s b = null;

    public Camera2Wrapper(Context context) {
        this.a = context;
        initCamera2Jni();
    }

    private final native void deinitCamera2Jni();

    private final native void initCamera2Jni();

    private final native void nativeFrameReady(Object obj, Object obj2, Object obj3, int i, int i2, int i3);

    private final native void nativeSurfaceTextureReady(Object obj);

    public void a() {
        deinitCamera2Jni();
        closeCamera2();
    }

    public void a(Object obj) {
        nativeSurfaceTextureReady(obj);
    }

    public void a(Object obj, Object obj2, Object obj3, int i, int i2, int i3) {
        nativeFrameReady(obj, obj2, obj3, i, i2, i3);
    }

    protected void closeCamera2() {
        C0025s c0025s = this.b;
        if (c0025s != null) {
            c0025s.a();
        }
        this.b = null;
    }

    protected int getCamera2Count() {
        return C0025s.a(this.a);
    }

    protected int getCamera2FocalLengthEquivalent(int i) {
        return C0025s.a(this.a, i);
    }

    protected int[] getCamera2Resolutions(int i) {
        return C0025s.b(this.a, i);
    }

    protected int getCamera2SensorOrientation(int i) {
        return C0025s.c(this.a, i);
    }

    protected Rect getFrameSizeCamera2() {
        C0025s c0025s = this.b;
        return c0025s != null ? c0025s.b() : new Rect();
    }

    protected boolean initializeCamera2(int i, int i2, int i3, int i4, int i5, Surface surface) {
        if (this.b != null || UnityPlayer.currentActivity == null) {
            return false;
        }
        C0025s c0025s = new C0025s(this);
        this.b = c0025s;
        return c0025s.a(this.a, i, i2, i3, i4, i5, surface);
    }

    protected boolean isCamera2AutoFocusPointSupported(int i) {
        return C0025s.d(this.a, i);
    }

    protected boolean isCamera2FrontFacing(int i) {
        return C0025s.e(this.a, i);
    }

    protected void pauseCamera2() {
        C0025s c0025s = this.b;
        if (c0025s != null) {
            c0025s.c();
        }
    }

    protected boolean setAutoFocusPoint(float f, float f2) {
        C0025s c0025s = this.b;
        if (c0025s != null) {
            return c0025s.a(f, f2);
        }
        return false;
    }

    protected void startCamera2() {
        C0025s c0025s = this.b;
        if (c0025s != null) {
            c0025s.g();
        }
    }

    protected void stopCamera2() {
        C0025s c0025s = this.b;
        if (c0025s != null) {
            c0025s.h();
        }
    }
}
