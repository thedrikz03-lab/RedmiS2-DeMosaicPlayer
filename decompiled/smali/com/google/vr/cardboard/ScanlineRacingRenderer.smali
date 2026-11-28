.class public Lcom/google/vr/cardboard/ScanlineRacingRenderer;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Landroid/opengl/GLSurfaceView$Renderer;


# static fields
.field private static final TAG:Ljava/lang/String; = "ScanlineRacingRenderer"


# instance fields
.field private final gvrApi:Lcom/google/vr/ndk/base/GvrApi;

.field private gvrSurfaceView:Lcom/google/vr/ndk/base/GvrSurfaceView;


# direct methods
.method public constructor <init>(Lcom/google/vr/ndk/base/GvrApi;)V
    .locals 2

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    if-nez p1, :cond_0

    .line 3
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "GvrApi must be supplied for proper scanline rendering"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 4
    :cond_0
    iput-object p1, p0, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->gvrApi:Lcom/google/vr/ndk/base/GvrApi;

    .line 5
    return-void
.end method

.method static synthetic access$000(Lcom/google/vr/cardboard/ScanlineRacingRenderer;)Lcom/google/vr/ndk/base/GvrSurfaceView;
    .locals 1

    .prologue
    .line 26
    iget-object v0, p0, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->gvrSurfaceView:Lcom/google/vr/ndk/base/GvrSurfaceView;

    return-object v0
.end method


# virtual methods
.method public onDrawFrame(Ljavax/microedition/khronos/opengles/GL10;)V
    .locals 2

    .prologue
    .line 16
    iget-object v0, p0, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->gvrApi:Lcom/google/vr/ndk/base/GvrApi;

    invoke-virtual {v0}, Lcom/google/vr/ndk/base/GvrApi;->renderReprojectionThread()Landroid/graphics/Point;

    move-result-object v0

    .line 17
    if-eqz v0, :cond_0

    .line 18
    iget v1, v0, Landroid/graphics/Point;->x:I

    iget v0, v0, Landroid/graphics/Point;->y:I

    invoke-virtual {p0, v1, v0}, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->setSurfaceSize(II)V

    .line 19
    :cond_0
    return-void
.end method

.method public onPause()V
    .locals 1

    .prologue
    .line 24
    iget-object v0, p0, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->gvrApi:Lcom/google/vr/ndk/base/GvrApi;

    invoke-virtual {v0}, Lcom/google/vr/ndk/base/GvrApi;->onPauseReprojectionThread()V

    .line 25
    return-void
.end method

.method public onSurfaceChanged(Ljavax/microedition/khronos/opengles/GL10;II)V
    .locals 1

    .prologue
    .line 14
    iget-object v0, p0, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->gvrApi:Lcom/google/vr/ndk/base/GvrApi;

    invoke-virtual {v0}, Lcom/google/vr/ndk/base/GvrApi;->onSurfaceChangedReprojectionThread()V

    .line 15
    return-void
.end method

.method public onSurfaceCreated(Ljavax/microedition/khronos/opengles/GL10;Ljavax/microedition/khronos/egl/EGLConfig;)V
    .locals 2

    .prologue
    .line 10
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v0

    const/16 v1, 0xa

    invoke-virtual {v0, v1}, Ljava/lang/Thread;->setPriority(I)V

    .line 11
    invoke-static {}, Landroid/os/Process;->myTid()I

    move-result v0

    invoke-static {v0}, Lcom/google/vr/cardboard/AndroidNCompat;->setVrThread(I)V

    .line 12
    iget-object v0, p0, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->gvrApi:Lcom/google/vr/ndk/base/GvrApi;

    invoke-virtual {v0}, Lcom/google/vr/ndk/base/GvrApi;->onSurfaceCreatedReprojectionThread()V

    .line 13
    return-void
.end method

.method public onSurfaceDestroyed()V
    .locals 0

    .prologue
    .line 20
    invoke-virtual {p0}, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->onPause()V

    .line 21
    return-void
.end method

.method public setSurfaceSize(II)V
    .locals 1

    .prologue
    .line 22
    new-instance v0, Lcom/google/vr/cardboard/ScanlineRacingRenderer$1;

    invoke-direct {v0, p0, p1, p2}, Lcom/google/vr/cardboard/ScanlineRacingRenderer$1;-><init>(Lcom/google/vr/cardboard/ScanlineRacingRenderer;II)V

    invoke-static {v0}, Lcom/google/vr/cardboard/ThreadUtils;->runOnUiThread(Ljava/lang/Runnable;)V

    .line 23
    return-void
.end method

.method public setSurfaceView(Lcom/google/vr/ndk/base/GvrSurfaceView;)V
    .locals 2

    .prologue
    .line 6
    if-nez p1, :cond_0

    .line 7
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "GvrSurfaceView must be supplied for proper scanline rendering"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 8
    :cond_0
    iput-object p1, p0, Lcom/google/vr/cardboard/ScanlineRacingRenderer;->gvrSurfaceView:Lcom/google/vr/ndk/base/GvrSurfaceView;

    .line 9
    return-void
.end method
