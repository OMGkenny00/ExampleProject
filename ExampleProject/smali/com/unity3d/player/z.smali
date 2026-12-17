###### Class com.unity3d.player.z (com.unity3d.player.z)
.class Lcom/unity3d/player/z;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/widget/TextView$OnEditorActionListener;


# instance fields
.field final synthetic a:Lcom/unity3d/player/B;


# direct methods
.method constructor <init>(Lcom/unity3d/player/B;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/z;->a:Lcom/unity3d/player/B;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onEditorAction(Landroid/widget/TextView;ILandroid/view/KeyEvent;)Z
    .registers 4

    const/4 p1, 0x0

    const/4 p3, 0x6

    if-ne p2, p3, :cond_d

    iget-object p0, p0, Lcom/unity3d/player/z;->a:Lcom/unity3d/player/B;

    invoke-static {p0}, Lcom/unity3d/player/B;->-$$Nest$mb(Lcom/unity3d/player/B;)Ljava/lang/String;

    move-result-object p2

    invoke-static {p0, p2, p1}, Lcom/unity3d/player/B;->-$$Nest$ma(Lcom/unity3d/player/B;Ljava/lang/String;Z)V

    :cond_d
    return p1
.end method
