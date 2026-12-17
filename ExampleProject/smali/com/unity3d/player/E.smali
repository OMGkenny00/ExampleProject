###### Class com.unity3d.player.E (com.unity3d.player.E)
.class Lcom/unity3d/player/E;
.super Landroid/database/ContentObserver;


# instance fields
.field private a:Lcom/unity3d/player/D;


# direct methods
.method public constructor <init>(Lcom/unity3d/player/F;Landroid/os/Handler;Lcom/unity3d/player/D;)V
    .registers 4

    invoke-direct {p0, p2}, Landroid/database/ContentObserver;-><init>(Landroid/os/Handler;)V

    iput-object p3, p0, Lcom/unity3d/player/E;->a:Lcom/unity3d/player/D;

    return-void
.end method


# virtual methods
.method public deliverSelfNotifications()Z
    .registers 1

    invoke-super {p0}, Landroid/database/ContentObserver;->deliverSelfNotifications()Z

    move-result p0

    return p0
.end method

.method public onChange(Z)V
    .registers 2

    iget-object p0, p0, Lcom/unity3d/player/E;->a:Lcom/unity3d/player/D;

    if-eqz p0, :cond_9

    check-cast p0, Lcom/unity3d/player/OrientationLockListener;

    invoke-virtual {p0, p1}, Lcom/unity3d/player/OrientationLockListener;->a(Z)V

    :cond_9
    return-void
.end method
