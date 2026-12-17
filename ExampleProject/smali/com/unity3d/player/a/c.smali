###### Class com.unity3d.player.a.c (com.unity3d.player.a.c)
.class Lcom/unity3d/player/a/c;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field private a:Lcom/unity3d/player/IPermissionRequestCallbacks;

.field private b:Ljava/lang/String;

.field private c:I

.field private d:Z


# direct methods
.method constructor <init>(Lcom/unity3d/player/a/d;Lcom/unity3d/player/IPermissionRequestCallbacks;Ljava/lang/String;IZ)V
    .registers 6

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p2, p0, Lcom/unity3d/player/a/c;->a:Lcom/unity3d/player/IPermissionRequestCallbacks;

    iput-object p3, p0, Lcom/unity3d/player/a/c;->b:Ljava/lang/String;

    iput p4, p0, Lcom/unity3d/player/a/c;->c:I

    iput-boolean p5, p0, Lcom/unity3d/player/a/c;->d:Z

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    iget v0, p0, Lcom/unity3d/player/a/c;->c:I

    const/4 v1, -0x1

    if-ne v0, v1, :cond_20

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x1e

    if-ge v0, v1, :cond_18

    iget-boolean v0, p0, Lcom/unity3d/player/a/c;->d:Z

    if-eqz v0, :cond_10

    goto :goto_18

    :cond_10
    iget-object v0, p0, Lcom/unity3d/player/a/c;->a:Lcom/unity3d/player/IPermissionRequestCallbacks;

    iget-object p0, p0, Lcom/unity3d/player/a/c;->b:Ljava/lang/String;

    invoke-interface {v0, p0}, Lcom/unity3d/player/IPermissionRequestCallbacks;->onPermissionDeniedAndDontAskAgain(Ljava/lang/String;)V

    goto :goto_29

    :cond_18
    :goto_18
    iget-object v0, p0, Lcom/unity3d/player/a/c;->a:Lcom/unity3d/player/IPermissionRequestCallbacks;

    iget-object p0, p0, Lcom/unity3d/player/a/c;->b:Ljava/lang/String;

    invoke-interface {v0, p0}, Lcom/unity3d/player/IPermissionRequestCallbacks;->onPermissionDenied(Ljava/lang/String;)V

    goto :goto_29

    :cond_20
    if-nez v0, :cond_29

    iget-object v0, p0, Lcom/unity3d/player/a/c;->a:Lcom/unity3d/player/IPermissionRequestCallbacks;

    iget-object p0, p0, Lcom/unity3d/player/a/c;->b:Ljava/lang/String;

    invoke-interface {v0, p0}, Lcom/unity3d/player/IPermissionRequestCallbacks;->onPermissionGranted(Ljava/lang/String;)V

    :cond_29
    :goto_29
    return-void
.end method
