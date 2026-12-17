###### Class com.unity.oculus.OculusUnity (com.unity.oculus.OculusUnity)
.class public Lcom/unity/oculus/OculusUnity;
.super Ljava/lang/Object;
.source "OculusUnity.java"

# interfaces
.implements Landroid/view/SurfaceHolder$Callback;


# instance fields
.field activity:Landroid/app/Activity;

.field glView:Landroid/view/SurfaceView;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 16
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static getIsOnOculusHardware()Z
    .registers 2

    .line 104
    sget-object v0, Landroid/os/Build;->MANUFACTURER:Ljava/lang/String;

    .line 105
    sget-object v1, Ljava/util/Locale;->ENGLISH:Ljava/util/Locale;

    invoke-virtual {v0, v1}, Ljava/lang/String;->toLowerCase(Ljava/util/Locale;)Ljava/lang/String;

    move-result-object v0

    const-string v1, "oculus"

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v0

    return v0
.end method

.method public static getLateLatching()Z
    .registers 1

    const-string v0, "com.unity.xr.oculus.LateLatching"

    .line 92
    invoke-static {v0}, Lcom/unity/oculus/OculusUnity;->getManifestSetting(Ljava/lang/String;)Z

    move-result v0

    return v0
.end method

.method public static getLateLatchingDebug()Z
    .registers 1

    const-string v0, "com.unity.xr.oculus.LateLatchingDebug"

    .line 96
    invoke-static {v0}, Lcom/unity/oculus/OculusUnity;->getManifestSetting(Ljava/lang/String;)Z

    move-result v0

    return v0
.end method

.method public static getLowOverheadMode()Z
    .registers 1

    const-string v0, "com.unity.xr.oculus.LowOverheadMode"

    .line 100
    invoke-static {v0}, Lcom/unity/oculus/OculusUnity;->getManifestSetting(Ljava/lang/String;)Z

    move-result v0

    return v0
.end method

.method public static getManifestSetting(Ljava/lang/String;)Z
    .registers 4

    .line 78
    :try_start_0
    sget-object v0, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    .line 79
    invoke-virtual {v0}, Landroid/app/Activity;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v1

    invoke-virtual {v0}, Landroid/app/Activity;->getPackageName()Ljava/lang/String;

    move-result-object v0

    const/16 v2, 0x80

    invoke-virtual {v1, v0, v2}, Landroid/content/pm/PackageManager;->getApplicationInfo(Ljava/lang/String;I)Landroid/content/pm/ApplicationInfo;

    move-result-object v0

    .line 80
    iget-object v0, v0, Landroid/content/pm/ApplicationInfo;->metaData:Landroid/os/Bundle;

    .line 81
    invoke-virtual {v0, p0}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;)Z

    move-result p0
    :try_end_16
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_16} :catch_17

    goto :goto_1f

    :catch_17
    const-string p0, "Unity"

    const-string v0, "Oculus XR Plugin init error"

    .line 85
    invoke-static {p0, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    const/4 p0, 0x0

    :goto_1f
    return p0
.end method

.method public static loadLibrary(Ljava/lang/String;)V
    .registers 3

    .line 69
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "loading library "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "Unity"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 70
    invoke-static {p0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V

    return-void
.end method

.method private native surfaceCreated(Landroid/view/Surface;)V
.end method


# virtual methods
.method public destroyOculus()V
    .registers 2

    .line 62
    iget-object v0, p0, Lcom/unity/oculus/OculusUnity;->glView:Landroid/view/SurfaceView;

    if-eqz v0, :cond_b

    .line 63
    invoke-virtual {v0}, Landroid/view/SurfaceView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object v0

    invoke-interface {v0, p0}, Landroid/view/SurfaceHolder;->removeCallback(Landroid/view/SurfaceHolder$Callback;)V

    :cond_b
    return-void
.end method

.method public initOculus()V
    .registers 3

    const-string v0, "Unity"

    const-string v1, "initOculus Java!"

    .line 23
    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 24
    sget-object v0, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    iput-object v0, p0, Lcom/unity/oculus/OculusUnity;->activity:Landroid/app/Activity;

    .line 26
    new-instance v1, Lcom/unity/oculus/OculusUnity$$ExternalSyntheticLambda0;

    invoke-direct {v1, p0}, Lcom/unity/oculus/OculusUnity$$ExternalSyntheticLambda0;-><init>(Lcom/unity/oculus/OculusUnity;)V

    invoke-virtual {v0, v1}, Landroid/app/Activity;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public synthetic lambda$initOculus$0$com-unity-oculus-OculusUnity()V
    .registers 5

    const/4 v0, 0x0

    .line 27
    iput-object v0, p0, Lcom/unity/oculus/OculusUnity;->glView:Landroid/view/SurfaceView;

    .line 28
    iget-object v0, p0, Lcom/unity/oculus/OculusUnity;->activity:Landroid/app/Activity;

    invoke-virtual {v0}, Landroid/app/Activity;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    iget-object v1, p0, Lcom/unity/oculus/OculusUnity;->activity:Landroid/app/Activity;

    invoke-virtual {v1}, Landroid/app/Activity;->getPackageName()Ljava/lang/String;

    move-result-object v1

    const-string v2, "unitySurfaceView"

    const-string v3, "id"

    invoke-virtual {v0, v2, v3, v1}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result v0

    const-string v1, "Unity"

    if-nez v0, :cond_21

    const-string v0, "Failed to find SurfaceView Identifier!"

    .line 31
    invoke-static {v1, v0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_38

    .line 34
    :cond_21
    iget-object v2, p0, Lcom/unity/oculus/OculusUnity;->activity:Landroid/app/Activity;

    invoke-virtual {v2, v0}, Landroid/app/Activity;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/view/SurfaceView;

    if-eqz v0, :cond_38

    .line 36
    instance-of v2, v0, Landroid/view/SurfaceView;

    if-eqz v2, :cond_38

    .line 37
    iput-object v0, p0, Lcom/unity/oculus/OculusUnity;->glView:Landroid/view/SurfaceView;

    .line 38
    invoke-virtual {v0}, Landroid/view/SurfaceView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object v0

    invoke-interface {v0, p0}, Landroid/view/SurfaceHolder;->addCallback(Landroid/view/SurfaceHolder$Callback;)V

    .line 42
    :cond_38
    :goto_38
    iget-object v0, p0, Lcom/unity/oculus/OculusUnity;->glView:Landroid/view/SurfaceView;

    if-nez v0, :cond_41

    const-string v0, "Failed to find GlView!"

    .line 43
    invoke-static {v1, v0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    :cond_41
    const-string v0, "Oculus UI thread done."

    .line 46
    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 48
    iget-object v0, p0, Lcom/unity/oculus/OculusUnity;->glView:Landroid/view/SurfaceView;

    invoke-virtual {v0}, Landroid/view/SurfaceView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object v0

    invoke-interface {v0}, Landroid/view/SurfaceHolder;->getSurface()Landroid/view/Surface;

    move-result-object v0

    invoke-direct {p0, v0}, Lcom/unity/oculus/OculusUnity;->surfaceCreated(Landroid/view/Surface;)V

    return-void
.end method

.method public pauseOculus()V
    .registers 1

    return-void
.end method

.method public resumeOculus()V
    .registers 1

    return-void
.end method

.method public surfaceChanged(Landroid/view/SurfaceHolder;III)V
    .registers 5

    return-void
.end method

.method public surfaceCreated(Landroid/view/SurfaceHolder;)V
    .registers 2

    .line 110
    invoke-interface {p1}, Landroid/view/SurfaceHolder;->getSurface()Landroid/view/Surface;

    move-result-object p1

    invoke-direct {p0, p1}, Lcom/unity/oculus/OculusUnity;->surfaceCreated(Landroid/view/Surface;)V

    return-void
.end method

.method public surfaceDestroyed(Landroid/view/SurfaceHolder;)V
    .registers 2

    return-void
.end method

###### Class com.unity.oculus.OculusUnity$$ExternalSyntheticLambda0 (com.unity.oculus.OculusUnity$$ExternalSyntheticLambda0)
.class public final synthetic Lcom/unity/oculus/OculusUnity$$ExternalSyntheticLambda0;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity/oculus/OculusUnity;


# direct methods
.method public synthetic constructor <init>(Lcom/unity/oculus/OculusUnity;)V
    .registers 2

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity/oculus/OculusUnity$$ExternalSyntheticLambda0;->f$0:Lcom/unity/oculus/OculusUnity;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    iget-object p0, p0, Lcom/unity/oculus/OculusUnity$$ExternalSyntheticLambda0;->f$0:Lcom/unity/oculus/OculusUnity;

    invoke-virtual {p0}, Lcom/unity/oculus/OculusUnity;->lambda$initOculus$0$com-unity-oculus-OculusUnity()V

    return-void
.end method
