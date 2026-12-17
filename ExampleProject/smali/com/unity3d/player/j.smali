###### Class com.unity3d.player.C0016j (com.unity3d.player.j)
.class Lcom/unity3d/player/j;
.super Landroid/database/ContentObserver;


# instance fields
.field private final a:Lcom/unity3d/player/k;

.field private final b:Landroid/media/AudioManager;

.field private final c:I

.field private d:I


# direct methods
.method public constructor <init>(Lcom/unity3d/player/l;Landroid/os/Handler;Landroid/media/AudioManager;ILcom/unity3d/player/k;)V
    .registers 6

    invoke-direct {p0, p2}, Landroid/database/ContentObserver;-><init>(Landroid/os/Handler;)V

    iput-object p3, p0, Lcom/unity3d/player/j;->b:Landroid/media/AudioManager;

    iput p4, p0, Lcom/unity3d/player/j;->c:I

    iput-object p5, p0, Lcom/unity3d/player/j;->a:Lcom/unity3d/player/k;

    invoke-virtual {p3, p4}, Landroid/media/AudioManager;->getStreamVolume(I)I

    move-result p1

    iput p1, p0, Lcom/unity3d/player/j;->d:I

    return-void
.end method


# virtual methods
.method public deliverSelfNotifications()Z
    .registers 1

    invoke-super {p0}, Landroid/database/ContentObserver;->deliverSelfNotifications()Z

    move-result p0

    return p0
.end method

.method public onChange(ZLandroid/net/Uri;)V
    .registers 3

    iget-object p1, p0, Lcom/unity3d/player/j;->b:Landroid/media/AudioManager;

    if-eqz p1, :cond_1b

    iget-object p2, p0, Lcom/unity3d/player/j;->a:Lcom/unity3d/player/k;

    if-eqz p2, :cond_1b

    iget p2, p0, Lcom/unity3d/player/j;->c:I

    invoke-virtual {p1, p2}, Landroid/media/AudioManager;->getStreamVolume(I)I

    move-result p1

    iget p2, p0, Lcom/unity3d/player/j;->d:I

    if-eq p1, p2, :cond_1b

    iput p1, p0, Lcom/unity3d/player/j;->d:I

    iget-object p0, p0, Lcom/unity3d/player/j;->a:Lcom/unity3d/player/k;

    check-cast p0, Lcom/unity3d/player/AudioVolumeHandler;

    invoke-virtual {p0, p1}, Lcom/unity3d/player/AudioVolumeHandler;->onAudioVolumeChanged(I)V

    :cond_1b
    return-void
.end method
