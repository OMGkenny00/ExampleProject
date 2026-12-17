###### Class com.unity3d.player.a.b (com.unity3d.player.a.b)
.class Lcom/unity3d/player/a/b;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field final synthetic a:[Ljava/lang/String;

.field final synthetic b:Lcom/unity3d/player/a/d;


# direct methods
.method constructor <init>(Lcom/unity3d/player/a/d;[Ljava/lang/String;)V
    .registers 3

    iput-object p1, p0, Lcom/unity3d/player/a/b;->b:Lcom/unity3d/player/a/d;

    iput-object p2, p0, Lcom/unity3d/player/a/b;->a:[Ljava/lang/String;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 6

    iget-object v0, p0, Lcom/unity3d/player/a/b;->b:Lcom/unity3d/player/a/d;

    iget-object p0, p0, Lcom/unity3d/player/a/b;->a:[Ljava/lang/String;

    invoke-virtual {v0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    .line 1
    array-length v1, p0

    const/4 v2, 0x0

    :goto_9
    if-ge v2, v1, :cond_17

    aget-object v3, p0, v2

    invoke-static {v0}, Lcom/unity3d/player/a/d;->-$$Nest$fgeta(Lcom/unity3d/player/a/d;)Lcom/unity3d/player/IPermissionRequestCallbacks;

    move-result-object v4

    invoke-interface {v4, v3}, Lcom/unity3d/player/IPermissionRequestCallbacks;->onPermissionDenied(Ljava/lang/String;)V

    add-int/lit8 v2, v2, 0x1

    goto :goto_9

    :cond_17
    return-void
.end method
