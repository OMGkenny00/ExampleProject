###### Class com.unity3d.player.y (com.unity3d.player.y)
.class Lcom/unity3d/player/y;
.super Landroid/widget/EditText;


# instance fields
.field final synthetic a:Lcom/unity3d/player/B;


# direct methods
.method constructor <init>(Lcom/unity3d/player/B;Landroid/content/Context;)V
    .registers 3

    iput-object p1, p0, Lcom/unity3d/player/y;->a:Lcom/unity3d/player/B;

    invoke-direct {p0, p2}, Landroid/widget/EditText;-><init>(Landroid/content/Context;)V

    return-void
.end method


# virtual methods
.method public onKeyPreIme(ILandroid/view/KeyEvent;)Z
    .registers 6

    const/4 v0, 0x1

    const/4 v1, 0x4

    if-ne p1, v1, :cond_e

    iget-object p0, p0, Lcom/unity3d/player/y;->a:Lcom/unity3d/player/B;

    invoke-static {p0}, Lcom/unity3d/player/B;->-$$Nest$mb(Lcom/unity3d/player/B;)Ljava/lang/String;

    move-result-object p1

    invoke-static {p0, p1, v0}, Lcom/unity3d/player/B;->-$$Nest$ma(Lcom/unity3d/player/B;Ljava/lang/String;Z)V

    return v0

    :cond_e
    const/16 v1, 0x54

    if-ne p1, v1, :cond_13

    return v0

    :cond_13
    const/16 v1, 0x42

    if-ne p1, v1, :cond_31

    invoke-virtual {p2}, Landroid/view/KeyEvent;->getAction()I

    move-result v1

    if-nez v1, :cond_31

    invoke-virtual {p0}, Landroid/widget/EditText;->getInputType()I

    move-result v1

    const/high16 v2, 0x20000

    and-int/2addr v1, v2

    if-nez v1, :cond_31

    iget-object p0, p0, Lcom/unity3d/player/y;->a:Lcom/unity3d/player/B;

    invoke-static {p0}, Lcom/unity3d/player/B;->-$$Nest$mb(Lcom/unity3d/player/B;)Ljava/lang/String;

    move-result-object p1

    const/4 p2, 0x0

    invoke-static {p0, p1, p2}, Lcom/unity3d/player/B;->-$$Nest$ma(Lcom/unity3d/player/B;Ljava/lang/String;Z)V

    return v0

    :cond_31
    invoke-super {p0, p1, p2}, Landroid/widget/TextView;->onKeyPreIme(ILandroid/view/KeyEvent;)Z

    move-result p0

    return p0
.end method

.method protected onSelectionChanged(II)V
    .registers 3

    iget-object p0, p0, Lcom/unity3d/player/y;->a:Lcom/unity3d/player/B;

    invoke-static {p0}, Lcom/unity3d/player/B;->-$$Nest$fgetb(Lcom/unity3d/player/B;)Lcom/unity3d/player/UnityPlayer;

    move-result-object p0

    sub-int/2addr p2, p1

    invoke-virtual {p0, p1, p2}, Lcom/unity3d/player/UnityPlayer;->reportSoftInputSelection(II)V

    return-void
.end method

.method public onWindowFocusChanged(Z)V
    .registers 3

    invoke-super {p0, p1}, Landroid/widget/TextView;->onWindowFocusChanged(Z)V

    if-eqz p1, :cond_17

    iget-object p1, p0, Lcom/unity3d/player/y;->a:Lcom/unity3d/player/B;

    invoke-static {p1}, Lcom/unity3d/player/B;->-$$Nest$fgeta(Lcom/unity3d/player/B;)Landroid/content/Context;

    move-result-object p1

    const-string v0, "input_method"

    invoke-virtual {p1, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Landroid/view/inputmethod/InputMethodManager;

    const/4 v0, 0x0

    invoke-virtual {p1, p0, v0}, Landroid/view/inputmethod/InputMethodManager;->showSoftInput(Landroid/view/View;I)Z

    :cond_17
    return-void
.end method
