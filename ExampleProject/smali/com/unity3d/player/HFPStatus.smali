###### Class com.unity3d.player.HFPStatus (com.unity3d.player.HFPStatus)
.class public Lcom/unity3d/player/HFPStatus;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/unity3d/player/HFPStatus$a;
    }
.end annotation


# instance fields
.field private a:Landroid/content/Context;

.field private b:Landroid/content/BroadcastReceiver;

.field private c:Z

.field private d:Landroid/media/AudioManager;

.field private e:Z

.field private f:Lcom/unity3d/player/HFPStatus$a;


# direct methods
.method static bridge synthetic -$$Nest$fgetc(Lcom/unity3d/player/HFPStatus;)Z
    .registers 1

    iget-boolean p0, p0, Lcom/unity3d/player/HFPStatus;->c:Z

    return p0
.end method

.method static bridge synthetic -$$Nest$fgetd(Lcom/unity3d/player/HFPStatus;)Landroid/media/AudioManager;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/HFPStatus;->d:Landroid/media/AudioManager;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgete(Lcom/unity3d/player/HFPStatus;)Z
    .registers 1

    iget-boolean p0, p0, Lcom/unity3d/player/HFPStatus;->e:Z

    return p0
.end method

.method static bridge synthetic -$$Nest$fpute(Lcom/unity3d/player/HFPStatus;Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/HFPStatus;->e:Z

    return-void
.end method

.method static bridge synthetic -$$Nest$fputf(Lcom/unity3d/player/HFPStatus;Lcom/unity3d/player/HFPStatus$a;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/HFPStatus;->f:Lcom/unity3d/player/HFPStatus$a;

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;)V
    .registers 4

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/unity3d/player/HFPStatus;->b:Landroid/content/BroadcastReceiver;

    const/4 v1, 0x0

    iput-boolean v1, p0, Lcom/unity3d/player/HFPStatus;->c:Z

    iput-object v0, p0, Lcom/unity3d/player/HFPStatus;->d:Landroid/media/AudioManager;

    iput-boolean v1, p0, Lcom/unity3d/player/HFPStatus;->e:Z

    sget-object v0, Lcom/unity3d/player/HFPStatus$a;->a:Lcom/unity3d/player/HFPStatus$a;

    iput-object v0, p0, Lcom/unity3d/player/HFPStatus;->f:Lcom/unity3d/player/HFPStatus$a;

    iput-object p1, p0, Lcom/unity3d/player/HFPStatus;->a:Landroid/content/Context;

    const-string v0, "audio"

    invoke-virtual {p1, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Landroid/media/AudioManager;

    iput-object p1, p0, Lcom/unity3d/player/HFPStatus;->d:Landroid/media/AudioManager;

    invoke-direct {p0}, Lcom/unity3d/player/HFPStatus;->initHFPStatusJni()V

    return-void
.end method

.method private final native deinitHFPStatusJni()V
.end method

.method private final native initHFPStatusJni()V
.end method


# virtual methods
.method public a()V
    .registers 1

    invoke-virtual {p0}, Lcom/unity3d/player/HFPStatus;->clearHFPStat()V

    invoke-direct {p0}, Lcom/unity3d/player/HFPStatus;->deinitHFPStatusJni()V

    return-void
.end method

.method protected clearHFPStat()V
    .registers 3

    .line 1
    iget-object v0, p0, Lcom/unity3d/player/HFPStatus;->b:Landroid/content/BroadcastReceiver;

    if-eqz v0, :cond_c

    iget-object v1, p0, Lcom/unity3d/player/HFPStatus;->a:Landroid/content/Context;

    invoke-virtual {v1, v0}, Landroid/content/Context;->unregisterReceiver(Landroid/content/BroadcastReceiver;)V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/unity3d/player/HFPStatus;->b:Landroid/content/BroadcastReceiver;

    :cond_c
    sget-object v0, Lcom/unity3d/player/HFPStatus$a;->a:Lcom/unity3d/player/HFPStatus$a;

    iput-object v0, p0, Lcom/unity3d/player/HFPStatus;->f:Lcom/unity3d/player/HFPStatus$a;

    .line 2
    iget-boolean v0, p0, Lcom/unity3d/player/HFPStatus;->e:Z

    if-eqz v0, :cond_1c

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/unity3d/player/HFPStatus;->e:Z

    iget-object p0, p0, Lcom/unity3d/player/HFPStatus;->d:Landroid/media/AudioManager;

    invoke-virtual {p0}, Landroid/media/AudioManager;->stopBluetoothSco()V

    :cond_1c
    return-void
.end method

.method protected getHFPStat()Z
    .registers 2

    iget-object p0, p0, Lcom/unity3d/player/HFPStatus;->f:Lcom/unity3d/player/HFPStatus$a;

    sget-object v0, Lcom/unity3d/player/HFPStatus$a;->b:Lcom/unity3d/player/HFPStatus$a;

    if-ne p0, v0, :cond_8

    const/4 p0, 0x1

    goto :goto_9

    :cond_8
    const/4 p0, 0x0

    :goto_9
    return p0
.end method

.method protected requestHFPStat()V
    .registers 5

    invoke-virtual {p0}, Lcom/unity3d/player/HFPStatus;->clearHFPStat()V

    new-instance v0, Lcom/unity3d/player/HFPStatus$1;

    invoke-direct {v0, p0}, Lcom/unity3d/player/HFPStatus$1;-><init>(Lcom/unity3d/player/HFPStatus;)V

    iput-object v0, p0, Lcom/unity3d/player/HFPStatus;->b:Landroid/content/BroadcastReceiver;

    iget-object v1, p0, Lcom/unity3d/player/HFPStatus;->a:Landroid/content/Context;

    new-instance v2, Landroid/content/IntentFilter;

    const-string v3, "android.media.ACTION_SCO_AUDIO_STATE_UPDATED"

    invoke-direct {v2, v3}, Landroid/content/IntentFilter;-><init>(Ljava/lang/String;)V

    invoke-virtual {v1, v0, v2}, Landroid/content/Context;->registerReceiver(Landroid/content/BroadcastReceiver;Landroid/content/IntentFilter;)Landroid/content/Intent;

    const/4 v0, 0x1

    :try_start_17
    iput-boolean v0, p0, Lcom/unity3d/player/HFPStatus;->e:Z

    iget-object p0, p0, Lcom/unity3d/player/HFPStatus;->d:Landroid/media/AudioManager;

    invoke-virtual {p0}, Landroid/media/AudioManager;->startBluetoothSco()V
    :try_end_1e
    .catch Ljava/lang/NullPointerException; {:try_start_17 .. :try_end_1e} :catch_1f

    goto :goto_25

    :catch_1f
    const/4 p0, 0x5

    const-string v0, "startBluetoothSco() failed. no bluetooth device connected."

    invoke-static {p0, v0}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    :goto_25
    return-void
.end method

.method protected setHFPRecordingStat(Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/HFPStatus;->c:Z

    if-nez p1, :cond_a

    iget-object p0, p0, Lcom/unity3d/player/HFPStatus;->d:Landroid/media/AudioManager;

    const/4 p1, 0x0

    invoke-virtual {p0, p1}, Landroid/media/AudioManager;->setMode(I)V

    :cond_a
    return-void
.end method

###### Class com.unity3d.player.HFPStatus.AnonymousClass1 (com.unity3d.player.HFPStatus$1)
.class Lcom/unity3d/player/HFPStatus$1;
.super Landroid/content/BroadcastReceiver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/HFPStatus;->requestHFPStat()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/HFPStatus;


# direct methods
.method constructor <init>(Lcom/unity3d/player/HFPStatus;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/HFPStatus$1;->a:Lcom/unity3d/player/HFPStatus;

    invoke-direct {p0}, Landroid/content/BroadcastReceiver;-><init>()V

    return-void
.end method


# virtual methods
.method public onReceive(Landroid/content/Context;Landroid/content/Intent;)V
    .registers 4

    const-string p1, "android.media.extra.SCO_AUDIO_STATE"

    const/4 v0, -0x1

    invoke-virtual {p2, p1, v0}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result p1

    const/4 p2, 0x1

    if-eq p1, p2, :cond_b

    goto :goto_33

    :cond_b
    iget-object p1, p0, Lcom/unity3d/player/HFPStatus$1;->a:Lcom/unity3d/player/HFPStatus;

    sget-object p2, Lcom/unity3d/player/HFPStatus$a;->b:Lcom/unity3d/player/HFPStatus$a;

    invoke-static {p1, p2}, Lcom/unity3d/player/HFPStatus;->-$$Nest$fputf(Lcom/unity3d/player/HFPStatus;Lcom/unity3d/player/HFPStatus$a;)V

    .line 1
    invoke-static {p1}, Lcom/unity3d/player/HFPStatus;->-$$Nest$fgete(Lcom/unity3d/player/HFPStatus;)Z

    move-result p2

    if-eqz p2, :cond_23

    const/4 p2, 0x0

    invoke-static {p1, p2}, Lcom/unity3d/player/HFPStatus;->-$$Nest$fpute(Lcom/unity3d/player/HFPStatus;Z)V

    invoke-static {p1}, Lcom/unity3d/player/HFPStatus;->-$$Nest$fgetd(Lcom/unity3d/player/HFPStatus;)Landroid/media/AudioManager;

    move-result-object p1

    invoke-virtual {p1}, Landroid/media/AudioManager;->stopBluetoothSco()V

    .line 2
    :cond_23
    iget-object p0, p0, Lcom/unity3d/player/HFPStatus$1;->a:Lcom/unity3d/player/HFPStatus;

    invoke-static {p0}, Lcom/unity3d/player/HFPStatus;->-$$Nest$fgetc(Lcom/unity3d/player/HFPStatus;)Z

    move-result p1

    if-eqz p1, :cond_33

    invoke-static {p0}, Lcom/unity3d/player/HFPStatus;->-$$Nest$fgetd(Lcom/unity3d/player/HFPStatus;)Landroid/media/AudioManager;

    move-result-object p0

    const/4 p1, 0x3

    invoke-virtual {p0, p1}, Landroid/media/AudioManager;->setMode(I)V

    :cond_33
    :goto_33
    return-void
.end method

###### Class com.unity3d.player.HFPStatus.a (com.unity3d.player.HFPStatus$a)
.class final enum Lcom/unity3d/player/HFPStatus$a;
.super Ljava/lang/Enum;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/HFPStatus;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4018
    name = "a"
.end annotation


# static fields
.field public static final enum a:Lcom/unity3d/player/HFPStatus$a;

.field public static final enum b:Lcom/unity3d/player/HFPStatus$a;


# direct methods
.method static constructor <clinit>()V
    .registers 3

    new-instance v0, Lcom/unity3d/player/HFPStatus$a;

    const-string v1, "DISCONNECTED"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/unity3d/player/HFPStatus$a;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity3d/player/HFPStatus$a;->a:Lcom/unity3d/player/HFPStatus$a;

    new-instance v0, Lcom/unity3d/player/HFPStatus$a;

    const-string v1, "CONNECTED"

    const/4 v2, 0x1

    invoke-direct {v0, v1, v2}, Lcom/unity3d/player/HFPStatus$a;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity3d/player/HFPStatus$a;->b:Lcom/unity3d/player/HFPStatus$a;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3

    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method
