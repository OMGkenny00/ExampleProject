###### Class com.unity3d.player.C0015i (com.unity3d.player.i)
.class Lcom/unity3d/player/i;
.super Ljava/lang/Object;

# interfaces
.implements Lcom/unity3d/player/t;


# static fields
.field private static d:Lcom/unity3d/player/i;


# instance fields
.field private a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

.field private b:Ljava/util/HashSet;

.field private c:Ljava/lang/Object;


# direct methods
.method static bridge synthetic -$$Nest$fgeta(Lcom/unity3d/player/i;)Lcom/google/android/play/core/assetpacks/AssetPackManager;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetb(Lcom/unity3d/player/i;)Ljava/util/HashSet;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/i;->b:Ljava/util/HashSet;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetc(Lcom/unity3d/player/i;)Ljava/lang/Object;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/i;->c:Ljava/lang/Object;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fputc(Lcom/unity3d/player/i;Ljava/lang/Object;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/i;->c:Ljava/lang/Object;

    return-void
.end method

.method static bridge synthetic -$$Nest$sfgetd()Lcom/unity3d/player/i;
    .registers 1

    sget-object v0, Lcom/unity3d/player/i;->d:Lcom/unity3d/player/i;

    return-object v0
.end method

.method static bridge synthetic -$$Nest$sma(Ljava/lang/Throwable;)I
    .registers 1

    invoke-static {p0}, Lcom/unity3d/player/i;->a(Ljava/lang/Throwable;)I

    move-result p0

    return p0
.end method

.method private constructor <init>(Landroid/content/Context;)V
    .registers 3

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    sget-object v0, Lcom/unity3d/player/i;->d:Lcom/unity3d/player/i;

    if-nez v0, :cond_15

    invoke-static {p1}, Lcom/google/android/play/core/assetpacks/AssetPackManagerFactory;->getInstance(Landroid/content/Context;)Lcom/google/android/play/core/assetpacks/AssetPackManager;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    new-instance p1, Ljava/util/HashSet;

    invoke-direct {p1}, Ljava/util/HashSet;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/i;->b:Ljava/util/HashSet;

    return-void

    :cond_15
    new-instance p0, Ljava/lang/RuntimeException;

    const-string p1, "AssetPackManagerWrapper should be created only once. Use getInstance() instead."

    invoke-direct {p0, p1}, Ljava/lang/RuntimeException;-><init>(Ljava/lang/String;)V

    throw p0
.end method

.method private static a(Ljava/lang/Throwable;)I
    .registers 2

    :cond_0
    instance-of v0, p0, Lcom/google/android/play/core/assetpacks/AssetPackException;

    if-eqz v0, :cond_b

    check-cast p0, Lcom/google/android/play/core/assetpacks/AssetPackException;

    invoke-virtual {p0}, Lcom/google/android/play/core/assetpacks/AssetPackException;->getErrorCode()I

    move-result p0

    return p0

    :cond_b
    invoke-virtual {p0}, Ljava/lang/Throwable;->getCause()Ljava/lang/Throwable;

    move-result-object p0

    if-nez p0, :cond_0

    const/16 p0, -0x64

    return p0
.end method

.method public static a(Landroid/content/Context;)Lcom/unity3d/player/t;
    .registers 2

    sget-object v0, Lcom/unity3d/player/i;->d:Lcom/unity3d/player/i;

    if-nez v0, :cond_b

    new-instance v0, Lcom/unity3d/player/i;

    invoke-direct {v0, p0}, Lcom/unity3d/player/i;-><init>(Landroid/content/Context;)V

    sput-object v0, Lcom/unity3d/player/i;->d:Lcom/unity3d/player/i;

    :cond_b
    sget-object p0, Lcom/unity3d/player/i;->d:Lcom/unity3d/player/i;

    return-object p0
.end method


# virtual methods
.method public a(Lcom/unity3d/player/IAssetPackManagerDownloadStatusCallback;)Ljava/lang/Object;
    .registers 4

    new-instance v0, Lcom/unity3d/player/c;

    .line 1
    invoke-static {}, Landroid/os/Looper;->myLooper()Landroid/os/Looper;

    move-result-object v1

    invoke-direct {v0, p0, p1, v1}, Lcom/unity3d/player/c;-><init>(Lcom/unity3d/player/i;Lcom/unity3d/player/IAssetPackManagerDownloadStatusCallback;Landroid/os/Looper;)V

    .line 2
    iget-object p0, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    invoke-interface {p0, v0}, Lcom/google/android/play/core/assetpacks/AssetPackManager;->registerListener(Lcom/google/android/play/core/assetpacks/AssetPackStateUpdateListener;)V

    return-object v0
.end method

.method public a(Ljava/lang/String;)Ljava/lang/String;
    .registers 2

    iget-object p0, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    invoke-interface {p0, p1}, Lcom/google/android/play/core/assetpacks/AssetPackManager;->getPackLocation(Ljava/lang/String;)Lcom/google/android/play/core/assetpacks/AssetPackLocation;

    move-result-object p0

    if-nez p0, :cond_b

    const-string p0, ""

    return-object p0

    :cond_b
    invoke-virtual {p0}, Lcom/google/android/play/core/assetpacks/AssetPackLocation;->assetsPath()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method public a(Landroid/app/Activity;Lcom/unity3d/player/IAssetPackManagerMobileDataConfirmationCallback;)V
    .registers 3

    iget-object p0, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    invoke-interface {p0, p1}, Lcom/google/android/play/core/assetpacks/AssetPackManager;->showCellularDataConfirmation(Landroid/app/Activity;)Lcom/google/android/gms/tasks/Task;

    move-result-object p0

    new-instance p1, Lcom/unity3d/player/e;

    invoke-direct {p1, p2}, Lcom/unity3d/player/e;-><init>(Lcom/unity3d/player/IAssetPackManagerMobileDataConfirmationCallback;)V

    invoke-virtual {p0, p1}, Lcom/google/android/gms/tasks/Task;->addOnSuccessListener(Lcom/google/android/gms/tasks/OnSuccessListener;)Lcom/google/android/gms/tasks/Task;

    return-void
.end method

.method public a(Ljava/lang/Object;)V
    .registers 3

    instance-of v0, p1, Lcom/unity3d/player/c;

    if-nez v0, :cond_5

    return-void

    :cond_5
    iget-object p0, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    check-cast p1, Lcom/unity3d/player/c;

    invoke-interface {p0, p1}, Lcom/google/android/play/core/assetpacks/AssetPackManager;->unregisterListener(Lcom/google/android/play/core/assetpacks/AssetPackStateUpdateListener;)V

    return-void
.end method

.method public a([Ljava/lang/String;)V
    .registers 2

    iget-object p0, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    invoke-static {p1}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object p1

    invoke-interface {p0, p1}, Lcom/google/android/play/core/assetpacks/AssetPackManager;->cancel(Ljava/util/List;)Lcom/google/android/play/core/assetpacks/AssetPackStates;

    return-void
.end method

.method public a([Ljava/lang/String;Lcom/unity3d/player/IAssetPackManagerDownloadStatusCallback;)V
    .registers 8

    array-length v0, p1

    const/4 v1, 0x0

    :goto_2
    if-ge v1, v0, :cond_1b

    aget-object v2, p1, v1

    iget-object v3, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    invoke-static {v2}, Ljava/util/Collections;->singletonList(Ljava/lang/Object;)Ljava/util/List;

    move-result-object v4

    invoke-interface {v3, v4}, Lcom/google/android/play/core/assetpacks/AssetPackManager;->getPackStates(Ljava/util/List;)Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/unity3d/player/f;

    invoke-direct {v4, p2, v2}, Lcom/unity3d/player/f;-><init>(Lcom/unity3d/player/IAssetPackManagerDownloadStatusCallback;Ljava/lang/String;)V

    invoke-virtual {v3, v4}, Lcom/google/android/gms/tasks/Task;->addOnCompleteListener(Lcom/google/android/gms/tasks/OnCompleteListener;)Lcom/google/android/gms/tasks/Task;

    add-int/lit8 v1, v1, 0x1

    goto :goto_2

    :cond_1b
    return-void
.end method

.method public a([Ljava/lang/String;Lcom/unity3d/player/IAssetPackManagerStatusQueryCallback;)V
    .registers 4

    iget-object p0, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    invoke-static {p1}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object v0

    invoke-interface {p0, v0}, Lcom/google/android/play/core/assetpacks/AssetPackManager;->getPackStates(Ljava/util/List;)Lcom/google/android/gms/tasks/Task;

    move-result-object p0

    new-instance v0, Lcom/unity3d/player/h;

    invoke-direct {v0, p2, p1}, Lcom/unity3d/player/h;-><init>(Lcom/unity3d/player/IAssetPackManagerStatusQueryCallback;[Ljava/lang/String;)V

    invoke-virtual {p0, v0}, Lcom/google/android/gms/tasks/Task;->addOnCompleteListener(Lcom/google/android/gms/tasks/OnCompleteListener;)Lcom/google/android/gms/tasks/Task;

    return-void
.end method

.method public b(Ljava/lang/String;)V
    .registers 2

    iget-object p0, p0, Lcom/unity3d/player/i;->a:Lcom/google/android/play/core/assetpacks/AssetPackManager;

    invoke-interface {p0, p1}, Lcom/google/android/play/core/assetpacks/AssetPackManager;->removePack(Ljava/lang/String;)Lcom/google/android/gms/tasks/Task;

    return-void
.end method
