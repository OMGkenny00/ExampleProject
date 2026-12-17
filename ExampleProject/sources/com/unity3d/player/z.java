package com.unity3d.player;

import android.view.KeyEvent;
import android.widget.TextView;

/* JADX INFO: loaded from: classes.dex */
class z implements TextView.OnEditorActionListener {
    final /* synthetic */ B a;

    z(B b) {
        this.a = b;
    }

    @Override // android.widget.TextView.OnEditorActionListener
    public boolean onEditorAction(TextView textView, int i, KeyEvent keyEvent) {
        if (i == 6) {
            B b = this.a;
            b.a(b.b(), false);
        }
        return false;
    }
}
