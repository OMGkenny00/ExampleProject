###### Class com.unity3d.player.Q (com.unity3d.player.Q)
.class Lcom/unity3d/player/Q;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field final synthetic a:Lcom/unity3d/player/U;


# direct methods
.method constructor <init>(Lcom/unity3d/player/U;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/Q;->a:Lcom/unity3d/player/U;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/Q;->a:Lcom/unity3d/player/U;

    invoke-static {p0}, Lcom/unity3d/player/U;->-$$Nest$fgeta(Lcom/unity3d/player/U;)Lcom/unity3d/player/UnityPlayer;

    move-result-object p0

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->pause()V

    return-void
.end method
