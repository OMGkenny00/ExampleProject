###### Class com.unity3d.player.C0025s (com.unity3d.player.s)
.class public Lcom/unity3d/player/s;
.super Ljava/lang/Object;


# static fields
.field private static B:Landroid/hardware/camera2/CameraManager;

.field private static C:[Ljava/lang/String;

.field private static D:Ljava/util/concurrent/Semaphore;


# instance fields
.field private final A:Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;

.field private a:Lcom/unity3d/player/a/a;

.field private b:Landroid/hardware/camera2/CameraDevice;

.field private c:Landroid/os/HandlerThread;

.field private d:Landroid/os/Handler;

.field private e:Landroid/graphics/Rect;

.field private f:Landroid/graphics/Rect;

.field private g:I

.field private h:I

.field private i:F

.field private j:F

.field private k:I

.field private l:I

.field private m:Z

.field private n:Landroid/util/Range;

.field private o:Landroid/media/ImageReader;

.field private p:Landroid/media/Image;

.field private q:Landroid/hardware/camera2/CaptureRequest$Builder;

.field private r:Landroid/hardware/camera2/CameraCaptureSession;

.field private s:Ljava/lang/Object;

.field private t:I

.field private u:Landroid/graphics/SurfaceTexture;

.field private v:Landroid/view/Surface;

.field private w:Lcom/unity3d/player/r;

.field private x:Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;

.field private final y:Landroid/hardware/camera2/CameraDevice$StateCallback;

.field private final z:Landroid/media/ImageReader$OnImageAvailableListener;


# direct methods
.method static bridge synthetic -$$Nest$fgeta(Lcom/unity3d/player/s;)Lcom/unity3d/player/a/a;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/s;->a:Lcom/unity3d/player/a/a;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetb(Lcom/unity3d/player/s;)Landroid/hardware/camera2/CameraDevice;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/s;->b:Landroid/hardware/camera2/CameraDevice;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetn(Lcom/unity3d/player/s;)Landroid/util/Range;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/s;->n:Landroid/util/Range;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetp(Lcom/unity3d/player/s;)Landroid/media/Image;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/s;->p:Landroid/media/Image;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetq(Lcom/unity3d/player/s;)Landroid/hardware/camera2/CaptureRequest$Builder;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgets(Lcom/unity3d/player/s;)Ljava/lang/Object;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/s;->s:Ljava/lang/Object;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetv(Lcom/unity3d/player/s;)Landroid/view/Surface;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/s;->v:Landroid/view/Surface;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fputb(Lcom/unity3d/player/s;Landroid/hardware/camera2/CameraDevice;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/s;->b:Landroid/hardware/camera2/CameraDevice;

    return-void
.end method

.method static bridge synthetic -$$Nest$fputp(Lcom/unity3d/player/s;Landroid/media/Image;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/s;->p:Landroid/media/Image;

    return-void
.end method

.method static bridge synthetic -$$Nest$fputq(Lcom/unity3d/player/s;Landroid/hardware/camera2/CaptureRequest$Builder;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    return-void
.end method

.method static bridge synthetic -$$Nest$fputr(Lcom/unity3d/player/s;Landroid/hardware/camera2/CameraCaptureSession;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    return-void
.end method

.method static bridge synthetic -$$Nest$ma(Lcom/unity3d/player/s;Landroid/hardware/camera2/CameraDevice;)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/s;->a(Landroid/hardware/camera2/CameraDevice;)V

    return-void
.end method

.method static bridge synthetic -$$Nest$ma(Lcom/unity3d/player/s;Ljava/lang/Object;)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/s;->a(Ljava/lang/Object;)V

    return-void
.end method

.method static bridge synthetic -$$Nest$mf(Lcom/unity3d/player/s;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/s;->f()V

    return-void
.end method

.method static bridge synthetic -$$Nest$sfgetD()Ljava/util/concurrent/Semaphore;
    .registers 1

    sget-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 2

    new-instance v0, Ljava/util/concurrent/Semaphore;

    const/4 v1, 0x1

    invoke-direct {v0, v1}, Ljava/util/concurrent/Semaphore;-><init>(I)V

    sput-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    return-void
.end method

.method protected constructor <init>(Lcom/unity3d/player/a/a;)V
    .registers 4

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/unity3d/player/s;->a:Lcom/unity3d/player/a/a;

    const/high16 v1, -0x40800000    # -1.0f

    iput v1, p0, Lcom/unity3d/player/s;->i:F

    iput v1, p0, Lcom/unity3d/player/s;->j:F

    const/4 v1, 0x0

    iput-boolean v1, p0, Lcom/unity3d/player/s;->m:Z

    iput-object v0, p0, Lcom/unity3d/player/s;->o:Landroid/media/ImageReader;

    iput-object v0, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    new-instance v1, Ljava/lang/Object;

    invoke-direct {v1}, Ljava/lang/Object;-><init>()V

    iput-object v1, p0, Lcom/unity3d/player/s;->s:Ljava/lang/Object;

    iput-object v0, p0, Lcom/unity3d/player/s;->v:Landroid/view/Surface;

    sget-object v0, Lcom/unity3d/player/r;->c:Lcom/unity3d/player/r;

    iput-object v0, p0, Lcom/unity3d/player/s;->w:Lcom/unity3d/player/r;

    new-instance v0, Lcom/unity3d/player/m;

    invoke-direct {v0, p0}, Lcom/unity3d/player/m;-><init>(Lcom/unity3d/player/s;)V

    iput-object v0, p0, Lcom/unity3d/player/s;->x:Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;

    new-instance v0, Lcom/unity3d/player/o;

    invoke-direct {v0, p0}, Lcom/unity3d/player/o;-><init>(Lcom/unity3d/player/s;)V

    iput-object v0, p0, Lcom/unity3d/player/s;->y:Landroid/hardware/camera2/CameraDevice$StateCallback;

    new-instance v0, Lcom/unity3d/player/p;

    invoke-direct {v0, p0}, Lcom/unity3d/player/p;-><init>(Lcom/unity3d/player/s;)V

    iput-object v0, p0, Lcom/unity3d/player/s;->z:Landroid/media/ImageReader$OnImageAvailableListener;

    new-instance v0, Lcom/unity3d/player/q;

    invoke-direct {v0, p0}, Lcom/unity3d/player/q;-><init>(Lcom/unity3d/player/s;)V

    iput-object v0, p0, Lcom/unity3d/player/s;->A:Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;

    iput-object p1, p0, Lcom/unity3d/player/s;->a:Lcom/unity3d/player/a/a;

    invoke-direct {p0}, Lcom/unity3d/player/s;->d()V

    return-void
.end method

.method public static a(Landroid/content/Context;)I
    .registers 1

    invoke-static {p0}, Lcom/unity3d/player/s;->b(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object p0

    array-length p0, p0

    return p0
.end method

.method public static a(Landroid/content/Context;I)I
    .registers 4

    const/4 v0, 0x0

    :try_start_1
    invoke-static {p0}, Lcom/unity3d/player/s;->c(Landroid/content/Context;)Landroid/hardware/camera2/CameraManager;

    move-result-object v1

    invoke-static {p0}, Lcom/unity3d/player/s;->b(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object p0

    aget-object p0, p0, p1

    invoke-virtual {v1, p0}, Landroid/hardware/camera2/CameraManager;->getCameraCharacteristics(Ljava/lang/String;)Landroid/hardware/camera2/CameraCharacteristics;

    move-result-object p0

    sget-object p1, Landroid/hardware/camera2/CameraCharacteristics;->LENS_INFO_AVAILABLE_FOCAL_LENGTHS:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {p0, p1}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, [F

    sget-object v1, Landroid/hardware/camera2/CameraCharacteristics;->SENSOR_INFO_PHYSICAL_SIZE:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {p0, v1}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/util/SizeF;

    array-length v1, p1

    if-lez v1, :cond_46

    aget p1, p1, v0

    const/high16 v1, 0x42100000    # 36.0f

    mul-float/2addr p1, v1

    invoke-virtual {p0}, Landroid/util/SizeF;->getWidth()F

    move-result p0
    :try_end_2b
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_1 .. :try_end_2b} :catch_2e

    div-float/2addr p1, p0

    float-to-int p0, p1

    return p0

    :catch_2e
    move-exception p0

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object p1

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :cond_46
    return v0
.end method

.method private a(Landroid/hardware/camera2/CameraDevice;)V
    .registers 4

    iget-object v0, p0, Lcom/unity3d/player/s;->s:Ljava/lang/Object;

    monitor-enter v0

    const/4 v1, 0x0

    :try_start_4
    iput-object v1, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    monitor-exit v0
    :try_end_7
    .catchall {:try_start_4 .. :try_end_7} :catchall_d

    invoke-virtual {p1}, Landroid/hardware/camera2/CameraDevice;->close()V

    iput-object v1, p0, Lcom/unity3d/player/s;->b:Landroid/hardware/camera2/CameraDevice;

    return-void

    :catchall_d
    move-exception p0

    :try_start_e
    monitor-exit v0
    :try_end_f
    .catchall {:try_start_e .. :try_end_f} :catchall_d

    throw p0
.end method

.method private a(Ljava/lang/Object;)V
    .registers 5

    const-string v0, "Focus"

    if-ne p1, v0, :cond_4d

    const/4 p1, 0x0

    iput-boolean p1, p0, Lcom/unity3d/player/s;->m:Z

    iget-object v0, p0, Lcom/unity3d/player/s;->s:Ljava/lang/Object;

    monitor-enter v0

    :try_start_a
    iget-object v1, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;
    :try_end_c
    .catchall {:try_start_a .. :try_end_c} :catchall_4a

    if-eqz v1, :cond_48

    :try_start_e
    iget-object v1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    sget-object v2, Landroid/hardware/camera2/CaptureRequest;->CONTROL_AF_TRIGGER:Landroid/hardware/camera2/CaptureRequest$Key;

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p1

    invoke-virtual {v1, v2, p1}, Landroid/hardware/camera2/CaptureRequest$Builder;->set(Landroid/hardware/camera2/CaptureRequest$Key;Ljava/lang/Object;)V

    iget-object p1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    const-string v1, "Regular"

    invoke-virtual {p1, v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->setTag(Ljava/lang/Object;)V

    iget-object p1, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    iget-object v1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    invoke-virtual {v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->build()Landroid/hardware/camera2/CaptureRequest;

    move-result-object v1

    iget-object v2, p0, Lcom/unity3d/player/s;->x:Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;

    iget-object p0, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {p1, v1, v2, p0}, Landroid/hardware/camera2/CameraCaptureSession;->setRepeatingRequest(Landroid/hardware/camera2/CaptureRequest;Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;Landroid/os/Handler;)I
    :try_end_2f
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_e .. :try_end_2f} :catch_30
    .catchall {:try_start_e .. :try_end_2f} :catchall_4a

    goto :goto_48

    :catch_30
    move-exception p0

    const/4 p1, 0x6

    :try_start_32
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Camera2: CameraAccessException "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {p1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :cond_48
    :goto_48
    monitor-exit v0

    goto :goto_60

    :catchall_4a
    move-exception p0

    monitor-exit v0
    :try_end_4c
    .catchall {:try_start_32 .. :try_end_4c} :catchall_4a

    throw p0

    :cond_4d
    const-string v0, "Cancel focus"

    if-ne p1, v0, :cond_60

    iget-object p1, p0, Lcom/unity3d/player/s;->s:Ljava/lang/Object;

    monitor-enter p1

    :try_start_54
    iget-object v0, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    if-eqz v0, :cond_5b

    invoke-direct {p0}, Lcom/unity3d/player/s;->f()V

    :cond_5b
    monitor-exit p1

    goto :goto_60

    :catchall_5d
    move-exception p0

    monitor-exit p1
    :try_end_5f
    .catchall {:try_start_54 .. :try_end_5f} :catchall_5d

    throw p0

    :cond_60
    :goto_60
    return-void
.end method

.method private static a(Landroid/hardware/camera2/CameraCharacteristics;)[Landroid/util/Size;
    .registers 3

    sget-object v0, Landroid/hardware/camera2/CameraCharacteristics;->SCALER_STREAM_CONFIGURATION_MAP:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {p0, v0}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/hardware/camera2/params/StreamConfigurationMap;

    const/4 v0, 0x0

    if-nez p0, :cond_12

    const/4 p0, 0x6

    const-string v1, "Camera2: configuration map is not available."

    invoke-static {p0, v1}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    return-object v0

    :cond_12
    const/16 v1, 0x23

    invoke-virtual {p0, v1}, Landroid/hardware/camera2/params/StreamConfigurationMap;->getOutputSizes(I)[Landroid/util/Size;

    move-result-object p0

    if-eqz p0, :cond_1f

    array-length v1, p0

    if-nez v1, :cond_1e

    goto :goto_1f

    :cond_1e
    return-object p0

    :cond_1f
    :goto_1f
    return-object v0
.end method

.method public static b(Landroid/content/Context;I)[I
    .registers 5

    const/4 v0, 0x0

    :try_start_1
    invoke-static {p0}, Lcom/unity3d/player/s;->c(Landroid/content/Context;)Landroid/hardware/camera2/CameraManager;

    move-result-object v1

    invoke-static {p0}, Lcom/unity3d/player/s;->b(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object p0

    aget-object p0, p0, p1

    invoke-virtual {v1, p0}, Landroid/hardware/camera2/CameraManager;->getCameraCharacteristics(Ljava/lang/String;)Landroid/hardware/camera2/CameraCharacteristics;

    move-result-object p0
    :try_end_f
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_1 .. :try_end_f} :catch_37

    invoke-static {p0}, Lcom/unity3d/player/s;->a(Landroid/hardware/camera2/CameraCharacteristics;)[Landroid/util/Size;

    move-result-object p0

    if-eqz p0, :cond_36

    array-length p1, p0

    mul-int/lit8 p1, p1, 0x2

    new-array p1, p1, [I

    const/4 v0, 0x0

    :goto_1b
    array-length v1, p0

    if-ge v0, v1, :cond_35

    mul-int/lit8 v1, v0, 0x2

    aget-object v2, p0, v0

    invoke-virtual {v2}, Landroid/util/Size;->getWidth()I

    move-result v2

    aput v2, p1, v1

    add-int/lit8 v1, v1, 0x1

    aget-object v2, p0, v0

    invoke-virtual {v2}, Landroid/util/Size;->getHeight()I

    move-result v2

    aput v2, p1, v1

    add-int/lit8 v0, v0, 0x1

    goto :goto_1b

    :cond_35
    return-object p1

    :cond_36
    return-object v0

    :catch_37
    move-exception p0

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object p1

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    return-object v0
.end method

.method private static b(Landroid/content/Context;)[Ljava/lang/String;
    .registers 3

    sget-object v0, Lcom/unity3d/player/s;->C:[Ljava/lang/String;

    if-nez v0, :cond_2c

    :try_start_4
    invoke-static {p0}, Lcom/unity3d/player/s;->c(Landroid/content/Context;)Landroid/hardware/camera2/CameraManager;

    move-result-object p0

    invoke-virtual {p0}, Landroid/hardware/camera2/CameraManager;->getCameraIdList()[Ljava/lang/String;

    move-result-object p0

    sput-object p0, Lcom/unity3d/player/s;->C:[Ljava/lang/String;
    :try_end_e
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_4 .. :try_end_e} :catch_f

    goto :goto_2c

    :catch_f
    move-exception p0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 v0, 0x6

    invoke-static {v0, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    const/4 p0, 0x0

    new-array p0, p0, [Ljava/lang/String;

    sput-object p0, Lcom/unity3d/player/s;->C:[Ljava/lang/String;

    :cond_2c
    :goto_2c
    sget-object p0, Lcom/unity3d/player/s;->C:[Ljava/lang/String;

    return-object p0
.end method

.method public static c(Landroid/content/Context;I)I
    .registers 3

    :try_start_0
    invoke-static {p0}, Lcom/unity3d/player/s;->c(Landroid/content/Context;)Landroid/hardware/camera2/CameraManager;

    move-result-object v0

    invoke-static {p0}, Lcom/unity3d/player/s;->b(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object p0

    aget-object p0, p0, p1

    invoke-virtual {v0, p0}, Landroid/hardware/camera2/CameraManager;->getCameraCharacteristics(Ljava/lang/String;)Landroid/hardware/camera2/CameraCharacteristics;

    move-result-object p0

    sget-object p1, Landroid/hardware/camera2/CameraCharacteristics;->SENSOR_ORIENTATION:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {p0, p1}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Integer;

    invoke-virtual {p0}, Ljava/lang/Integer;->intValue()I

    move-result p0
    :try_end_1a
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_0 .. :try_end_1a} :catch_1b

    return p0

    :catch_1b
    move-exception p0

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v0, "Camera2: CameraAccessException "

    invoke-virtual {p1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object p1

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    const/4 p0, 0x0

    return p0
.end method

.method private static c(Landroid/content/Context;)Landroid/hardware/camera2/CameraManager;
    .registers 2

    sget-object v0, Lcom/unity3d/player/s;->B:Landroid/hardware/camera2/CameraManager;

    if-nez v0, :cond_e

    const-string v0, "camera"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/hardware/camera2/CameraManager;

    sput-object p0, Lcom/unity3d/player/s;->B:Landroid/hardware/camera2/CameraManager;

    :cond_e
    sget-object p0, Lcom/unity3d/player/s;->B:Landroid/hardware/camera2/CameraManager;

    return-object p0
.end method

.method private d()V
    .registers 3

    new-instance v0, Landroid/os/HandlerThread;

    const-string v1, "CameraBackground"

    invoke-direct {v0, v1}, Landroid/os/HandlerThread;-><init>(Ljava/lang/String;)V

    iput-object v0, p0, Lcom/unity3d/player/s;->c:Landroid/os/HandlerThread;

    invoke-virtual {v0}, Landroid/os/HandlerThread;->start()V

    new-instance v0, Landroid/os/Handler;

    iget-object v1, p0, Lcom/unity3d/player/s;->c:Landroid/os/HandlerThread;

    invoke-virtual {v1}, Landroid/os/HandlerThread;->getLooper()Landroid/os/Looper;

    move-result-object v1

    invoke-direct {v0, v1}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    iput-object v0, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    return-void
.end method

.method public static d(Landroid/content/Context;I)Z
    .registers 4

    const/4 v0, 0x0

    :try_start_1
    invoke-static {p0}, Lcom/unity3d/player/s;->c(Landroid/content/Context;)Landroid/hardware/camera2/CameraManager;

    move-result-object v1

    invoke-static {p0}, Lcom/unity3d/player/s;->b(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object p0

    aget-object p0, p0, p1

    invoke-virtual {v1, p0}, Landroid/hardware/camera2/CameraManager;->getCameraCharacteristics(Ljava/lang/String;)Landroid/hardware/camera2/CameraCharacteristics;

    move-result-object p0

    sget-object p1, Landroid/hardware/camera2/CameraCharacteristics;->CONTROL_MAX_REGIONS_AF:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {p0, p1}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Integer;

    invoke-virtual {p0}, Ljava/lang/Integer;->intValue()I

    move-result p0
    :try_end_1b
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_1 .. :try_end_1b} :catch_1f

    if-lez p0, :cond_1e

    const/4 v0, 0x1

    :cond_1e
    return v0

    :catch_1f
    move-exception p0

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object p1

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    return v0
.end method

.method private e()V
    .registers 4

    :try_start_0
    iget-object v0, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    if-eqz v0, :cond_4e

    invoke-virtual {v0}, Landroid/hardware/camera2/CameraCaptureSession;->stopRepeating()V

    iget-object v0, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    sget-object v1, Landroid/hardware/camera2/CaptureRequest;->CONTROL_AF_TRIGGER:Landroid/hardware/camera2/CaptureRequest$Key;

    const/4 v2, 0x2

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/hardware/camera2/CaptureRequest$Builder;->set(Landroid/hardware/camera2/CaptureRequest$Key;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    sget-object v1, Landroid/hardware/camera2/CaptureRequest;->CONTROL_AF_MODE:Landroid/hardware/camera2/CaptureRequest$Key;

    const/4 v2, 0x0

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/hardware/camera2/CaptureRequest$Builder;->set(Landroid/hardware/camera2/CaptureRequest$Key;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    const-string v1, "Cancel focus"

    invoke-virtual {v0, v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->setTag(Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    iget-object v1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    invoke-virtual {v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->build()Landroid/hardware/camera2/CaptureRequest;

    move-result-object v1

    iget-object v2, p0, Lcom/unity3d/player/s;->x:Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;

    iget-object p0, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {v0, v1, v2, p0}, Landroid/hardware/camera2/CameraCaptureSession;->capture(Landroid/hardware/camera2/CaptureRequest;Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;Landroid/os/Handler;)I
    :try_end_35
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_0 .. :try_end_35} :catch_36

    goto :goto_4e

    :catch_36
    move-exception p0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 v0, 0x6

    invoke-static {v0, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :cond_4e
    :goto_4e
    return-void
.end method

.method public static e(Landroid/content/Context;I)Z
    .registers 4

    const/4 v0, 0x0

    :try_start_1
    invoke-static {p0}, Lcom/unity3d/player/s;->c(Landroid/content/Context;)Landroid/hardware/camera2/CameraManager;

    move-result-object v1

    invoke-static {p0}, Lcom/unity3d/player/s;->b(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object p0

    aget-object p0, p0, p1

    invoke-virtual {v1, p0}, Landroid/hardware/camera2/CameraManager;->getCameraCharacteristics(Ljava/lang/String;)Landroid/hardware/camera2/CameraCharacteristics;

    move-result-object p0

    sget-object p1, Landroid/hardware/camera2/CameraCharacteristics;->LENS_FACING:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {p0, p1}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Integer;

    invoke-virtual {p0}, Ljava/lang/Integer;->intValue()I

    move-result p0
    :try_end_1b
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_1 .. :try_end_1b} :catch_1f

    if-nez p0, :cond_1e

    const/4 v0, 0x1

    :cond_1e
    return v0

    :catch_1f
    move-exception p0

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object p1

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    return v0
.end method

.method private f()V
    .registers 15

    :try_start_0
    iget v0, p0, Lcom/unity3d/player/s;->h:I

    if-eqz v0, :cond_bc

    iget v0, p0, Lcom/unity3d/player/s;->i:F

    const/4 v1, 0x0

    cmpg-float v2, v0, v1

    if-ltz v2, :cond_bc

    const/high16 v2, 0x3f800000    # 1.0f

    cmpl-float v0, v0, v2

    if-gtz v0, :cond_bc

    iget v0, p0, Lcom/unity3d/player/s;->j:F

    cmpg-float v1, v0, v1

    if-ltz v1, :cond_bc

    cmpl-float v0, v0, v2

    if-lez v0, :cond_1d

    goto/16 :goto_bc

    :cond_1d
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/unity3d/player/s;->m:Z

    iget-object v1, p0, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v1}, Landroid/graphics/Rect;->width()I

    move-result v1

    iget v2, p0, Lcom/unity3d/player/s;->k:I

    mul-int/lit8 v3, v2, 0x2

    sub-int/2addr v1, v3

    int-to-float v1, v1

    iget v3, p0, Lcom/unity3d/player/s;->i:F

    mul-float/2addr v1, v3

    int-to-float v2, v2

    add-float/2addr v1, v2

    float-to-int v1, v1

    iget-object v2, p0, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v2}, Landroid/graphics/Rect;->height()I

    move-result v2

    iget v3, p0, Lcom/unity3d/player/s;->l:I

    mul-int/lit8 v4, v3, 0x2

    sub-int/2addr v2, v4

    int-to-double v4, v2

    const-wide/high16 v6, 0x3ff0000000000000L    # 1.0

    iget v2, p0, Lcom/unity3d/player/s;->j:F

    float-to-double v8, v2

    sub-double/2addr v6, v8

    mul-double/2addr v4, v6

    int-to-double v2, v3

    add-double/2addr v4, v2

    double-to-int v2, v4

    iget v3, p0, Lcom/unity3d/player/s;->g:I

    add-int/2addr v3, v0

    iget-object v4, p0, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v4}, Landroid/graphics/Rect;->width()I

    move-result v4

    iget v5, p0, Lcom/unity3d/player/s;->g:I

    sub-int/2addr v4, v5

    sub-int/2addr v4, v0

    invoke-static {v1, v4}, Ljava/lang/Math;->min(II)I

    move-result v1

    invoke-static {v3, v1}, Ljava/lang/Math;->max(II)I

    move-result v1

    iget v3, p0, Lcom/unity3d/player/s;->g:I

    add-int/2addr v3, v0

    iget-object v4, p0, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v4}, Landroid/graphics/Rect;->height()I

    move-result v4

    iget v5, p0, Lcom/unity3d/player/s;->g:I

    sub-int/2addr v4, v5

    sub-int/2addr v4, v0

    invoke-static {v2, v4}, Ljava/lang/Math;->min(II)I

    move-result v2

    invoke-static {v3, v2}, Ljava/lang/Math;->max(II)I

    move-result v2

    iget-object v3, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    sget-object v4, Landroid/hardware/camera2/CaptureRequest;->CONTROL_AF_REGIONS:Landroid/hardware/camera2/CaptureRequest$Key;

    new-array v5, v0, [Landroid/hardware/camera2/params/MeteringRectangle;

    const/4 v6, 0x0

    new-instance v13, Landroid/hardware/camera2/params/MeteringRectangle;

    iget v7, p0, Lcom/unity3d/player/s;->g:I

    sub-int v8, v1, v7

    sub-int v9, v2, v7

    mul-int/lit8 v11, v7, 0x2

    const/16 v12, 0x3e7

    move-object v7, v13

    move v10, v11

    invoke-direct/range {v7 .. v12}, Landroid/hardware/camera2/params/MeteringRectangle;-><init>(IIIII)V

    aput-object v13, v5, v6

    invoke-virtual {v3, v4, v5}, Landroid/hardware/camera2/CaptureRequest$Builder;->set(Landroid/hardware/camera2/CaptureRequest$Key;Ljava/lang/Object;)V

    iget-object v1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    sget-object v2, Landroid/hardware/camera2/CaptureRequest;->CONTROL_AF_MODE:Landroid/hardware/camera2/CaptureRequest$Key;

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-virtual {v1, v2, v3}, Landroid/hardware/camera2/CaptureRequest$Builder;->set(Landroid/hardware/camera2/CaptureRequest$Key;Ljava/lang/Object;)V

    iget-object v1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    sget-object v2, Landroid/hardware/camera2/CaptureRequest;->CONTROL_AF_TRIGGER:Landroid/hardware/camera2/CaptureRequest$Key;

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    invoke-virtual {v1, v2, v0}, Landroid/hardware/camera2/CaptureRequest$Builder;->set(Landroid/hardware/camera2/CaptureRequest$Key;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    const-string v1, "Focus"

    invoke-virtual {v0, v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->setTag(Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    iget-object v1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    invoke-virtual {v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->build()Landroid/hardware/camera2/CaptureRequest;

    move-result-object v1

    iget-object v2, p0, Lcom/unity3d/player/s;->x:Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;

    iget-object p0, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {v0, v1, v2, p0}, Landroid/hardware/camera2/CameraCaptureSession;->capture(Landroid/hardware/camera2/CaptureRequest;Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;Landroid/os/Handler;)I

    goto :goto_f9

    :cond_bc
    :goto_bc
    iget-object v0, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    sget-object v1, Landroid/hardware/camera2/CaptureRequest;->CONTROL_AF_MODE:Landroid/hardware/camera2/CaptureRequest$Key;

    const/4 v2, 0x4

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/hardware/camera2/CaptureRequest$Builder;->set(Landroid/hardware/camera2/CaptureRequest$Key;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    const-string v1, "Regular"

    invoke-virtual {v0, v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->setTag(Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    if-eqz v0, :cond_f9

    iget-object v1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    invoke-virtual {v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->build()Landroid/hardware/camera2/CaptureRequest;

    move-result-object v1

    iget-object v2, p0, Lcom/unity3d/player/s;->x:Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;

    iget-object p0, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {v0, v1, v2, p0}, Landroid/hardware/camera2/CameraCaptureSession;->setRepeatingRequest(Landroid/hardware/camera2/CaptureRequest;Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;Landroid/os/Handler;)I
    :try_end_e0
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_0 .. :try_end_e0} :catch_e1

    goto :goto_f9

    :catch_e1
    move-exception p0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 v0, 0x6

    invoke-static {v0, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :cond_f9
    :goto_f9
    return-void
.end method


# virtual methods
.method public a()V
    .registers 8

    iget-object v0, p0, Lcom/unity3d/player/s;->b:Landroid/hardware/camera2/CameraDevice;

    const/4 v1, 0x6

    const/4 v2, 0x0

    if-eqz v0, :cond_7d

    invoke-virtual {p0}, Lcom/unity3d/player/s;->h()V

    .line 1
    :try_start_9
    sget-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    sget-object v3, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v4, 0x4

    invoke-virtual {v0, v4, v5, v3}, Ljava/util/concurrent/Semaphore;->tryAcquire(JLjava/util/concurrent/TimeUnit;)Z

    move-result v0

    const/4 v6, 0x5

    if-nez v0, :cond_1c

    const-string v0, "Camera2: Timeout waiting to lock camera for closing."

    invoke-static {v6, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V
    :try_end_1b
    .catch Ljava/lang/InterruptedException; {:try_start_9 .. :try_end_1b} :catch_4e

    goto :goto_65

    :cond_1c
    iget-object v0, p0, Lcom/unity3d/player/s;->b:Landroid/hardware/camera2/CameraDevice;

    invoke-virtual {v0}, Landroid/hardware/camera2/CameraDevice;->close()V

    :try_start_21
    sget-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    invoke-virtual {v0, v4, v5, v3}, Ljava/util/concurrent/Semaphore;->tryAcquire(JLjava/util/concurrent/TimeUnit;)Z

    move-result v0

    if-nez v0, :cond_46

    const-string v0, "Camera2: Timeout waiting to close camera."

    invoke-static {v6, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V
    :try_end_2e
    .catch Ljava/lang/InterruptedException; {:try_start_21 .. :try_end_2e} :catch_2f

    goto :goto_46

    :catch_2f
    move-exception v0

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Camera2: Interrupted while waiting to close camera "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v1, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :cond_46
    :goto_46
    iput-object v2, p0, Lcom/unity3d/player/s;->b:Landroid/hardware/camera2/CameraDevice;

    sget-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    invoke-virtual {v0}, Ljava/util/concurrent/Semaphore;->release()V

    goto :goto_65

    :catch_4e
    move-exception v0

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Camera2: Interrupted while trying to lock camera for closing "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v1, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    .line 2
    :goto_65
    iput-object v2, p0, Lcom/unity3d/player/s;->x:Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;

    iput-object v2, p0, Lcom/unity3d/player/s;->v:Landroid/view/Surface;

    iput-object v2, p0, Lcom/unity3d/player/s;->u:Landroid/graphics/SurfaceTexture;

    iget-object v0, p0, Lcom/unity3d/player/s;->p:Landroid/media/Image;

    if-eqz v0, :cond_74

    invoke-virtual {v0}, Landroid/media/Image;->close()V

    iput-object v2, p0, Lcom/unity3d/player/s;->p:Landroid/media/Image;

    :cond_74
    iget-object v0, p0, Lcom/unity3d/player/s;->o:Landroid/media/ImageReader;

    if-eqz v0, :cond_7d

    invoke-virtual {v0}, Landroid/media/ImageReader;->close()V

    iput-object v2, p0, Lcom/unity3d/player/s;->o:Landroid/media/ImageReader;

    .line 3
    :cond_7d
    iget-object v0, p0, Lcom/unity3d/player/s;->c:Landroid/os/HandlerThread;

    invoke-virtual {v0}, Landroid/os/HandlerThread;->quit()Z

    :try_start_82
    iget-object v0, p0, Lcom/unity3d/player/s;->c:Landroid/os/HandlerThread;

    const-wide/16 v3, 0xfa0

    invoke-virtual {v0, v3, v4}, Landroid/os/HandlerThread;->join(J)V

    iput-object v2, p0, Lcom/unity3d/player/s;->c:Landroid/os/HandlerThread;

    iput-object v2, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;
    :try_end_8d
    .catch Ljava/lang/InterruptedException; {:try_start_82 .. :try_end_8d} :catch_8e

    goto :goto_aa

    :catch_8e
    move-exception v0

    iget-object p0, p0, Lcom/unity3d/player/s;->c:Landroid/os/HandlerThread;

    invoke-virtual {p0}, Landroid/os/HandlerThread;->interrupt()V

    new-instance p0, Ljava/lang/StringBuilder;

    invoke-direct {p0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Camera2: Interrupted while waiting for the background thread to finish "

    invoke-virtual {p0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :goto_aa
    return-void
.end method

.method public a(FF)Z
    .registers 4

    iget v0, p0, Lcom/unity3d/player/s;->h:I

    if-lez v0, :cond_28

    iget-boolean v0, p0, Lcom/unity3d/player/s;->m:Z

    if-nez v0, :cond_22

    iput p1, p0, Lcom/unity3d/player/s;->i:F

    iput p2, p0, Lcom/unity3d/player/s;->j:F

    iget-object p1, p0, Lcom/unity3d/player/s;->s:Ljava/lang/Object;

    monitor-enter p1

    :try_start_f
    iget-object p2, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    if-eqz p2, :cond_1c

    iget-object p2, p0, Lcom/unity3d/player/s;->w:Lcom/unity3d/player/r;

    sget-object v0, Lcom/unity3d/player/r;->b:Lcom/unity3d/player/r;

    if-eq p2, v0, :cond_1c

    invoke-direct {p0}, Lcom/unity3d/player/s;->e()V

    :cond_1c
    monitor-exit p1

    const/4 p0, 0x1

    return p0

    :catchall_1f
    move-exception p0

    monitor-exit p1
    :try_end_21
    .catchall {:try_start_f .. :try_end_21} :catchall_1f

    throw p0

    :cond_22
    const/4 p0, 0x5

    const-string p1, "Camera2: Setting manual focus point already started."

    invoke-static {p0, p1}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :cond_28
    const/4 p0, 0x0

    return p0
.end method

.method public a(Landroid/content/Context;IIIIILandroid/view/Surface;)Z
    .registers 30

    move-object/from16 v1, p0

    move/from16 v0, p5

    const-string v2, "Camera2: CameraAccessException "

    const/4 v4, 0x0

    :try_start_7
    sget-object v5, Lcom/unity3d/player/s;->B:Landroid/hardware/camera2/CameraManager;

    invoke-static/range {p1 .. p1}, Lcom/unity3d/player/s;->b(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object v6

    aget-object v6, v6, p2

    invoke-virtual {v5, v6}, Landroid/hardware/camera2/CameraManager;->getCameraCharacteristics(Ljava/lang/String;)Landroid/hardware/camera2/CameraCharacteristics;

    move-result-object v5
    :try_end_13
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_7 .. :try_end_13} :catch_237

    sget-object v6, Landroid/hardware/camera2/CameraCharacteristics;->INFO_SUPPORTED_HARDWARE_LEVEL:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {v5, v6}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object v6

    check-cast v6, Ljava/lang/Integer;

    invoke-virtual {v6}, Ljava/lang/Integer;->intValue()I

    move-result v6

    const/4 v7, 0x2

    const/4 v8, 0x5

    if-ne v6, v7, :cond_29

    const-string v0, "Camera2: only LEGACY hardware level is supported."

    invoke-static {v8, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    return v4

    :cond_29
    invoke-static {v5}, Lcom/unity3d/player/s;->a(Landroid/hardware/camera2/CameraCharacteristics;)[Landroid/util/Size;

    move-result-object v6

    if-eqz v6, :cond_235

    array-length v7, v6

    if-nez v7, :cond_34

    goto/16 :goto_235

    :cond_34
    move/from16 v7, p3

    int-to-double v9, v7

    move/from16 v7, p4

    int-to-double v11, v7

    move v7, v4

    move v13, v7

    move v15, v13

    const-wide v16, 0x7fefffffffffffffL    # Double.MAX_VALUE

    .line 4
    :goto_42
    array-length v14, v6

    if-ge v7, v14, :cond_7d

    aget-object v14, v6, v7

    invoke-virtual {v14}, Landroid/util/Size;->getWidth()I

    move-result v14

    aget-object v18, v6, v7

    invoke-virtual/range {v18 .. v18}, Landroid/util/Size;->getHeight()I

    move-result v3

    move-object/from16 v19, v5

    int-to-double v4, v14

    div-double v4, v9, v4

    invoke-static {v4, v5}, Ljava/lang/Math;->log(D)D

    move-result-wide v4

    invoke-static {v4, v5}, Ljava/lang/Math;->abs(D)D

    move-result-wide v4

    move-wide/from16 v20, v9

    int-to-double v8, v3

    div-double v8, v11, v8

    invoke-static {v8, v9}, Ljava/lang/Math;->log(D)D

    move-result-wide v8

    invoke-static {v8, v9}, Ljava/lang/Math;->abs(D)D

    move-result-wide v8

    add-double/2addr v4, v8

    cmpg-double v8, v4, v16

    if-gez v8, :cond_74

    move v13, v3

    move-wide/from16 v16, v4

    move v15, v14

    :cond_74
    add-int/lit8 v7, v7, 0x1

    move-object/from16 v5, v19

    move-wide/from16 v9, v20

    const/4 v4, 0x0

    const/4 v8, 0x5

    goto :goto_42

    :cond_7d
    move-object/from16 v19, v5

    new-instance v3, Landroid/graphics/Rect;

    const/4 v4, 0x0

    invoke-direct {v3, v4, v4, v15, v13}, Landroid/graphics/Rect;-><init>(IIII)V

    .line 5
    iput-object v3, v1, Lcom/unity3d/player/s;->e:Landroid/graphics/Rect;

    sget-object v3, Landroid/hardware/camera2/CameraCharacteristics;->CONTROL_AE_AVAILABLE_TARGET_FPS_RANGES:Landroid/hardware/camera2/CameraCharacteristics$Key;

    move-object/from16 v4, v19

    invoke-virtual {v4, v3}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object v3

    check-cast v3, [Landroid/util/Range;

    if-eqz v3, :cond_22d

    array-length v5, v3

    if-nez v5, :cond_98

    goto/16 :goto_22d

    :cond_98
    const/4 v5, -0x1

    const v6, 0x3dcccccd    # 0.1f

    const/4 v7, 0x0

    const-wide v13, 0x7fefffffffffffffL    # Double.MAX_VALUE

    .line 6
    :goto_a2
    array-length v8, v3

    if-ge v7, v8, :cond_e7

    aget-object v8, v3, v7

    invoke-virtual {v8}, Landroid/util/Range;->getLower()Ljava/lang/Comparable;

    move-result-object v8

    check-cast v8, Ljava/lang/Integer;

    invoke-virtual {v8}, Ljava/lang/Integer;->intValue()I

    move-result v8

    aget-object v9, v3, v7

    invoke-virtual {v9}, Landroid/util/Range;->getUpper()Ljava/lang/Comparable;

    move-result-object v9

    check-cast v9, Ljava/lang/Integer;

    invoke-virtual {v9}, Ljava/lang/Integer;->intValue()I

    move-result v9

    int-to-float v10, v0

    add-float v11, v10, v6

    int-to-float v12, v8

    cmpl-float v11, v11, v12

    if-lez v11, :cond_cc

    sub-float/2addr v10, v6

    int-to-float v11, v9

    cmpg-float v10, v10, v11

    if-gez v10, :cond_cc

    goto :goto_108

    :cond_cc
    sub-int v8, v0, v8

    invoke-static {v8}, Ljava/lang/Math;->abs(I)I

    move-result v8

    sub-int v9, v0, v9

    invoke-static {v9}, Ljava/lang/Math;->abs(I)I

    move-result v9

    invoke-static {v8, v9}, Ljava/lang/Math;->min(II)I

    move-result v8

    int-to-float v8, v8

    float-to-double v8, v8

    cmpg-double v10, v8, v13

    if-gez v10, :cond_e4

    move v5, v7

    move-wide v13, v8

    :cond_e4
    add-int/lit8 v7, v7, 0x1

    goto :goto_a2

    :cond_e7
    aget-object v6, v3, v5

    invoke-virtual {v6}, Landroid/util/Range;->getUpper()Ljava/lang/Comparable;

    move-result-object v6

    check-cast v6, Ljava/lang/Integer;

    invoke-virtual {v6}, Ljava/lang/Integer;->intValue()I

    move-result v6

    if-le v0, v6, :cond_fc

    aget-object v0, v3, v5

    invoke-virtual {v0}, Landroid/util/Range;->getUpper()Ljava/lang/Comparable;

    move-result-object v0

    goto :goto_102

    :cond_fc
    aget-object v0, v3, v5

    invoke-virtual {v0}, Landroid/util/Range;->getLower()Ljava/lang/Comparable;

    move-result-object v0

    :goto_102
    check-cast v0, Ljava/lang/Integer;

    invoke-virtual {v0}, Ljava/lang/Integer;->intValue()I

    move-result v0

    .line 7
    :goto_108
    new-instance v3, Landroid/util/Range;

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v5

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    invoke-direct {v3, v5, v0}, Landroid/util/Range;-><init>(Ljava/lang/Comparable;Ljava/lang/Comparable;)V

    iput-object v3, v1, Lcom/unity3d/player/s;->n:Landroid/util/Range;

    :try_start_117
    sget-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    sget-object v3, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v5, 0x4

    invoke-virtual {v0, v5, v6, v3}, Ljava/util/concurrent/Semaphore;->tryAcquire(JLjava/util/concurrent/TimeUnit;)Z

    move-result v0

    if-nez v0, :cond_12b

    const-string v0, "Camera2: Timeout waiting to lock camera for opening."

    const/4 v1, 0x5

    invoke-static {v1, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V
    :try_end_129
    .catch Ljava/lang/InterruptedException; {:try_start_117 .. :try_end_129} :catch_213

    const/4 v1, 0x0

    return v1

    :cond_12b
    :try_start_12b
    sget-object v0, Lcom/unity3d/player/s;->B:Landroid/hardware/camera2/CameraManager;

    invoke-static/range {p1 .. p1}, Lcom/unity3d/player/s;->b(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object v7

    aget-object v7, v7, p2

    iget-object v8, v1, Lcom/unity3d/player/s;->y:Landroid/hardware/camera2/CameraDevice$StateCallback;

    iget-object v9, v1, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {v0, v7, v8, v9}, Landroid/hardware/camera2/CameraManager;->openCamera(Ljava/lang/String;Landroid/hardware/camera2/CameraDevice$StateCallback;Landroid/os/Handler;)V
    :try_end_13a
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_12b .. :try_end_13a} :catch_1f6

    :try_start_13a
    sget-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    invoke-virtual {v0, v5, v6, v3}, Ljava/util/concurrent/Semaphore;->tryAcquire(JLjava/util/concurrent/TimeUnit;)Z

    move-result v0

    if-nez v0, :cond_14a

    const-string v0, "Camera2: Timeout waiting to open camera."

    const/4 v2, 0x5

    invoke-static {v2, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    const/4 v1, 0x0

    return v1

    :cond_14a
    sget-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    invoke-virtual {v0}, Ljava/util/concurrent/Semaphore;->release()V
    :try_end_14f
    .catch Ljava/lang/InterruptedException; {:try_start_13a .. :try_end_14f} :catch_150

    goto :goto_168

    :catch_150
    move-exception v0

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Camera2: Interrupted while waiting to open camera "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v2, 0x6

    invoke-static {v2, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :goto_168
    move/from16 v2, p6

    iput v2, v1, Lcom/unity3d/player/s;->t:I

    move-object/from16 v2, p7

    iput-object v2, v1, Lcom/unity3d/player/s;->v:Landroid/view/Surface;

    .line 8
    sget-object v0, Landroid/hardware/camera2/CameraCharacteristics;->CONTROL_MAX_REGIONS_AF:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {v4, v0}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Integer;

    invoke-virtual {v0}, Ljava/lang/Integer;->intValue()I

    move-result v0

    iput v0, v1, Lcom/unity3d/player/s;->h:I

    if-lez v0, :cond_1ee

    sget-object v0, Landroid/hardware/camera2/CameraCharacteristics;->SENSOR_INFO_ACTIVE_ARRAY_SIZE:Landroid/hardware/camera2/CameraCharacteristics$Key;

    invoke-virtual {v4, v0}, Landroid/hardware/camera2/CameraCharacteristics;->get(Landroid/hardware/camera2/CameraCharacteristics$Key;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/graphics/Rect;

    iput-object v0, v1, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v0}, Landroid/graphics/Rect;->width()I

    move-result v0

    int-to-float v0, v0

    iget-object v2, v1, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v2}, Landroid/graphics/Rect;->height()I

    move-result v2

    int-to-float v2, v2

    div-float/2addr v0, v2

    iget-object v2, v1, Lcom/unity3d/player/s;->e:Landroid/graphics/Rect;

    invoke-virtual {v2}, Landroid/graphics/Rect;->width()I

    move-result v2

    int-to-float v2, v2

    iget-object v3, v1, Lcom/unity3d/player/s;->e:Landroid/graphics/Rect;

    invoke-virtual {v3}, Landroid/graphics/Rect;->height()I

    move-result v3

    int-to-float v3, v3

    div-float/2addr v2, v3

    cmpl-float v0, v2, v0

    const/high16 v3, 0x40000000    # 2.0f

    const/4 v4, 0x0

    if-lez v0, :cond_1c4

    iput v4, v1, Lcom/unity3d/player/s;->k:I

    iget-object v0, v1, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v0}, Landroid/graphics/Rect;->height()I

    move-result v0

    int-to-float v0, v0

    iget-object v4, v1, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v4}, Landroid/graphics/Rect;->width()I

    move-result v4

    int-to-float v4, v4

    div-float/2addr v4, v2

    sub-float/2addr v0, v4

    div-float/2addr v0, v3

    float-to-int v0, v0

    iput v0, v1, Lcom/unity3d/player/s;->l:I

    goto :goto_1da

    :cond_1c4
    iput v4, v1, Lcom/unity3d/player/s;->l:I

    iget-object v0, v1, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v0}, Landroid/graphics/Rect;->width()I

    move-result v0

    int-to-float v0, v0

    iget-object v4, v1, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v4}, Landroid/graphics/Rect;->height()I

    move-result v4

    int-to-float v4, v4

    mul-float/2addr v4, v2

    sub-float/2addr v0, v4

    div-float/2addr v0, v3

    float-to-int v0, v0

    iput v0, v1, Lcom/unity3d/player/s;->k:I

    :goto_1da
    iget-object v0, v1, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v0}, Landroid/graphics/Rect;->width()I

    move-result v0

    iget-object v2, v1, Lcom/unity3d/player/s;->f:Landroid/graphics/Rect;

    invoke-virtual {v2}, Landroid/graphics/Rect;->height()I

    move-result v2

    invoke-static {v0, v2}, Ljava/lang/Math;->min(II)I

    move-result v0

    div-int/lit8 v0, v0, 0x14

    iput v0, v1, Lcom/unity3d/player/s;->g:I

    .line 9
    :cond_1ee
    iget-object v0, v1, Lcom/unity3d/player/s;->b:Landroid/hardware/camera2/CameraDevice;

    if-eqz v0, :cond_1f4

    const/4 v4, 0x1

    goto :goto_1f5

    :cond_1f4
    const/4 v4, 0x0

    :goto_1f5
    return v4

    :catch_1f6
    move-exception v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x6

    invoke-static {v1, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    sget-object v0, Lcom/unity3d/player/s;->D:Ljava/util/concurrent/Semaphore;

    invoke-virtual {v0}, Ljava/util/concurrent/Semaphore;->release()V

    :goto_211
    const/4 v1, 0x0

    return v1

    :catch_213
    move-exception v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Camera2: Interrupted while trying to lock camera for opening "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x6

    invoke-static {v1, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    const/4 v2, 0x0

    return v2

    :cond_22d
    :goto_22d
    const/4 v1, 0x6

    const/4 v2, 0x0

    const-string v0, "Camera2: target FPS ranges are not avialable."

    invoke-static {v1, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    return v2

    :cond_235
    :goto_235
    move v2, v4

    return v2

    :catch_237
    move-exception v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x6

    invoke-static {v1, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    goto :goto_211
.end method

.method public b()Landroid/graphics/Rect;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/s;->e:Landroid/graphics/Rect;

    return-object p0
.end method

.method public c()V
    .registers 5

    iget-object v0, p0, Lcom/unity3d/player/s;->s:Ljava/lang/Object;

    monitor-enter v0

    :try_start_3
    iget-object v1, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;
    :try_end_5
    .catchall {:try_start_3 .. :try_end_5} :catchall_29

    if-eqz v1, :cond_27

    :try_start_7
    invoke-virtual {v1}, Landroid/hardware/camera2/CameraCaptureSession;->stopRepeating()V

    sget-object v1, Lcom/unity3d/player/r;->b:Lcom/unity3d/player/r;

    iput-object v1, p0, Lcom/unity3d/player/s;->w:Lcom/unity3d/player/r;
    :try_end_e
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_7 .. :try_end_e} :catch_f
    .catchall {:try_start_7 .. :try_end_e} :catchall_29

    goto :goto_27

    :catch_f
    move-exception p0

    const/4 v1, 0x6

    :try_start_11
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Camera2: CameraAccessException "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v1, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :cond_27
    :goto_27
    monitor-exit v0

    return-void

    :catchall_29
    move-exception p0

    monitor-exit v0
    :try_end_2b
    .catchall {:try_start_11 .. :try_end_2b} :catchall_29

    throw p0
.end method

.method public g()V
    .registers 5

    iget v0, p0, Lcom/unity3d/player/s;->t:I

    if-eqz v0, :cond_33

    iget-object v0, p0, Lcom/unity3d/player/s;->v:Landroid/view/Surface;

    if-nez v0, :cond_61

    new-instance v0, Landroid/graphics/SurfaceTexture;

    iget v1, p0, Lcom/unity3d/player/s;->t:I

    invoke-direct {v0, v1}, Landroid/graphics/SurfaceTexture;-><init>(I)V

    iput-object v0, p0, Lcom/unity3d/player/s;->u:Landroid/graphics/SurfaceTexture;

    iget-object v1, p0, Lcom/unity3d/player/s;->e:Landroid/graphics/Rect;

    invoke-virtual {v1}, Landroid/graphics/Rect;->width()I

    move-result v1

    iget-object v2, p0, Lcom/unity3d/player/s;->e:Landroid/graphics/Rect;

    invoke-virtual {v2}, Landroid/graphics/Rect;->height()I

    move-result v2

    invoke-virtual {v0, v1, v2}, Landroid/graphics/SurfaceTexture;->setDefaultBufferSize(II)V

    iget-object v0, p0, Lcom/unity3d/player/s;->u:Landroid/graphics/SurfaceTexture;

    iget-object v1, p0, Lcom/unity3d/player/s;->A:Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;

    iget-object v2, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {v0, v1, v2}, Landroid/graphics/SurfaceTexture;->setOnFrameAvailableListener(Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;Landroid/os/Handler;)V

    new-instance v0, Landroid/view/Surface;

    iget-object v1, p0, Lcom/unity3d/player/s;->u:Landroid/graphics/SurfaceTexture;

    invoke-direct {v0, v1}, Landroid/view/Surface;-><init>(Landroid/graphics/SurfaceTexture;)V

    :goto_30
    iput-object v0, p0, Lcom/unity3d/player/s;->v:Landroid/view/Surface;

    goto :goto_61

    :cond_33
    iget-object v0, p0, Lcom/unity3d/player/s;->v:Landroid/view/Surface;

    if-nez v0, :cond_61

    iget-object v0, p0, Lcom/unity3d/player/s;->o:Landroid/media/ImageReader;

    if-nez v0, :cond_61

    iget-object v0, p0, Lcom/unity3d/player/s;->e:Landroid/graphics/Rect;

    invoke-virtual {v0}, Landroid/graphics/Rect;->width()I

    move-result v0

    iget-object v1, p0, Lcom/unity3d/player/s;->e:Landroid/graphics/Rect;

    invoke-virtual {v1}, Landroid/graphics/Rect;->height()I

    move-result v1

    const/16 v2, 0x23

    const/4 v3, 0x2

    invoke-static {v0, v1, v2, v3}, Landroid/media/ImageReader;->newInstance(IIII)Landroid/media/ImageReader;

    move-result-object v0

    iput-object v0, p0, Lcom/unity3d/player/s;->o:Landroid/media/ImageReader;

    iget-object v1, p0, Lcom/unity3d/player/s;->z:Landroid/media/ImageReader$OnImageAvailableListener;

    iget-object v2, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {v0, v1, v2}, Landroid/media/ImageReader;->setOnImageAvailableListener(Landroid/media/ImageReader$OnImageAvailableListener;Landroid/os/Handler;)V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/unity3d/player/s;->p:Landroid/media/Image;

    iget-object v0, p0, Lcom/unity3d/player/s;->o:Landroid/media/ImageReader;

    invoke-virtual {v0}, Landroid/media/ImageReader;->getSurface()Landroid/view/Surface;

    move-result-object v0

    goto :goto_30

    :cond_61
    :goto_61
    :try_start_61
    iget-object v0, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    if-eqz v0, :cond_79

    iget-object v1, p0, Lcom/unity3d/player/s;->w:Lcom/unity3d/player/r;

    sget-object v2, Lcom/unity3d/player/r;->b:Lcom/unity3d/player/r;

    if-ne v1, v2, :cond_91

    iget-object v1, p0, Lcom/unity3d/player/s;->q:Landroid/hardware/camera2/CaptureRequest$Builder;

    invoke-virtual {v1}, Landroid/hardware/camera2/CaptureRequest$Builder;->build()Landroid/hardware/camera2/CaptureRequest;

    move-result-object v1

    iget-object v2, p0, Lcom/unity3d/player/s;->x:Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;

    iget-object v3, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {v0, v1, v2, v3}, Landroid/hardware/camera2/CameraCaptureSession;->setRepeatingRequest(Landroid/hardware/camera2/CaptureRequest;Landroid/hardware/camera2/CameraCaptureSession$CaptureCallback;Landroid/os/Handler;)I

    goto :goto_91

    :cond_79
    iget-object v0, p0, Lcom/unity3d/player/s;->b:Landroid/hardware/camera2/CameraDevice;

    const/4 v1, 0x1

    new-array v1, v1, [Landroid/view/Surface;

    const/4 v2, 0x0

    iget-object v3, p0, Lcom/unity3d/player/s;->v:Landroid/view/Surface;

    aput-object v3, v1, v2

    invoke-static {v1}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object v1

    new-instance v2, Lcom/unity3d/player/n;

    invoke-direct {v2, p0}, Lcom/unity3d/player/n;-><init>(Lcom/unity3d/player/s;)V

    iget-object v3, p0, Lcom/unity3d/player/s;->d:Landroid/os/Handler;

    invoke-virtual {v0, v1, v2, v3}, Landroid/hardware/camera2/CameraDevice;->createCaptureSession(Ljava/util/List;Landroid/hardware/camera2/CameraCaptureSession$StateCallback;Landroid/os/Handler;)V

    :cond_91
    :goto_91
    sget-object v0, Lcom/unity3d/player/r;->a:Lcom/unity3d/player/r;

    iput-object v0, p0, Lcom/unity3d/player/s;->w:Lcom/unity3d/player/r;
    :try_end_95
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_61 .. :try_end_95} :catch_96

    goto :goto_ae

    :catch_96
    move-exception p0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Camera2: CameraAccessException "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 v0, 0x6

    invoke-static {v0, p0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :goto_ae
    return-void
.end method

.method public h()V
    .registers 6

    iget-object v0, p0, Lcom/unity3d/player/s;->s:Ljava/lang/Object;

    monitor-enter v0

    :try_start_3
    iget-object v1, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;
    :try_end_5
    .catchall {:try_start_3 .. :try_end_5} :catchall_31

    if-eqz v1, :cond_2f

    :try_start_7
    invoke-virtual {v1}, Landroid/hardware/camera2/CameraCaptureSession;->abortCaptures()V
    :try_end_a
    .catch Landroid/hardware/camera2/CameraAccessException; {:try_start_7 .. :try_end_a} :catch_b
    .catchall {:try_start_7 .. :try_end_a} :catchall_31

    goto :goto_23

    :catch_b
    move-exception v1

    const/4 v2, 0x6

    :try_start_d
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Camera2: CameraAccessException "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v2, v1}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :goto_23
    iget-object v1, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    invoke-virtual {v1}, Landroid/hardware/camera2/CameraCaptureSession;->close()V

    const/4 v1, 0x0

    iput-object v1, p0, Lcom/unity3d/player/s;->r:Landroid/hardware/camera2/CameraCaptureSession;

    sget-object v1, Lcom/unity3d/player/r;->c:Lcom/unity3d/player/r;

    iput-object v1, p0, Lcom/unity3d/player/s;->w:Lcom/unity3d/player/r;

    :cond_2f
    monitor-exit v0

    return-void

    :catchall_31
    move-exception p0

    monitor-exit v0
    :try_end_33
    .catchall {:try_start_d .. :try_end_33} :catchall_31

    throw p0
.end method
