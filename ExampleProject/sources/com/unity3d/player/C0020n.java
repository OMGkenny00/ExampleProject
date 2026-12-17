package com.unity3d.player;

import android.hardware.camera2.CameraAccessException;
import android.hardware.camera2.CameraCaptureSession;
import android.hardware.camera2.CaptureRequest;

/* JADX INFO: renamed from: com.unity3d.player.n, reason: case insensitive filesystem */
/* JADX INFO: loaded from: classes.dex */
class C0020n extends CameraCaptureSession.StateCallback {
    final /* synthetic */ C0025s a;

    C0020n(C0025s c0025s) {
        this.a = c0025s;
    }

    @Override // android.hardware.camera2.CameraCaptureSession.StateCallback
    public void onConfigureFailed(CameraCaptureSession cameraCaptureSession) {
        AbstractC0027u.Log(6, "Camera2: CaptureSession configuration failed.");
    }

    @Override // android.hardware.camera2.CameraCaptureSession.StateCallback
    public void onConfigured(CameraCaptureSession cameraCaptureSession) {
        StringBuilder sbAppend;
        C0025s c0025s = this.a;
        if (c0025s.b == null) {
            return;
        }
        synchronized (c0025s.s) {
            C0025s c0025s2 = this.a;
            c0025s2.r = cameraCaptureSession;
            try {
                c0025s2.q = c0025s2.b.createCaptureRequest(1);
                C0025s c0025s3 = this.a;
                c0025s3.q.addTarget(c0025s3.v);
                C0025s c0025s4 = this.a;
                c0025s4.q.set(CaptureRequest.CONTROL_AE_TARGET_FPS_RANGE, c0025s4.n);
                this.a.f();
            } catch (CameraAccessException e) {
                sbAppend = new StringBuilder().append("Camera2: CameraAccessException ").append(e);
                AbstractC0027u.Log(6, sbAppend.toString());
            } catch (IllegalStateException e2) {
                sbAppend = new StringBuilder().append("Camera2: IllegalStateException ").append(e2);
                AbstractC0027u.Log(6, sbAppend.toString());
            }
        }
    }
}
