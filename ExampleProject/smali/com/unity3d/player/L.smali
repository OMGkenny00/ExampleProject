###### Class com.unity3d.player.L (com.unity3d.player.L)
.class public Lcom/unity3d/player/L;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field private a:Lcom/unity3d/player/M;

.field private b:Z


# direct methods
.method static bridge synthetic -$$Nest$fputb(Lcom/unity3d/player/L;Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/L;->b:Z

    return-void
.end method

.method public constructor <init>(Lcom/unity3d/player/M;Lcom/unity3d/player/M;)V
    .registers 3

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p2, p0, Lcom/unity3d/player/L;->a:Lcom/unity3d/player/M;

    const/4 p1, 0x0

    iput-boolean p1, p0, Lcom/unity3d/player/L;->b:Z

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    const-wide/16 v0, 0x1388

    :try_start_2
    invoke-static {v0, v1}, Ljava/lang/Thread;->sleep(J)V
    :try_end_5
    .catch Ljava/lang/InterruptedException; {:try_start_2 .. :try_end_5} :catch_6

    goto :goto_d

    :catch_6
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/Thread;->interrupt()V

    :goto_d
    iget-boolean v0, p0, Lcom/unity3d/player/L;->b:Z

    if-nez v0, :cond_18

    sget v0, Lcom/unity3d/player/M;->y:I

    iget-object p0, p0, Lcom/unity3d/player/L;->a:Lcom/unity3d/player/M;

    invoke-virtual {p0}, Lcom/unity3d/player/M;->cancelOnPrepare()V

    :cond_18
    return-void
.end method
