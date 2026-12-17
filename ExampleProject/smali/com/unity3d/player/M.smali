###### Class com.unity3d.player.M (com.unity3d.player.M)
.class public Lcom/unity3d/player/M;
.super Landroid/widget/FrameLayout;

# interfaces
.implements Landroid/media/MediaPlayer$OnBufferingUpdateListener;
.implements Landroid/media/MediaPlayer$OnCompletionListener;
.implements Landroid/media/MediaPlayer$OnPreparedListener;
.implements Landroid/media/MediaPlayer$OnVideoSizeChangedListener;
.implements Landroid/view/SurfaceHolder$Callback;
.implements Landroid/widget/MediaController$MediaPlayerControl;


# static fields
.field public static final synthetic y:I


# instance fields
.field private final a:Landroid/content/Context;

.field private final b:Landroid/view/SurfaceView;

.field private final c:Landroid/view/SurfaceHolder;

.field private final d:Ljava/lang/String;

.field private final e:I

.field private final f:I

.field private final g:Z

.field private final h:J

.field private final i:J

.field private final j:Landroid/widget/FrameLayout;

.field private k:I

.field private l:I

.field private m:I

.field private n:I

.field private o:Landroid/media/MediaPlayer;

.field private p:Landroid/widget/MediaController;

.field private q:Z

.field private r:Z

.field private s:I

.field private t:Z

.field private u:Z

.field private v:Lcom/unity3d/player/K;

.field private w:Lcom/unity3d/player/L;

.field private volatile x:I


# direct methods
.method protected constructor <init>(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/K;)V
    .registers 13

    invoke-direct {p0, p1}, Landroid/widget/FrameLayout;-><init>(Landroid/content/Context;)V

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/unity3d/player/M;->q:Z

    iput-boolean v0, p0, Lcom/unity3d/player/M;->r:Z

    iput v0, p0, Lcom/unity3d/player/M;->s:I

    iput-boolean v0, p0, Lcom/unity3d/player/M;->t:Z

    iput-boolean v0, p0, Lcom/unity3d/player/M;->u:Z

    iput v0, p0, Lcom/unity3d/player/M;->x:I

    iput-object p11, p0, Lcom/unity3d/player/M;->v:Lcom/unity3d/player/K;

    iput-object p1, p0, Lcom/unity3d/player/M;->a:Landroid/content/Context;

    iput-object p0, p0, Lcom/unity3d/player/M;->j:Landroid/widget/FrameLayout;

    new-instance p11, Landroid/view/SurfaceView;

    invoke-direct {p11, p1}, Landroid/view/SurfaceView;-><init>(Landroid/content/Context;)V

    iput-object p11, p0, Lcom/unity3d/player/M;->b:Landroid/view/SurfaceView;

    invoke-virtual {p11}, Landroid/view/SurfaceView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object v0

    iput-object v0, p0, Lcom/unity3d/player/M;->c:Landroid/view/SurfaceHolder;

    invoke-interface {v0, p0}, Landroid/view/SurfaceHolder;->addCallback(Landroid/view/SurfaceHolder$Callback;)V

    invoke-virtual {p0, p3}, Landroid/widget/FrameLayout;->setBackgroundColor(I)V

    invoke-virtual {p0, p11}, Landroid/widget/FrameLayout;->addView(Landroid/view/View;)V

    const-string p3, "window"

    invoke-virtual {p1, p3}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Landroid/view/WindowManager;

    invoke-interface {p1}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    iput-object p2, p0, Lcom/unity3d/player/M;->d:Ljava/lang/String;

    iput p4, p0, Lcom/unity3d/player/M;->e:I

    iput p5, p0, Lcom/unity3d/player/M;->f:I

    iput-boolean p6, p0, Lcom/unity3d/player/M;->g:Z

    iput-wide p7, p0, Lcom/unity3d/player/M;->h:J

    iput-wide p9, p0, Lcom/unity3d/player/M;->i:J

    const/4 p1, 0x1

    invoke-virtual {p0, p1}, Landroid/widget/FrameLayout;->setFocusable(Z)V

    invoke-virtual {p0, p1}, Landroid/widget/FrameLayout;->setFocusableInTouchMode(Z)V

    return-void
.end method

.method private a(I)V
    .registers 2

    iput p1, p0, Lcom/unity3d/player/M;->x:I

    iget-object p1, p0, Lcom/unity3d/player/M;->v:Lcom/unity3d/player/K;

    if-eqz p1, :cond_d

    iget p0, p0, Lcom/unity3d/player/M;->x:I

    check-cast p1, Lcom/unity3d/player/O;

    invoke-virtual {p1, p0}, Lcom/unity3d/player/O;->a(I)V

    :cond_d
    return-void
.end method


# virtual methods
.method a()Z
    .registers 1

    iget-boolean p0, p0, Lcom/unity3d/player/M;->t:Z

    return p0
.end method

.method public canPause()Z
    .registers 1

    const/4 p0, 0x1

    return p0
.end method

.method public canSeekBackward()Z
    .registers 1

    const/4 p0, 0x1

    return p0
.end method

.method public canSeekForward()Z
    .registers 1

    const/4 p0, 0x1

    return p0
.end method

.method public cancelOnPrepare()V
    .registers 2

    const/4 v0, 0x2

    invoke-direct {p0, v0}, Lcom/unity3d/player/M;->a(I)V

    return-void
.end method

.method protected destroyPlayer()V
    .registers 2

    iget-boolean v0, p0, Lcom/unity3d/player/M;->t:Z

    if-nez v0, :cond_7

    invoke-virtual {p0}, Lcom/unity3d/player/M;->pause()V

    :cond_7
    invoke-virtual {p0}, Lcom/unity3d/player/M;->doCleanUp()V

    return-void
.end method

.method protected doCleanUp()V
    .registers 4

    iget-object v0, p0, Lcom/unity3d/player/M;->w:Lcom/unity3d/player/L;

    const/4 v1, 0x0

    if-eqz v0, :cond_b

    const/4 v2, 0x1

    .line 1
    invoke-static {v0, v2}, Lcom/unity3d/player/L;->-$$Nest$fputb(Lcom/unity3d/player/L;Z)V

    .line 2
    iput-object v1, p0, Lcom/unity3d/player/M;->w:Lcom/unity3d/player/L;

    :cond_b
    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_19

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->reset()V

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->release()V

    iput-object v1, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    :cond_19
    const/4 v0, 0x0

    iput v0, p0, Lcom/unity3d/player/M;->m:I

    iput v0, p0, Lcom/unity3d/player/M;->n:I

    iput-boolean v0, p0, Lcom/unity3d/player/M;->r:Z

    iput-boolean v0, p0, Lcom/unity3d/player/M;->q:Z

    return-void
.end method

.method public exitOnKeypress(ILandroid/view/KeyEvent;)Z
    .registers 5

    const/4 v0, 0x4

    if-eq p1, v0, :cond_13

    iget v0, p0, Lcom/unity3d/player/M;->e:I

    const/4 v1, 0x2

    if-ne v0, v1, :cond_11

    if-eqz p1, :cond_11

    invoke-virtual {p2}, Landroid/view/KeyEvent;->isSystem()Z

    move-result p1

    if-nez p1, :cond_11

    goto :goto_13

    :cond_11
    const/4 p0, 0x0

    return p0

    :cond_13
    :goto_13
    invoke-virtual {p0}, Lcom/unity3d/player/M;->destroyPlayer()V

    const/4 p1, 0x3

    invoke-direct {p0, p1}, Lcom/unity3d/player/M;->a(I)V

    const/4 p0, 0x1

    return p0
.end method

.method public getAudioSessionId()I
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-nez p0, :cond_6

    const/4 p0, 0x0

    goto :goto_a

    :cond_6
    invoke-virtual {p0}, Landroid/media/MediaPlayer;->getAudioSessionId()I

    move-result p0

    :goto_a
    return p0
.end method

.method public getBufferPercentage()I
    .registers 2

    iget-boolean v0, p0, Lcom/unity3d/player/M;->g:Z

    if-eqz v0, :cond_7

    iget p0, p0, Lcom/unity3d/player/M;->s:I

    goto :goto_9

    :cond_7
    const/16 p0, 0x64

    :goto_9
    return p0
.end method

.method public getCurrentPosition()I
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-nez p0, :cond_6

    const/4 p0, 0x0

    return p0

    :cond_6
    invoke-virtual {p0}, Landroid/media/MediaPlayer;->getCurrentPosition()I

    move-result p0

    return p0
.end method

.method public getDuration()I
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-nez p0, :cond_6

    const/4 p0, 0x0

    return p0

    :cond_6
    invoke-virtual {p0}, Landroid/media/MediaPlayer;->getDuration()I

    move-result p0

    return p0
.end method

.method public isPlaying()Z
    .registers 4

    iget-boolean v0, p0, Lcom/unity3d/player/M;->r:Z

    const/4 v1, 0x0

    const/4 v2, 0x1

    if-eqz v0, :cond_c

    iget-boolean v0, p0, Lcom/unity3d/player/M;->q:Z

    if-eqz v0, :cond_c

    move v0, v2

    goto :goto_d

    :cond_c
    move v0, v1

    :goto_d
    iget-object p0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-nez p0, :cond_14

    xor-int/lit8 p0, v0, 0x1

    return p0

    :cond_14
    invoke-virtual {p0}, Landroid/media/MediaPlayer;->isPlaying()Z

    move-result p0

    if-nez p0, :cond_1c

    if-nez v0, :cond_1d

    :cond_1c
    move v1, v2

    :cond_1d
    return v1
.end method

.method public onBufferingUpdate(Landroid/media/MediaPlayer;I)V
    .registers 3

    iput p2, p0, Lcom/unity3d/player/M;->s:I

    return-void
.end method

.method public onCompletion(Landroid/media/MediaPlayer;)V
    .registers 2

    invoke-virtual {p0}, Lcom/unity3d/player/M;->destroyPlayer()V

    const/4 p1, 0x3

    invoke-direct {p0, p1}, Lcom/unity3d/player/M;->a(I)V

    return-void
.end method

.method public onKeyDown(ILandroid/view/KeyEvent;)Z
    .registers 4

    invoke-virtual {p0, p1, p2}, Lcom/unity3d/player/M;->exitOnKeypress(ILandroid/view/KeyEvent;)Z

    move-result v0

    if-eqz v0, :cond_8

    const/4 p0, 0x1

    return p0

    :cond_8
    iget-object v0, p0, Lcom/unity3d/player/M;->p:Landroid/widget/MediaController;

    if-eqz v0, :cond_11

    invoke-virtual {v0, p1, p2}, Landroid/widget/MediaController;->onKeyDown(ILandroid/view/KeyEvent;)Z

    move-result p0

    goto :goto_15

    :cond_11
    invoke-super {p0, p1, p2}, Landroid/view/View;->onKeyDown(ILandroid/view/KeyEvent;)Z

    move-result p0

    :goto_15
    return p0
.end method

.method public onKeyUp(ILandroid/view/KeyEvent;)Z
    .registers 4

    invoke-virtual {p0, p1, p2}, Lcom/unity3d/player/M;->exitOnKeypress(ILandroid/view/KeyEvent;)Z

    move-result v0

    if-eqz v0, :cond_8

    const/4 p0, 0x1

    return p0

    :cond_8
    iget-object v0, p0, Lcom/unity3d/player/M;->p:Landroid/widget/MediaController;

    if-eqz v0, :cond_11

    invoke-virtual {v0, p1, p2}, Landroid/widget/MediaController;->onKeyUp(ILandroid/view/KeyEvent;)Z

    move-result p0

    goto :goto_15

    :cond_11
    invoke-super {p0, p1, p2}, Landroid/view/View;->onKeyUp(ILandroid/view/KeyEvent;)Z

    move-result p0

    :goto_15
    return p0
.end method

.method public onPrepared(Landroid/media/MediaPlayer;)V
    .registers 4

    iget-object p1, p0, Lcom/unity3d/player/M;->w:Lcom/unity3d/player/L;

    const/4 v0, 0x1

    if-eqz p1, :cond_b

    .line 1
    invoke-static {p1, v0}, Lcom/unity3d/player/L;->-$$Nest$fputb(Lcom/unity3d/player/L;Z)V

    const/4 p1, 0x0

    .line 2
    iput-object p1, p0, Lcom/unity3d/player/M;->w:Lcom/unity3d/player/L;

    :cond_b
    iget p1, p0, Lcom/unity3d/player/M;->e:I

    if-eqz p1, :cond_11

    if-ne p1, v0, :cond_45

    :cond_11
    new-instance p1, Landroid/widget/MediaController;

    iget-object v1, p0, Lcom/unity3d/player/M;->a:Landroid/content/Context;

    invoke-direct {p1, v1}, Landroid/widget/MediaController;-><init>(Landroid/content/Context;)V

    iput-object p1, p0, Lcom/unity3d/player/M;->p:Landroid/widget/MediaController;

    invoke-virtual {p1, p0}, Landroid/widget/MediaController;->setMediaPlayer(Landroid/widget/MediaController$MediaPlayerControl;)V

    iget-object p1, p0, Lcom/unity3d/player/M;->p:Landroid/widget/MediaController;

    invoke-virtual {p1, p0}, Landroid/widget/MediaController;->setAnchorView(Landroid/view/View;)V

    iget-object p1, p0, Lcom/unity3d/player/M;->p:Landroid/widget/MediaController;

    invoke-virtual {p1, v0}, Landroid/widget/MediaController;->setEnabled(Z)V

    iget-object p1, p0, Lcom/unity3d/player/M;->a:Landroid/content/Context;

    instance-of v1, p1, Landroid/app/Activity;

    if-eqz v1, :cond_40

    check-cast p1, Landroid/app/Activity;

    iget-object v1, p0, Lcom/unity3d/player/M;->p:Landroid/widget/MediaController;

    invoke-virtual {p1}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object p1

    invoke-virtual {p1}, Landroid/view/Window;->getDecorView()Landroid/view/View;

    move-result-object p1

    invoke-virtual {p1}, Landroid/view/View;->getSystemUiVisibility()I

    move-result p1

    invoke-virtual {v1, p1}, Landroid/widget/MediaController;->setSystemUiVisibility(I)V

    :cond_40
    iget-object p1, p0, Lcom/unity3d/player/M;->p:Landroid/widget/MediaController;

    invoke-virtual {p1}, Landroid/widget/MediaController;->show()V

    :cond_45
    iput-boolean v0, p0, Lcom/unity3d/player/M;->r:Z

    iget-boolean p1, p0, Lcom/unity3d/player/M;->q:Z

    if-eqz p1, :cond_5f

    .line 3
    invoke-virtual {p0}, Lcom/unity3d/player/M;->isPlaying()Z

    move-result p1

    if-eqz p1, :cond_52

    goto :goto_5f

    :cond_52
    invoke-direct {p0, v0}, Lcom/unity3d/player/M;->a(I)V

    invoke-virtual {p0}, Lcom/unity3d/player/M;->updateVideoLayout()V

    iget-boolean p1, p0, Lcom/unity3d/player/M;->t:Z

    if-nez p1, :cond_5f

    invoke-virtual {p0}, Lcom/unity3d/player/M;->start()V

    :cond_5f
    :goto_5f
    return-void
.end method

.method public onTouchEvent(Landroid/view/MotionEvent;)Z
    .registers 5

    invoke-virtual {p1}, Landroid/view/MotionEvent;->getAction()I

    move-result v0

    and-int/lit16 v0, v0, 0xff

    iget v1, p0, Lcom/unity3d/player/M;->e:I

    const/4 v2, 0x2

    if-ne v1, v2, :cond_16

    if-nez v0, :cond_16

    invoke-virtual {p0}, Lcom/unity3d/player/M;->destroyPlayer()V

    const/4 p1, 0x3

    invoke-direct {p0, p1}, Lcom/unity3d/player/M;->a(I)V

    const/4 p0, 0x1

    return p0

    :cond_16
    iget-object v0, p0, Lcom/unity3d/player/M;->p:Landroid/widget/MediaController;

    if-eqz v0, :cond_1f

    invoke-virtual {v0, p1}, Landroid/widget/MediaController;->onTouchEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    goto :goto_23

    :cond_1f
    invoke-super {p0, p1}, Landroid/view/View;->onTouchEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    :goto_23
    return p0
.end method

.method public onVideoSizeChanged(Landroid/media/MediaPlayer;II)V
    .registers 4

    if-eqz p2, :cond_24

    if-nez p3, :cond_5

    goto :goto_24

    :cond_5
    const/4 p1, 0x1

    iput-boolean p1, p0, Lcom/unity3d/player/M;->q:Z

    iput p2, p0, Lcom/unity3d/player/M;->m:I

    iput p3, p0, Lcom/unity3d/player/M;->n:I

    iget-boolean p2, p0, Lcom/unity3d/player/M;->r:Z

    if-eqz p2, :cond_24

    .line 1
    invoke-virtual {p0}, Lcom/unity3d/player/M;->isPlaying()Z

    move-result p2

    if-eqz p2, :cond_17

    goto :goto_24

    :cond_17
    invoke-direct {p0, p1}, Lcom/unity3d/player/M;->a(I)V

    invoke-virtual {p0}, Lcom/unity3d/player/M;->updateVideoLayout()V

    iget-boolean p1, p0, Lcom/unity3d/player/M;->t:Z

    if-nez p1, :cond_24

    invoke-virtual {p0}, Lcom/unity3d/player/M;->start()V

    :cond_24
    :goto_24
    return-void
.end method

.method public pause()V
    .registers 3

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-nez v0, :cond_5

    return-void

    :cond_5
    iget-boolean v1, p0, Lcom/unity3d/player/M;->u:Z

    if-eqz v1, :cond_c

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->pause()V

    :cond_c
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/unity3d/player/M;->t:Z

    return-void
.end method

.method public seekTo(I)V
    .registers 2

    iget-object p0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-nez p0, :cond_5

    return-void

    :cond_5
    invoke-virtual {p0, p1}, Landroid/media/MediaPlayer;->seekTo(I)V

    return-void
.end method

.method public start()V
    .registers 3

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-nez v0, :cond_5

    return-void

    :cond_5
    iget-boolean v1, p0, Lcom/unity3d/player/M;->u:Z

    if-eqz v1, :cond_c

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->start()V

    :cond_c
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/unity3d/player/M;->t:Z

    return-void
.end method

.method public surfaceChanged(Landroid/view/SurfaceHolder;III)V
    .registers 5

    iget p1, p0, Lcom/unity3d/player/M;->k:I

    if-ne p1, p3, :cond_8

    iget p1, p0, Lcom/unity3d/player/M;->l:I

    if-eq p1, p4, :cond_13

    :cond_8
    iput p3, p0, Lcom/unity3d/player/M;->k:I

    iput p4, p0, Lcom/unity3d/player/M;->l:I

    iget-boolean p1, p0, Lcom/unity3d/player/M;->u:Z

    if-eqz p1, :cond_13

    invoke-virtual {p0}, Lcom/unity3d/player/M;->updateVideoLayout()V

    :cond_13
    return-void
.end method

.method public surfaceCreated(Landroid/view/SurfaceHolder;)V
    .registers 10

    const/4 p1, 0x1

    iput-boolean p1, p0, Lcom/unity3d/player/M;->u:Z

    .line 1
    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_17

    iget-object p1, p0, Lcom/unity3d/player/M;->c:Landroid/view/SurfaceHolder;

    invoke-virtual {v0, p1}, Landroid/media/MediaPlayer;->setDisplay(Landroid/view/SurfaceHolder;)V

    iget-boolean p1, p0, Lcom/unity3d/player/M;->t:Z

    if-nez p1, :cond_da

    iget-object p0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {p0}, Landroid/media/MediaPlayer;->start()V

    goto/16 :goto_da

    :cond_17
    const/4 v0, 0x0

    invoke-direct {p0, v0}, Lcom/unity3d/player/M;->a(I)V

    invoke-virtual {p0}, Lcom/unity3d/player/M;->doCleanUp()V

    :try_start_1e
    new-instance v0, Landroid/media/MediaPlayer;

    invoke-direct {v0}, Landroid/media/MediaPlayer;-><init>()V

    iput-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    iget-boolean v1, p0, Lcom/unity3d/player/M;->g:Z

    if-eqz v1, :cond_35

    iget-object v1, p0, Lcom/unity3d/player/M;->a:Landroid/content/Context;

    iget-object v2, p0, Lcom/unity3d/player/M;->d:Ljava/lang/String;

    invoke-static {v2}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/media/MediaPlayer;->setDataSource(Landroid/content/Context;Landroid/net/Uri;)V

    goto :goto_88

    :cond_35
    iget-wide v0, p0, Lcom/unity3d/player/M;->i:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-eqz v0, :cond_52

    new-instance v0, Ljava/io/FileInputStream;

    iget-object v1, p0, Lcom/unity3d/player/M;->d:Ljava/lang/String;

    invoke-direct {v0, v1}, Ljava/io/FileInputStream;-><init>(Ljava/lang/String;)V

    iget-object v2, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Ljava/io/FileInputStream;->getFD()Ljava/io/FileDescriptor;

    move-result-object v3

    iget-wide v4, p0, Lcom/unity3d/player/M;->h:J

    iget-wide v6, p0, Lcom/unity3d/player/M;->i:J

    invoke-virtual/range {v2 .. v7}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;JJ)V

    goto :goto_85

    :cond_52
    invoke-virtual {p0}, Landroid/widget/FrameLayout;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/res/Resources;->getAssets()Landroid/content/res/AssetManager;

    move-result-object v0
    :try_end_5a
    .catch Ljava/lang/Exception; {:try_start_1e .. :try_end_5a} :catch_d6

    :try_start_5a
    iget-object v1, p0, Lcom/unity3d/player/M;->d:Ljava/lang/String;

    invoke-virtual {v0, v1}, Landroid/content/res/AssetManager;->openFd(Ljava/lang/String;)Landroid/content/res/AssetFileDescriptor;

    move-result-object v0

    iget-object v1, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/content/res/AssetFileDescriptor;->getFileDescriptor()Ljava/io/FileDescriptor;

    move-result-object v2

    invoke-virtual {v0}, Landroid/content/res/AssetFileDescriptor;->getStartOffset()J

    move-result-wide v3

    invoke-virtual {v0}, Landroid/content/res/AssetFileDescriptor;->getLength()J

    move-result-wide v5

    invoke-virtual/range {v1 .. v6}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;JJ)V

    invoke-virtual {v0}, Landroid/content/res/AssetFileDescriptor;->close()V
    :try_end_74
    .catch Ljava/io/IOException; {:try_start_5a .. :try_end_74} :catch_75
    .catch Ljava/lang/Exception; {:try_start_5a .. :try_end_74} :catch_d6

    goto :goto_88

    :catch_75
    :try_start_75
    new-instance v0, Ljava/io/FileInputStream;

    iget-object v1, p0, Lcom/unity3d/player/M;->d:Ljava/lang/String;

    invoke-direct {v0, v1}, Ljava/io/FileInputStream;-><init>(Ljava/lang/String;)V

    iget-object v1, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Ljava/io/FileInputStream;->getFD()Ljava/io/FileDescriptor;

    move-result-object v2

    invoke-virtual {v1, v2}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;)V

    :goto_85
    invoke-virtual {v0}, Ljava/io/FileInputStream;->close()V

    :goto_88
    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    iget-object v1, p0, Lcom/unity3d/player/M;->c:Landroid/view/SurfaceHolder;

    invoke-virtual {v0, v1}, Landroid/media/MediaPlayer;->setDisplay(Landroid/view/SurfaceHolder;)V

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p1}, Landroid/media/MediaPlayer;->setScreenOnWhilePlaying(Z)V

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p0}, Landroid/media/MediaPlayer;->setOnBufferingUpdateListener(Landroid/media/MediaPlayer$OnBufferingUpdateListener;)V

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p0}, Landroid/media/MediaPlayer;->setOnCompletionListener(Landroid/media/MediaPlayer$OnCompletionListener;)V

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p0}, Landroid/media/MediaPlayer;->setOnPreparedListener(Landroid/media/MediaPlayer$OnPreparedListener;)V

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p0}, Landroid/media/MediaPlayer;->setOnVideoSizeChangedListener(Landroid/media/MediaPlayer$OnVideoSizeChangedListener;)V

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    new-instance v1, Landroid/media/AudioAttributes$Builder;

    invoke-direct {v1}, Landroid/media/AudioAttributes$Builder;-><init>()V

    invoke-virtual {v1, p1}, Landroid/media/AudioAttributes$Builder;->setUsage(I)Landroid/media/AudioAttributes$Builder;

    move-result-object p1

    const/4 v1, 0x3

    invoke-virtual {p1, v1}, Landroid/media/AudioAttributes$Builder;->setContentType(I)Landroid/media/AudioAttributes$Builder;

    move-result-object p1

    invoke-virtual {p1}, Landroid/media/AudioAttributes$Builder;->build()Landroid/media/AudioAttributes;

    move-result-object p1

    invoke-virtual {v0, p1}, Landroid/media/MediaPlayer;->setAudioAttributes(Landroid/media/AudioAttributes;)V

    iget-object p1, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    invoke-virtual {p1}, Landroid/media/MediaPlayer;->prepareAsync()V

    new-instance p1, Lcom/unity3d/player/L;

    invoke-direct {p1, p0, p0}, Lcom/unity3d/player/L;-><init>(Lcom/unity3d/player/M;Lcom/unity3d/player/M;)V

    iput-object p1, p0, Lcom/unity3d/player/M;->w:Lcom/unity3d/player/L;

    new-instance p1, Ljava/lang/Thread;

    iget-object v0, p0, Lcom/unity3d/player/M;->w:Lcom/unity3d/player/L;

    invoke-direct {p1, v0}, Ljava/lang/Thread;-><init>(Ljava/lang/Runnable;)V

    invoke-virtual {p1}, Ljava/lang/Thread;->start()V
    :try_end_d5
    .catch Ljava/lang/Exception; {:try_start_75 .. :try_end_d5} :catch_d6

    goto :goto_da

    :catch_d6
    const/4 p1, 0x2

    invoke-direct {p0, p1}, Lcom/unity3d/player/M;->a(I)V

    :cond_da
    :goto_da
    return-void
.end method

.method public surfaceDestroyed(Landroid/view/SurfaceHolder;)V
    .registers 2

    const/4 p1, 0x0

    iput-boolean p1, p0, Lcom/unity3d/player/M;->u:Z

    return-void
.end method

.method protected updateVideoLayout()V
    .registers 11

    iget-object v0, p0, Lcom/unity3d/player/M;->o:Landroid/media/MediaPlayer;

    if-nez v0, :cond_5

    return-void

    :cond_5
    iget v0, p0, Lcom/unity3d/player/M;->k:I

    if-eqz v0, :cond_d

    iget v0, p0, Lcom/unity3d/player/M;->l:I

    if-nez v0, :cond_2b

    :cond_d
    iget-object v0, p0, Lcom/unity3d/player/M;->a:Landroid/content/Context;

    const-string v1, "window"

    invoke-virtual {v0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/view/WindowManager;

    new-instance v1, Landroid/util/DisplayMetrics;

    invoke-direct {v1}, Landroid/util/DisplayMetrics;-><init>()V

    invoke-interface {v0}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object v0

    invoke-virtual {v0, v1}, Landroid/view/Display;->getMetrics(Landroid/util/DisplayMetrics;)V

    iget v0, v1, Landroid/util/DisplayMetrics;->widthPixels:I

    iput v0, p0, Lcom/unity3d/player/M;->k:I

    iget v0, v1, Landroid/util/DisplayMetrics;->heightPixels:I

    iput v0, p0, Lcom/unity3d/player/M;->l:I

    :cond_2b
    iget v0, p0, Lcom/unity3d/player/M;->k:I

    iget v1, p0, Lcom/unity3d/player/M;->l:I

    iget-boolean v2, p0, Lcom/unity3d/player/M;->q:Z

    if-eqz v2, :cond_59

    iget v2, p0, Lcom/unity3d/player/M;->m:I

    int-to-float v3, v2

    iget v4, p0, Lcom/unity3d/player/M;->n:I

    int-to-float v5, v4

    div-float/2addr v3, v5

    int-to-float v5, v0

    int-to-float v6, v1

    div-float v7, v5, v6

    iget v8, p0, Lcom/unity3d/player/M;->f:I

    const/4 v9, 0x1

    if-ne v8, v9, :cond_48

    cmpg-float v2, v7, v3

    if-gtz v2, :cond_53

    goto :goto_4f

    :cond_48
    const/4 v9, 0x2

    if-ne v8, v9, :cond_56

    cmpl-float v2, v7, v3

    if-ltz v2, :cond_53

    :goto_4f
    div-float/2addr v5, v3

    float-to-int v4, v5

    move v2, v0

    goto :goto_5b

    :cond_53
    mul-float/2addr v6, v3

    float-to-int v2, v6

    goto :goto_5a

    :cond_56
    if-nez v8, :cond_59

    goto :goto_5b

    :cond_59
    move v2, v0

    :goto_5a
    move v4, v1

    :goto_5b
    if-ne v0, v2, :cond_5f

    if-eq v1, v4, :cond_6d

    :cond_5f
    new-instance v0, Landroid/widget/FrameLayout$LayoutParams;

    const/16 v1, 0x11

    invoke-direct {v0, v2, v4, v1}, Landroid/widget/FrameLayout$LayoutParams;-><init>(III)V

    iget-object v1, p0, Lcom/unity3d/player/M;->j:Landroid/widget/FrameLayout;

    iget-object p0, p0, Lcom/unity3d/player/M;->b:Landroid/view/SurfaceView;

    invoke-virtual {v1, p0, v0}, Landroid/widget/FrameLayout;->updateViewLayout(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    :cond_6d
    return-void
.end method
