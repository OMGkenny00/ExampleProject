###### Class com.unity3d.player.P (com.unity3d.player.P)
.class Lcom/unity3d/player/P;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field final synthetic a:Ljava/lang/String;

.field final synthetic b:I

.field final synthetic c:I

.field final synthetic d:I

.field final synthetic e:Z

.field final synthetic f:J

.field final synthetic g:J

.field final synthetic h:Lcom/unity3d/player/U;


# direct methods
.method constructor <init>(Lcom/unity3d/player/U;Ljava/lang/String;IIIZJJ)V
    .registers 11

    iput-object p1, p0, Lcom/unity3d/player/P;->h:Lcom/unity3d/player/U;

    iput-object p2, p0, Lcom/unity3d/player/P;->a:Ljava/lang/String;

    iput p3, p0, Lcom/unity3d/player/P;->b:I

    iput p4, p0, Lcom/unity3d/player/P;->c:I

    iput p5, p0, Lcom/unity3d/player/P;->d:I

    iput-boolean p6, p0, Lcom/unity3d/player/P;->e:Z

    iput-wide p7, p0, Lcom/unity3d/player/P;->f:J

    iput-wide p9, p0, Lcom/unity3d/player/P;->g:J

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 15

    iget-object v0, p0, Lcom/unity3d/player/P;->h:Lcom/unity3d/player/U;

    invoke-static {v0}, Lcom/unity3d/player/U;->-$$Nest$fgetf(Lcom/unity3d/player/U;)Lcom/unity3d/player/M;

    move-result-object v1

    if-eqz v1, :cond_1c

    const/4 v0, 0x5

    const-string v1, "Video already playing"

    invoke-static {v0, v1}, Lcom/unity3d/player/u;->Log(ILjava/lang/String;)V

    iget-object p0, p0, Lcom/unity3d/player/P;->h:Lcom/unity3d/player/U;

    const/4 v0, 0x2

    invoke-static {p0, v0}, Lcom/unity3d/player/U;->-$$Nest$fputg(Lcom/unity3d/player/U;I)V

    invoke-static {p0}, Lcom/unity3d/player/U;->-$$Nest$fgetd(Lcom/unity3d/player/U;)Ljava/util/concurrent/Semaphore;

    move-result-object p0

    invoke-virtual {p0}, Ljava/util/concurrent/Semaphore;->release()V

    return-void

    :cond_1c
    new-instance v13, Lcom/unity3d/player/M;

    iget-object v1, p0, Lcom/unity3d/player/P;->h:Lcom/unity3d/player/U;

    invoke-static {v1}, Lcom/unity3d/player/U;->-$$Nest$fgetb(Lcom/unity3d/player/U;)Landroid/content/Context;

    move-result-object v2

    iget-object v3, p0, Lcom/unity3d/player/P;->a:Ljava/lang/String;

    iget v4, p0, Lcom/unity3d/player/P;->b:I

    iget v5, p0, Lcom/unity3d/player/P;->c:I

    iget v6, p0, Lcom/unity3d/player/P;->d:I

    iget-boolean v7, p0, Lcom/unity3d/player/P;->e:Z

    iget-wide v8, p0, Lcom/unity3d/player/P;->f:J

    iget-wide v10, p0, Lcom/unity3d/player/P;->g:J

    new-instance v12, Lcom/unity3d/player/O;

    invoke-direct {v12, p0}, Lcom/unity3d/player/O;-><init>(Lcom/unity3d/player/P;)V

    move-object v1, v13

    invoke-direct/range {v1 .. v12}, Lcom/unity3d/player/M;-><init>(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/K;)V

    invoke-static {v0, v13}, Lcom/unity3d/player/U;->-$$Nest$fputf(Lcom/unity3d/player/U;Lcom/unity3d/player/M;)V

    iget-object p0, p0, Lcom/unity3d/player/P;->h:Lcom/unity3d/player/U;

    invoke-static {p0}, Lcom/unity3d/player/U;->-$$Nest$fgetf(Lcom/unity3d/player/U;)Lcom/unity3d/player/M;

    move-result-object v0

    if-eqz v0, :cond_4d

    invoke-static {p0}, Lcom/unity3d/player/U;->-$$Nest$fgeta(Lcom/unity3d/player/U;)Lcom/unity3d/player/UnityPlayer;

    move-result-object p0

    invoke-virtual {p0, v0}, Landroid/widget/FrameLayout;->addView(Landroid/view/View;)V

    :cond_4d
    return-void
.end method
