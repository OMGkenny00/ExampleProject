###### Class com.unity3d.player.C0020n (com.unity3d.player.n)
.class Lcom/unity3d/player/n;
.super Landroid/hardware/camera2/CameraCaptureSession$StateCallback;


# instance fields
.field final synthetic a:Lcom/unity3d/player/s;


# direct methods
.method constructor <init>(Lcom/unity3d/player/s;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/n;->a:Lcom/unity3d/player/s;

    invoke-direct {p0}, Landroid/hardware/camera2/CameraCaptureSession$StateCallback;-><init>()V

    return-void
.end method


# virtual methods
.method public onConfigureFailed(Landroid/hardware/camera2/CameraCaptureSession;)V
    .registers 2

    const/4 p0, 0x6

    const-string p1, "Camera2: CaptureSession configuration failed."

    invoke-static {p0, p1}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    return-void
.end method

.method public onConfigured(Landroid/hardware/camera2/CameraCaptureSession;)V
    .registers 5

    iget-object v0, p0, Lcom/unity3d/player/n;->a:Lcom/unity3d/player/s;

    invoke-static {v0}, Lcom/unity3d/player/s;->-$$Nest$fgetb(Lcom/unity3d/player/s;)Landroid/hardware/camera2/CameraDevice;

    move-result-object v1

    if-nez v1, :cond_9

    return-void

    :cond_9
    invoke-static {v0}, Lcom/unity3d/player/s;->-$$Nest$fgets(Lcom/unity3d/player/s;)Ljava/lang/Object;

    move-result-object v0

    monitor-enter v0

    :try_start_e
    iget-object v1, p0, Lcom/unity3d/player/n;->a:Lcom/unity3d/player/s;

    invoke-static {v1, p1}, Lcom/unity3d/player/s;->-$$Nest$fputr(Lcom/unity3d/player/s;Landroid/hardware/camera2/CameraCaptureSession;)V
    :try_end_13
    .catchall {:try_start_e .. :try_end_13} :catchall_6d

    :try_start_13
    invoke-static {v1}, Lcom/unity3d/player/s;->-$$Nest$fgetb(Lcom/unity3d/player/s;)Landroid/hardware/camera2/CameraDevice;

    move-result-object p1

    const/4 v2, 0x1

    invoke-virtual {p1, v2}, Landroid/hardware/camera2/CameraDevice;->createCaptureRequest(I)Landroid/hardware/camera2/CaptureRequest$Builder;

    move-result-object p1

    invoke-static {v1, p1}, Lcom/unity3d/player/s;->-$$Nest$fputq(Lcom/unity3d/player/s;Landroid/hardware/camera2/CaptureRequest$Builder;)V

    iget-object p1, p0, Lcom/unity3d/player/n;->a:Lcom/unity3d/player/s;

    invoke-static {p1}, Lcom/unity3d/player/s;->-$$Nest$fgetq(Lcom/unity3d/player/s;)Landroid/hardware/camera2/CaptureRequest$Builder;

    move-result-object v1

    invoke-static {p1}, Lcom/unity3d/player/s;->-$$Nest$fgetv(Lcom/unity3d/player/s;)Landroid/view/Surface;

    move-result-object p1

    invoke-virtual {v1, p1}, Landroid/hardware/camera2/CaptureRequest$Builder;->addTarget(Landroid/view/Surface;)V

    iget-object p1, p0, Lcom/unity3d/player/n;->a:Lcom/unity3d/player/s;

    invoke-static {p1}, Lcom/unity3d/player/s;->-$$Nest$fgetq(Lcom/unity3d/player/s;)Landroid/hardware/camera2/CaptureRequest$Builder;

    move-result-object v1

    sget-object v2, Landroid/hardware/camera2/CaptureRequest;->CONTROL_AE_TARGET_FPS_RANGE:Landroid/hardware/camera2/CaptureRequest$Key;

    invoke-static {p1}, Lcom/unity3d/player/s;->-$$Nest$fgetn(Lcom/unity3d/player/s;)Landroid/util/Range;

    move-result-object p1

    invoke-virtual {v1, v2, p1}, Landroid/hardware/camera2/CaptureRequest$Builder;->set(Landroid/hardware/camera2/CaptureRequest$Key;Ljava/lang/Object;)V

    iget-object p0, p0, Lcom/unity3d/player/n;->a:Lcom/unity3d/player/s;

    invoke-static {p0}, Lcom/unity3d/player/s;->-$$Nest$mf(Lcom/unity3d/player/s;)V
    :try_end_40
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_13 .. :try_end_40} :catch_56
    .catch Ljava/lang/IllegalStateException; {:try_start_13 .. :try_end_40} :catch_41
    .catchall {:try_start_13 .. :try_end_40} :catchall_6d

    goto :goto_6b

    :catch_41
    move-exception p0

    :try_start_42
    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: IllegalStateException "

    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object p1

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    :goto_51
    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    goto :goto_67

    :catch_56
    move-exception p0

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object p1

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    goto :goto_51

    :goto_67
    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :goto_6b
    monitor-exit v0

    return-void

    :catchall_6d
    move-exception p0

    monitor-exit v0
    :try_end_6f
    .catchall {:try_start_42 .. :try_end_6f} :catchall_6d

    throw p0
.end method
