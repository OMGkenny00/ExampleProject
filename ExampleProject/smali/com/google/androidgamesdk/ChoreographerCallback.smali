###### Class com.google.androidgamesdk.ChoreographerCallback (com.google.androidgamesdk.ChoreographerCallback)
.class public Lcom/google/androidgamesdk/ChoreographerCallback;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/view/Choreographer$FrameCallback;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/androidgamesdk/ChoreographerCallback$b;
    }
.end annotation


# static fields
.field private static final LOG_TAG:Ljava/lang/String; = "ChoreographerCallback"


# instance fields
.field private mCookie:J

.field private mLooper:Lcom/google/androidgamesdk/ChoreographerCallback$b;


# direct methods
.method public constructor <init>(J)V
    .registers 3

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-wide p1, p0, Lcom/google/androidgamesdk/ChoreographerCallback;->mCookie:J

    new-instance p1, Lcom/google/androidgamesdk/ChoreographerCallback$b;

    const/4 p2, 0x0

    invoke-direct {p1, p0, p2}, Lcom/google/androidgamesdk/ChoreographerCallback$b;-><init>(Lcom/google/androidgamesdk/ChoreographerCallback;Lcom/google/androidgamesdk/ChoreographerCallback$b-IA;)V

    iput-object p1, p0, Lcom/google/androidgamesdk/ChoreographerCallback;->mLooper:Lcom/google/androidgamesdk/ChoreographerCallback$b;

    invoke-virtual {p1}, Ljava/lang/Thread;->start()V

    return-void
.end method


# virtual methods
.method public doFrame(J)V
    .registers 5

    iget-wide v0, p0, Lcom/google/androidgamesdk/ChoreographerCallback;->mCookie:J

    invoke-virtual {p0, v0, v1, p1, p2}, Lcom/google/androidgamesdk/ChoreographerCallback;->nOnChoreographer(JJ)V

    return-void
.end method

.method public native nOnChoreographer(JJ)V
.end method

.method public postFrameCallback()V
    .registers 3

    iget-object v0, p0, Lcom/google/androidgamesdk/ChoreographerCallback;->mLooper:Lcom/google/androidgamesdk/ChoreographerCallback$b;

    iget-object v0, v0, Lcom/google/androidgamesdk/ChoreographerCallback$b;->a:Landroid/os/Handler;

    new-instance v1, Lcom/google/androidgamesdk/ChoreographerCallback$a;

    invoke-direct {v1, p0}, Lcom/google/androidgamesdk/ChoreographerCallback$a;-><init>(Lcom/google/androidgamesdk/ChoreographerCallback;)V

    invoke-virtual {v0, v1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void
.end method

.method public postFrameCallbackDelayed(J)V
    .registers 4

    invoke-static {}, Landroid/view/Choreographer;->getInstance()Landroid/view/Choreographer;

    move-result-object v0

    invoke-virtual {v0, p0, p1, p2}, Landroid/view/Choreographer;->postFrameCallbackDelayed(Landroid/view/Choreographer$FrameCallback;J)V

    return-void
.end method

.method public terminate()V
    .registers 2

    iget-object v0, p0, Lcom/google/androidgamesdk/ChoreographerCallback;->mLooper:Lcom/google/androidgamesdk/ChoreographerCallback$b;

    iget-object v0, v0, Lcom/google/androidgamesdk/ChoreographerCallback$b;->a:Landroid/os/Handler;

    invoke-virtual {v0}, Landroid/os/Handler;->getLooper()Landroid/os/Looper;

    move-result-object v0

    invoke-virtual {v0}, Landroid/os/Looper;->quit()V

    :try_start_b
    iget-object p0, p0, Lcom/google/androidgamesdk/ChoreographerCallback;->mLooper:Lcom/google/androidgamesdk/ChoreographerCallback$b;

    invoke-virtual {p0}, Ljava/lang/Thread;->join()V
    :try_end_10
    .catch Ljava/lang/InterruptedException; {:try_start_b .. :try_end_10} :catch_10

    :catch_10
    return-void
.end method

###### Class com.google.androidgamesdk.ChoreographerCallback.a (com.google.androidgamesdk.ChoreographerCallback$a)
.class Lcom/google/androidgamesdk/ChoreographerCallback$a;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/google/androidgamesdk/ChoreographerCallback;->postFrameCallback()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/google/androidgamesdk/ChoreographerCallback;


# direct methods
.method constructor <init>(Lcom/google/androidgamesdk/ChoreographerCallback;)V
    .registers 2

    iput-object p1, p0, Lcom/google/androidgamesdk/ChoreographerCallback$a;->a:Lcom/google/androidgamesdk/ChoreographerCallback;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 2

    invoke-static {}, Landroid/view/Choreographer;->getInstance()Landroid/view/Choreographer;

    move-result-object v0

    iget-object p0, p0, Lcom/google/androidgamesdk/ChoreographerCallback$a;->a:Lcom/google/androidgamesdk/ChoreographerCallback;

    invoke-virtual {v0, p0}, Landroid/view/Choreographer;->postFrameCallback(Landroid/view/Choreographer$FrameCallback;)V

    return-void
.end method

###### Class com.google.androidgamesdk.ChoreographerCallback.b (com.google.androidgamesdk.ChoreographerCallback$b)
.class Lcom/google/androidgamesdk/ChoreographerCallback$b;
.super Ljava/lang/Thread;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/androidgamesdk/ChoreographerCallback;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x2
    name = "b"
.end annotation


# instance fields
.field public a:Landroid/os/Handler;


# direct methods
.method private constructor <init>(Lcom/google/androidgamesdk/ChoreographerCallback;)V
    .registers 2

    invoke-direct {p0}, Ljava/lang/Thread;-><init>()V

    return-void
.end method

.method synthetic constructor <init>(Lcom/google/androidgamesdk/ChoreographerCallback;Lcom/google/androidgamesdk/ChoreographerCallback$b-IA;)V
    .registers 3

    invoke-direct {p0, p1}, Lcom/google/androidgamesdk/ChoreographerCallback$b;-><init>(Lcom/google/androidgamesdk/ChoreographerCallback;)V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    const-string v0, "ChoreographerCallback"

    const-string v1, "Starting looper thread"

    invoke-static {v0, v1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    invoke-static {}, Landroid/os/Looper;->prepare()V

    new-instance v1, Landroid/os/Handler;

    invoke-direct {v1}, Landroid/os/Handler;-><init>()V

    iput-object v1, p0, Lcom/google/androidgamesdk/ChoreographerCallback$b;->a:Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->loop()V

    const-string p0, "Terminating looper thread"

    invoke-static {v0, p0}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    return-void
.end method

###### Class com.google.androidgamesdk.ChoreographerCallback.bIA (com.google.androidgamesdk.ChoreographerCallback$b-IA)
.class public final synthetic Lcom/google/androidgamesdk/ChoreographerCallback$b-IA;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"
