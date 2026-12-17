###### Class com.unity3d.player.NetworkConnectivityNougat (com.unity3d.player.NetworkConnectivityNougat)
.class public Lcom/unity3d/player/NetworkConnectivityNougat;
.super Lcom/unity3d/player/NetworkConnectivity;


# instance fields
.field private b:I

.field private final c:Landroid/net/ConnectivityManager$NetworkCallback;


# direct methods
.method static bridge synthetic -$$Nest$fputb(Lcom/unity3d/player/NetworkConnectivityNougat;I)V
    .registers 2

    iput p1, p0, Lcom/unity3d/player/NetworkConnectivityNougat;->b:I

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;)V
    .registers 3

    invoke-direct {p0, p1}, Lcom/unity3d/player/NetworkConnectivity;-><init>(Landroid/content/Context;)V

    const/4 p1, 0x0

    iput p1, p0, Lcom/unity3d/player/NetworkConnectivityNougat;->b:I

    new-instance p1, Lcom/unity3d/player/NetworkConnectivityNougat$a;

    invoke-direct {p1, p0}, Lcom/unity3d/player/NetworkConnectivityNougat$a;-><init>(Lcom/unity3d/player/NetworkConnectivityNougat;)V

    iput-object p1, p0, Lcom/unity3d/player/NetworkConnectivityNougat;->c:Landroid/net/ConnectivityManager$NetworkCallback;

    iget-object v0, p0, Lcom/unity3d/player/NetworkConnectivity;->a:Landroid/net/ConnectivityManager;

    if-nez v0, :cond_12

    return-void

    :cond_12
    invoke-super {p0}, Lcom/unity3d/player/NetworkConnectivity;->b()I

    move-result v0

    iput v0, p0, Lcom/unity3d/player/NetworkConnectivityNougat;->b:I

    iget-object p0, p0, Lcom/unity3d/player/NetworkConnectivity;->a:Landroid/net/ConnectivityManager;

    invoke-virtual {p0, p1}, Landroid/net/ConnectivityManager;->registerDefaultNetworkCallback(Landroid/net/ConnectivityManager$NetworkCallback;)V

    return-void
.end method


# virtual methods
.method public a()V
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/NetworkConnectivity;->a:Landroid/net/ConnectivityManager;

    if-nez v0, :cond_5

    return-void

    :cond_5
    iget-object p0, p0, Lcom/unity3d/player/NetworkConnectivityNougat;->c:Landroid/net/ConnectivityManager$NetworkCallback;

    invoke-virtual {v0, p0}, Landroid/net/ConnectivityManager;->unregisterNetworkCallback(Landroid/net/ConnectivityManager$NetworkCallback;)V

    return-void
.end method

.method public b()I
    .registers 1

    iget p0, p0, Lcom/unity3d/player/NetworkConnectivityNougat;->b:I

    return p0
.end method

###### Class com.unity3d.player.NetworkConnectivityNougat.a (com.unity3d.player.NetworkConnectivityNougat$a)
.class Lcom/unity3d/player/NetworkConnectivityNougat$a;
.super Landroid/net/ConnectivityManager$NetworkCallback;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/NetworkConnectivityNougat;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/NetworkConnectivityNougat;


# direct methods
.method constructor <init>(Lcom/unity3d/player/NetworkConnectivityNougat;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/NetworkConnectivityNougat$a;->a:Lcom/unity3d/player/NetworkConnectivityNougat;

    invoke-direct {p0}, Landroid/net/ConnectivityManager$NetworkCallback;-><init>()V

    return-void
.end method


# virtual methods
.method public onAvailable(Landroid/net/Network;)V
    .registers 2

    invoke-super {p0, p1}, Landroid/net/ConnectivityManager$NetworkCallback;->onAvailable(Landroid/net/Network;)V

    return-void
.end method

.method public onCapabilitiesChanged(Landroid/net/Network;Landroid/net/NetworkCapabilities;)V
    .registers 3

    invoke-super {p0, p1, p2}, Landroid/net/ConnectivityManager$NetworkCallback;->onCapabilitiesChanged(Landroid/net/Network;Landroid/net/NetworkCapabilities;)V

    const/4 p1, 0x0

    invoke-virtual {p2, p1}, Landroid/net/NetworkCapabilities;->hasTransport(I)Z

    move-result p1

    iget-object p0, p0, Lcom/unity3d/player/NetworkConnectivityNougat$a;->a:Lcom/unity3d/player/NetworkConnectivityNougat;

    if-eqz p1, :cond_e

    const/4 p1, 0x1

    goto :goto_f

    :cond_e
    const/4 p1, 0x2

    :goto_f
    invoke-static {p0, p1}, Lcom/unity3d/player/NetworkConnectivityNougat;->-$$Nest$fputb(Lcom/unity3d/player/NetworkConnectivityNougat;I)V

    return-void
.end method

.method public onLost(Landroid/net/Network;)V
    .registers 2

    invoke-super {p0, p1}, Landroid/net/ConnectivityManager$NetworkCallback;->onLost(Landroid/net/Network;)V

    iget-object p0, p0, Lcom/unity3d/player/NetworkConnectivityNougat$a;->a:Lcom/unity3d/player/NetworkConnectivityNougat;

    const/4 p1, 0x0

    invoke-static {p0, p1}, Lcom/unity3d/player/NetworkConnectivityNougat;->-$$Nest$fputb(Lcom/unity3d/player/NetworkConnectivityNougat;I)V

    return-void
.end method

.method public onUnavailable()V
    .registers 2

    invoke-super {p0}, Landroid/net/ConnectivityManager$NetworkCallback;->onUnavailable()V

    iget-object p0, p0, Lcom/unity3d/player/NetworkConnectivityNougat$a;->a:Lcom/unity3d/player/NetworkConnectivityNougat;

    const/4 v0, 0x0

    invoke-static {p0, v0}, Lcom/unity3d/player/NetworkConnectivityNougat;->-$$Nest$fputb(Lcom/unity3d/player/NetworkConnectivityNougat;I)V

    return-void
.end method
