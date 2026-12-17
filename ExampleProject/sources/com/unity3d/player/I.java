package com.unity3d.player;

import android.app.Activity;
import android.content.Context;
import android.content.res.TypedArray;
import android.widget.FrameLayout;

/* JADX INFO: loaded from: classes.dex */
class I extends FrameLayout {
    private C0007a a;
    private UnityPlayer b;
    private w c;

    public I(Context context, UnityPlayer unityPlayer) {
        int i;
        super(context);
        this.c = new w(context);
        this.b = unityPlayer;
        C0007a c0007a = new C0007a(context, unityPlayer);
        this.a = c0007a;
        c0007a.setId(context.getResources().getIdentifier("unitySurfaceView", "id", context.getPackageName()));
        if (a()) {
            this.a.getHolder().setFormat(-3);
            this.a.setZOrderOnTop(true);
            i = 0;
        } else {
            this.a.getHolder().setFormat(-1);
            i = -16777216;
        }
        setBackgroundColor(i);
        this.a.getHolder().addCallback(new H(this));
        this.a.setFocusable(true);
        this.a.setFocusableInTouchMode(true);
        this.a.setContentDescription(a(context));
        addView(this.a, new FrameLayout.LayoutParams(-1, -1, 17));
    }

    private String a(Context context) {
        return context.getResources().getString(context.getResources().getIdentifier("game_view_content_description", "string", context.getPackageName()));
    }

    private boolean a() {
        Activity activity = UnityPlayer.currentActivity;
        if (activity == null) {
            return false;
        }
        TypedArray typedArrayObtainStyledAttributes = activity.getTheme().obtainStyledAttributes(new int[]{android.R.attr.windowIsTranslucent});
        boolean z = typedArrayObtainStyledAttributes.getBoolean(0, false);
        typedArrayObtainStyledAttributes.recycle();
        return z;
    }

    void a(float f) {
        this.a.a(f);
    }

    public void b() {
        w wVar = this.c;
        UnityPlayer unityPlayer = this.b;
        v vVar = wVar.b;
        if (vVar != null && vVar.getParent() != null) {
            unityPlayer.removeView(wVar.b);
        }
        this.c.b = null;
    }

    public boolean c() {
        C0007a c0007a = this.a;
        return c0007a != null && c0007a.a();
    }
}
