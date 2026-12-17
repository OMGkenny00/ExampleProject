###### Class com.unity3d.player.J (com.unity3d.player.J)
.class Lcom/unity3d/player/J;
.super Ljava/lang/Object;


# static fields
.field private static e:Z = false


# instance fields
.field private a:Z

.field private b:Z

.field private c:Z

.field private d:Z


# direct methods
.method constructor <init>()V
    .registers 3

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/unity3d/player/J;->a:Z

    iput-boolean v0, p0, Lcom/unity3d/player/J;->b:Z

    const/4 v1, 0x1

    iput-boolean v1, p0, Lcom/unity3d/player/J;->c:Z

    iput-boolean v0, p0, Lcom/unity3d/player/J;->d:Z

    return-void
.end method

.method static d()Z
    .registers 1

    sget-boolean v0, Lcom/unity3d/player/J;->e:Z

    return v0
.end method

.method static e()V
    .registers 1

    const/4 v0, 0x1

    sput-boolean v0, Lcom/unity3d/player/J;->e:Z

    return-void
.end method

.method static f()V
    .registers 1

    const/4 v0, 0x0

    sput-boolean v0, Lcom/unity3d/player/J;->e:Z

    return-void
.end method


# virtual methods
.method a()Z
    .registers 1

    iget-boolean p0, p0, Lcom/unity3d/player/J;->d:Z

    return p0
.end method

.method a(Z)Z
    .registers 3

    sget-boolean v0, Lcom/unity3d/player/J;->e:Z

    if-eqz v0, :cond_15

    if-eqz p1, :cond_7

    goto :goto_b

    :cond_7
    iget-boolean p1, p0, Lcom/unity3d/player/J;->a:Z

    if-eqz p1, :cond_15

    :goto_b
    iget-boolean p1, p0, Lcom/unity3d/player/J;->c:Z

    if-nez p1, :cond_15

    iget-boolean p0, p0, Lcom/unity3d/player/J;->b:Z

    if-nez p0, :cond_15

    const/4 p0, 0x1

    goto :goto_16

    :cond_15
    const/4 p0, 0x0

    :goto_16
    return p0
.end method

.method b(Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/J;->a:Z

    return-void
.end method

.method b()Z
    .registers 1

    iget-boolean p0, p0, Lcom/unity3d/player/J;->c:Z

    return p0
.end method

.method c(Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/J;->b:Z

    return-void
.end method

.method c()Z
    .registers 1

    iget-boolean p0, p0, Lcom/unity3d/player/J;->b:Z

    return p0
.end method

.method d(Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/J;->d:Z

    return-void
.end method

.method e(Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/J;->c:Z

    return-void
.end method

.method public toString()Ljava/lang/String;
    .registers 1

    invoke-super {p0}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method
