.class Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;
.super Ljava/lang/Object;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/cardboard/ExternalSurfaceManager;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "ExternalSurface"
.end annotation


# instance fields
.field private final callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

.field private final glTextureId:[I

.field private final hasNewFrame:Ljava/util/concurrent/atomic/AtomicBoolean;

.field private final id:I

.field private volatile isAttached:Z

.field private volatile isShutdown:Z

.field private final onFrameAvailableShutdownLock:Ljava/lang/Object;

.field private final released:Ljava/util/concurrent/atomic/AtomicBoolean;

.field private volatile surface:Landroid/view/Surface;

.field private volatile surfaceTexture:Landroid/graphics/SurfaceTexture;

.field private final surfaceTextureHeight:I

.field private final surfaceTextureWidth:I

.field private final transformMatrix:[F


# direct methods
.method constructor <init>(IIILcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;)V
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    const/16 v0, 0x10

    new-array v0, v0, [F

    iput-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->transformMatrix:[F

    .line 3
    new-instance v0, Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-direct {v0, v1}, Ljava/util/concurrent/atomic/AtomicBoolean;-><init>(Z)V

    iput-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->hasNewFrame:Ljava/util/concurrent/atomic/AtomicBoolean;

    .line 4
    new-instance v0, Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-direct {v0, v1}, Ljava/util/concurrent/atomic/AtomicBoolean;-><init>(Z)V

    iput-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->released:Ljava/util/concurrent/atomic/AtomicBoolean;

    .line 5
    const/4 v0, 0x1

    new-array v0, v0, [I

    iput-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->glTextureId:[I

    .line 6
    iput-boolean v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isAttached:Z

    .line 7
    iput-boolean v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isShutdown:Z

    .line 8
    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    iput-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->onFrameAvailableShutdownLock:Ljava/lang/Object;

    .line 9
    iput p1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->id:I

    .line 10
    iput p2, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTextureWidth:I

    .line 11
    iput p3, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTextureHeight:I

    .line 12
    iput-object p4, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

    .line 13
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->transformMatrix:[F

    invoke-static {v0, v1}, Landroid/opengl/Matrix;->setIdentityM([FI)V

    .line 14
    return-void
.end method

.method static synthetic access$100(Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;)Ljava/util/concurrent/atomic/AtomicBoolean;
    .locals 1

    .prologue
    .line 66
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->released:Ljava/util/concurrent/atomic/AtomicBoolean;

    return-object v0
.end method

.method static synthetic access$300(Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;)Ljava/util/concurrent/atomic/AtomicBoolean;
    .locals 1

    .prologue
    .line 67
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->hasNewFrame:Ljava/util/concurrent/atomic/AtomicBoolean;

    return-object v0
.end method

.method static synthetic access$400(Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;)Ljava/lang/Object;
    .locals 1

    .prologue
    .line 68
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->onFrameAvailableShutdownLock:Ljava/lang/Object;

    return-object v0
.end method

.method static synthetic access$500(Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;)Z
    .locals 1

    .prologue
    .line 69
    iget-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isShutdown:Z

    return v0
.end method

.method static synthetic access$600(Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;)Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;
    .locals 1

    .prologue
    .line 70
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

    return-object v0
.end method


# virtual methods
.method getSurface()Landroid/view/Surface;
    .locals 1

    .prologue
    .line 50
    iget-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isAttached:Z

    if-nez v0, :cond_0

    .line 51
    const/4 v0, 0x0

    .line 52
    :goto_0
    return-object v0

    :cond_0
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surface:Landroid/view/Surface;

    goto :goto_0
.end method

.method maybeAttachToCurrentGLContext()V
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 15
    iget-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isAttached:Z

    if-eqz v0, :cond_0

    .line 19
    :goto_0
    return-void

    .line 17
    :cond_0
    const/4 v0, 0x1

    iget-object v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->glTextureId:[I

    invoke-static {v0, v1, v2}, Landroid/opengl/GLES20;->glGenTextures(I[II)V

    .line 18
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->glTextureId:[I

    aget v0, v0, v2

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->maybeAttachToCurrentGLContext(I)V

    goto :goto_0
.end method

.method maybeAttachToCurrentGLContext(I)V
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 20
    iget-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isAttached:Z

    if-eqz v0, :cond_1

    .line 33
    :cond_0
    :goto_0
    return-void

    .line 22
    :cond_1
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->glTextureId:[I

    aput p1, v0, v2

    .line 23
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    if-nez v0, :cond_3

    .line 24
    new-instance v0, Landroid/graphics/SurfaceTexture;

    iget-object v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->glTextureId:[I

    aget v1, v1, v2

    invoke-direct {v0, v1}, Landroid/graphics/SurfaceTexture;-><init>(I)V

    iput-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    .line 25
    iget v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTextureWidth:I

    if-lez v0, :cond_2

    iget v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTextureHeight:I

    if-lez v0, :cond_2

    .line 26
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    iget v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTextureWidth:I

    iget v2, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTextureHeight:I

    invoke-virtual {v0, v1, v2}, Landroid/graphics/SurfaceTexture;->setDefaultBufferSize(II)V

    .line 27
    :cond_2
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    new-instance v1, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface$1;

    invoke-direct {v1, p0}, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface$1;-><init>(Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;)V

    invoke-virtual {v0, v1}, Landroid/graphics/SurfaceTexture;->setOnFrameAvailableListener(Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;)V

    .line 28
    new-instance v0, Landroid/view/Surface;

    iget-object v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-direct {v0, v1}, Landroid/view/Surface;-><init>(Landroid/graphics/SurfaceTexture;)V

    iput-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surface:Landroid/view/Surface;

    .line 30
    :goto_1
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isAttached:Z

    .line 31
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

    if-eqz v0, :cond_0

    .line 32
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

    invoke-interface {v0}, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;->onSurfaceAvailable()V

    goto :goto_0

    .line 29
    :cond_3
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    iget-object v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->glTextureId:[I

    aget v1, v1, v2

    invoke-virtual {v0, v1}, Landroid/graphics/SurfaceTexture;->attachToGLContext(I)V

    goto :goto_1
.end method

.method maybeDetachFromCurrentGLContext()V
    .locals 1

    .prologue
    .line 34
    iget-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isAttached:Z

    if-nez v0, :cond_0

    .line 40
    :goto_0
    return-void

    .line 36
    :cond_0
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

    if-eqz v0, :cond_1

    .line 37
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

    invoke-interface {v0}, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;->cancelPosts()V

    .line 38
    :cond_1
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0}, Landroid/graphics/SurfaceTexture;->detachFromGLContext()V

    .line 39
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isAttached:Z

    goto :goto_0
.end method

.method shutdown(Lcom/google/vr/cardboard/ExternalSurfaceManager$UpdateSurfaceCallback;)V
    .locals 7

    .prologue
    const/4 v3, 0x0

    const/4 v2, 0x1

    .line 53
    iget-object v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->onFrameAvailableShutdownLock:Ljava/lang/Object;

    monitor-enter v1

    .line 54
    const/4 v0, 0x1

    :try_start_0
    iput-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isShutdown:Z

    .line 55
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 56
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->released:Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-virtual {v0, v2}, Ljava/util/concurrent/atomic/AtomicBoolean;->getAndSet(Z)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 65
    :goto_0
    return-void

    .line 55
    :catchall_0
    move-exception v0

    :try_start_1
    monitor-exit v1
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v0

    .line 58
    :cond_0
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

    if-eqz v0, :cond_1

    .line 59
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->callback:Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;

    invoke-interface {v0}, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurfaceCallback;->cancelPosts()V

    .line 60
    :cond_1
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    if-eqz v0, :cond_2

    .line 61
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0}, Landroid/graphics/SurfaceTexture;->release()V

    .line 62
    iput-object v3, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    .line 63
    iput-object v3, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surface:Landroid/view/Surface;

    .line 64
    :cond_2
    iget v2, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->id:I

    const/4 v3, 0x0

    const-wide/16 v4, 0x0

    iget-object v6, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->transformMatrix:[F

    move-object v1, p1

    invoke-interface/range {v1 .. v6}, Lcom/google/vr/cardboard/ExternalSurfaceManager$UpdateSurfaceCallback;->updateSurface(IIJ[F)V

    goto :goto_0
.end method

.method updateSurfaceTexture(Lcom/google/vr/cardboard/ExternalSurfaceManager$UpdateSurfaceCallback;)V
    .locals 7

    .prologue
    const/4 v3, 0x0

    .line 41
    iget-boolean v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->isAttached:Z

    if-nez v0, :cond_1

    .line 49
    :cond_0
    :goto_0
    return-void

    .line 43
    :cond_1
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->hasNewFrame:Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-virtual {v0, v3}, Ljava/util/concurrent/atomic/AtomicBoolean;->getAndSet(Z)Z

    move-result v0

    .line 44
    if-eqz v0, :cond_0

    .line 45
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0}, Landroid/graphics/SurfaceTexture;->updateTexImage()V

    .line 46
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    iget-object v1, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->transformMatrix:[F

    invoke-virtual {v0, v1}, Landroid/graphics/SurfaceTexture;->getTransformMatrix([F)V

    .line 47
    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->surfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0}, Landroid/graphics/SurfaceTexture;->getTimestamp()J

    move-result-wide v4

    .line 48
    iget v2, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->id:I

    iget-object v0, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->glTextureId:[I

    aget v3, v0, v3

    iget-object v6, p0, Lcom/google/vr/cardboard/ExternalSurfaceManager$ExternalSurface;->transformMatrix:[F

    move-object v1, p1

    invoke-interface/range {v1 .. v6}, Lcom/google/vr/cardboard/ExternalSurfaceManager$UpdateSurfaceCallback;->updateSurface(IIJ[F)V

    goto :goto_0
.end method
