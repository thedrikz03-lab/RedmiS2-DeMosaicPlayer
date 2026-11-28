.class public Lorg/videolan/libvlc/AWindow;
.super Ljava/lang/Object;
.source "AWindow.java"

# interfaces
.implements Lorg/videolan/libvlc/IVLCVout;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;,
        Lorg/videolan/libvlc/AWindow$NativeLock;,
        Lorg/videolan/libvlc/AWindow$SurfaceHelper;,
        Lorg/videolan/libvlc/AWindow$SurfaceCallback;
    }
.end annotation


# static fields
.field private static final AWINDOW_REGISTER_ERROR:I = 0x0

.field private static final AWINDOW_REGISTER_FLAGS_HAS_VIDEO_LAYOUT_LISTENER:I = 0x2

.field private static final AWINDOW_REGISTER_FLAGS_SUCCESS:I = 0x1

.field private static final ID_MAX:I = 0x2

.field private static final ID_SUBTITLES:I = 0x1

.field private static final ID_VIDEO:I = 0x0

.field private static final SURFACE_STATE_ATTACHED:I = 0x1

.field private static final SURFACE_STATE_INIT:I = 0x0

.field private static final SURFACE_STATE_READY:I = 0x2

.field private static final TAG:Ljava/lang/String; = "AWindow"


# instance fields
.field private mCallbackNativeHandle:J

.field private final mHandler:Landroid/os/Handler;

.field private mIVLCVoutCallbacks:Ljava/util/ArrayList;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/ArrayList",
            "<",
            "Lorg/videolan/libvlc/IVLCVout$Callback;",
            ">;"
        }
    .end annotation
.end field

.field private mMouseAction:I

.field private mMouseButton:I

.field private mMouseX:I

.field private mMouseY:I

.field private final mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

.field private mOnNewVideoLayoutListener:Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;

.field private final mSurfaceCallback:Lorg/videolan/libvlc/AWindow$SurfaceCallback;

.field private final mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

.field private mSurfaceTextureThread:Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;

.field private final mSurfaces:[Landroid/view/Surface;

.field private final mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

.field private mWindowHeight:I

.field private mWindowWidth:I


# direct methods
.method public constructor <init>(Lorg/videolan/libvlc/AWindow$SurfaceCallback;)V
    .locals 8
    .param p1, "surfaceCallback"    # Lorg/videolan/libvlc/AWindow$SurfaceCallback;

    .prologue
    const/4 v7, 0x2

    const/4 v6, 0x1

    const/4 v5, 0x0

    const/4 v4, -0x1

    const/4 v1, 0x0

    .line 219
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 199
    new-instance v0, Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-direct {v0, v5}, Ljava/util/concurrent/atomic/AtomicInteger;-><init>(I)V

    iput-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    .line 200
    iput-object v1, p0, Lorg/videolan/libvlc/AWindow;->mOnNewVideoLayoutListener:Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;

    .line 201
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    iput-object v0, p0, Lorg/videolan/libvlc/AWindow;->mIVLCVoutCallbacks:Ljava/util/ArrayList;

    .line 202
    new-instance v0, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v2

    invoke-direct {v0, v2}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    iput-object v0, p0, Lorg/videolan/libvlc/AWindow;->mHandler:Landroid/os/Handler;

    .line 205
    const-wide/16 v2, 0x0

    iput-wide v2, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    .line 206
    iput v4, p0, Lorg/videolan/libvlc/AWindow;->mMouseAction:I

    iput v4, p0, Lorg/videolan/libvlc/AWindow;->mMouseButton:I

    iput v4, p0, Lorg/videolan/libvlc/AWindow;->mMouseX:I

    iput v4, p0, Lorg/videolan/libvlc/AWindow;->mMouseY:I

    .line 207
    iput v4, p0, Lorg/videolan/libvlc/AWindow;->mWindowWidth:I

    iput v4, p0, Lorg/videolan/libvlc/AWindow;->mWindowHeight:I

    .line 209
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanOrLater:Z

    if-eqz v0, :cond_0

    new-instance v0, Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;

    invoke-direct {v0, v1}, Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;-><init>(Lorg/videolan/libvlc/AWindow$1;)V

    :goto_0
    iput-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceTextureThread:Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;

    .line 442
    new-instance v0, Lorg/videolan/libvlc/AWindow$NativeLock;

    invoke-direct {v0, v1}, Lorg/videolan/libvlc/AWindow$NativeLock;-><init>(Lorg/videolan/libvlc/AWindow$1;)V

    iput-object v0, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    .line 220
    iput-object p1, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceCallback:Lorg/videolan/libvlc/AWindow$SurfaceCallback;

    .line 221
    new-array v0, v7, [Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    iput-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    .line 222
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aput-object v1, v0, v5

    .line 223
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aput-object v1, v0, v6

    .line 224
    new-array v0, v7, [Landroid/view/Surface;

    iput-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaces:[Landroid/view/Surface;

    .line 225
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaces:[Landroid/view/Surface;

    aput-object v1, v0, v5

    .line 226
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaces:[Landroid/view/Surface;

    aput-object v1, v0, v6

    .line 227
    return-void

    :cond_0
    move-object v0, v1

    .line 209
    goto :goto_0
.end method

.method private SurfaceTexture_detachFromGLContext()V
    .locals 1

    .prologue
    .line 772
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceTextureThread:Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;

    invoke-static {v0}, Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;->access$1800(Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;)V

    .line 773
    return-void
.end method

.method private SurfaceTexture_getSurface()Landroid/view/Surface;
    .locals 1

    .prologue
    .line 790
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceTextureThread:Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;

    invoke-static {v0}, Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;->access$2000(Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;)Landroid/view/Surface;

    move-result-object v0

    return-object v0
.end method

.method private SurfaceTexture_waitAndUpdateTexImage([F)Z
    .locals 1
    .param p1, "transformMatrix"    # [F

    .prologue
    .line 782
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceTextureThread:Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;

    invoke-static {v0, p1}, Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;->access$1900(Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;[F)Z

    move-result v0

    return v0
.end method

.method static synthetic access$000(Lorg/videolan/libvlc/AWindow;I)Landroid/view/Surface;
    .locals 1
    .param p0, "x0"    # Lorg/videolan/libvlc/AWindow;
    .param p1, "x1"    # I

    .prologue
    .line 41
    invoke-direct {p0, p1}, Lorg/videolan/libvlc/AWindow;->getNativeSurface(I)Landroid/view/Surface;

    move-result-object v0

    return-object v0
.end method

.method static synthetic access$100(Lorg/videolan/libvlc/AWindow;ILandroid/view/Surface;)V
    .locals 0
    .param p0, "x0"    # Lorg/videolan/libvlc/AWindow;
    .param p1, "x1"    # I
    .param p2, "x2"    # Landroid/view/Surface;

    .prologue
    .line 41
    invoke-direct {p0, p1, p2}, Lorg/videolan/libvlc/AWindow;->setNativeSurface(ILandroid/view/Surface;)V

    return-void
.end method

.method static synthetic access$1400(Lorg/videolan/libvlc/AWindow;)[Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    .locals 1
    .param p0, "x0"    # Lorg/videolan/libvlc/AWindow;

    .prologue
    .line 41
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    return-object v0
.end method

.method static synthetic access$1500(Lorg/videolan/libvlc/AWindow;)Lorg/videolan/libvlc/AWindow$NativeLock;
    .locals 1
    .param p0, "x0"    # Lorg/videolan/libvlc/AWindow;

    .prologue
    .line 41
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    return-object v0
.end method

.method static synthetic access$1600(Lorg/videolan/libvlc/AWindow;)Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;
    .locals 1
    .param p0, "x0"    # Lorg/videolan/libvlc/AWindow;

    .prologue
    .line 41
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mOnNewVideoLayoutListener:Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;

    return-object v0
.end method

.method static synthetic access$200(Lorg/videolan/libvlc/AWindow;)V
    .locals 0
    .param p0, "x0"    # Lorg/videolan/libvlc/AWindow;

    .prologue
    .line 41
    invoke-direct {p0}, Lorg/videolan/libvlc/AWindow;->onSurfaceCreated()V

    return-void
.end method

.method static synthetic access$500(Lorg/videolan/libvlc/AWindow;)V
    .locals 0
    .param p0, "x0"    # Lorg/videolan/libvlc/AWindow;

    .prologue
    .line 41
    invoke-direct {p0}, Lorg/videolan/libvlc/AWindow;->onSurfaceDestroyed()V

    return-void
.end method

.method private ensureInitState()V
    .locals 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/IllegalStateException;
        }
    .end annotation

    .prologue
    const/4 v4, 0x1

    const/4 v3, 0x0

    .line 230
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v0}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v0

    if-eqz v0, :cond_0

    .line 231
    new-instance v0, Ljava/lang/IllegalStateException;

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Can\'t set view when already attached. Current state: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    .line 232
    invoke-virtual {v2}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, ", mSurfaces[ID_VIDEO]: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v2, v2, v3

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, " / "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfaces:[Landroid/view/Surface;

    aget-object v2, v2, v3

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, ", mSurfaces[ID_SUBTITLES]: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v2, v2, v4

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, " / "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfaces:[Landroid/view/Surface;

    aget-object v2, v2, v4

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 235
    :cond_0
    return-void
.end method

.method private getNativeSurface(I)Landroid/view/Surface;
    .locals 2
    .param p1, "id"    # I

    .prologue
    .line 433
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v1

    .line 434
    :try_start_0
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaces:[Landroid/view/Surface;

    aget-object v0, v0, p1

    monitor-exit v1

    return-object v0

    .line 435
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method private getSubtitlesSurface()Landroid/view/Surface;
    .locals 1

    .prologue
    .line 494
    const/4 v0, 0x1

    invoke-direct {p0, v0}, Lorg/videolan/libvlc/AWindow;->getNativeSurface(I)Landroid/view/Surface;

    move-result-object v0

    return-object v0
.end method

.method private getVideoSurface()Landroid/view/Surface;
    .locals 1

    .prologue
    .line 484
    const/4 v0, 0x0

    invoke-direct {p0, v0}, Lorg/videolan/libvlc/AWindow;->getNativeSurface(I)Landroid/view/Surface;

    move-result-object v0

    return-object v0
.end method

.method private static native nativeOnMouseEvent(JIIII)V
.end method

.method private static native nativeOnWindowSize(JII)V
.end method

.method private onSurfaceCreated()V
    .locals 6
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    const/4 v5, 0x1

    .line 377
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v3}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v3

    if-eq v3, v5, :cond_0

    .line 378
    new-instance v3, Ljava/lang/IllegalArgumentException;

    const-string v4, "invalid state"

    invoke-direct {v3, v4}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v3

    .line 380
    :cond_0
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    const/4 v4, 0x0

    aget-object v2, v3, v4

    .line 381
    .local v2, "videoHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v1, v3, v5

    .line 382
    .local v1, "subtitlesHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    if-nez v2, :cond_1

    .line 383
    new-instance v3, Ljava/lang/NullPointerException;

    const-string v4, "videoHelper shouldn\'t be null here"

    invoke-direct {v3, v4}, Ljava/lang/NullPointerException;-><init>(Ljava/lang/String;)V

    throw v3

    .line 385
    :cond_1
    invoke-virtual {v2}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;->isReady()Z

    move-result v3

    if-eqz v3, :cond_4

    if-eqz v1, :cond_2

    invoke-virtual {v1}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;->isReady()Z

    move-result v3

    if-eqz v3, :cond_4

    .line 386
    :cond_2
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    const/4 v4, 0x2

    invoke-virtual {v3, v4}, Ljava/util/concurrent/atomic/AtomicInteger;->set(I)V

    .line 387
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mIVLCVoutCallbacks:Ljava/util/ArrayList;

    invoke-virtual {v3}, Ljava/util/ArrayList;->iterator()Ljava/util/Iterator;

    move-result-object v3

    :goto_0
    invoke-interface {v3}, Ljava/util/Iterator;->hasNext()Z

    move-result v4

    if-eqz v4, :cond_3

    invoke-interface {v3}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/libvlc/IVLCVout$Callback;

    .line 388
    .local v0, "cb":Lorg/videolan/libvlc/IVLCVout$Callback;
    invoke-interface {v0, p0}, Lorg/videolan/libvlc/IVLCVout$Callback;->onSurfacesCreated(Lorg/videolan/libvlc/IVLCVout;)V

    goto :goto_0

    .line 389
    .end local v0    # "cb":Lorg/videolan/libvlc/IVLCVout$Callback;
    :cond_3
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceCallback:Lorg/videolan/libvlc/AWindow$SurfaceCallback;

    if-eqz v3, :cond_4

    .line 390
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceCallback:Lorg/videolan/libvlc/AWindow$SurfaceCallback;

    invoke-interface {v3, p0}, Lorg/videolan/libvlc/AWindow$SurfaceCallback;->onSurfacesCreated(Lorg/videolan/libvlc/AWindow;)V

    .line 392
    :cond_4
    return-void
.end method

.method private onSurfaceDestroyed()V
    .locals 0
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    .line 396
    invoke-virtual {p0}, Lorg/videolan/libvlc/AWindow;->detachViews()V

    .line 397
    return-void
.end method

.method private registerNative(J)I
    .locals 9
    .param p1, "nativeHandle"    # J

    .prologue
    const-wide/16 v2, 0x0

    const/4 v8, -0x1

    .line 510
    cmp-long v0, p1, v2

    if-nez v0, :cond_0

    .line 511
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "nativeHandle is null"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 512
    :cond_0
    iget-object v7, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v7

    .line 513
    :try_start_0
    iget-wide v0, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_1

    .line 514
    const/4 v6, 0x0

    monitor-exit v7

    .line 524
    :goto_0
    return v6

    .line 515
    :cond_1
    iput-wide p1, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    .line 516
    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mMouseAction:I

    if-eq v0, v8, :cond_2

    .line 517
    iget-wide v0, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    iget v2, p0, Lorg/videolan/libvlc/AWindow;->mMouseAction:I

    iget v3, p0, Lorg/videolan/libvlc/AWindow;->mMouseButton:I

    iget v4, p0, Lorg/videolan/libvlc/AWindow;->mMouseX:I

    iget v5, p0, Lorg/videolan/libvlc/AWindow;->mMouseY:I

    invoke-static/range {v0 .. v5}, Lorg/videolan/libvlc/AWindow;->nativeOnMouseEvent(JIIII)V

    .line 518
    :cond_2
    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mWindowWidth:I

    if-eq v0, v8, :cond_3

    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mWindowHeight:I

    if-eq v0, v8, :cond_3

    .line 519
    iget-wide v0, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    iget v2, p0, Lorg/videolan/libvlc/AWindow;->mWindowWidth:I

    iget v3, p0, Lorg/videolan/libvlc/AWindow;->mWindowHeight:I

    invoke-static {v0, v1, v2, v3}, Lorg/videolan/libvlc/AWindow;->nativeOnWindowSize(JII)V

    .line 520
    :cond_3
    const/4 v6, 0x1

    .line 522
    .local v6, "flags":I
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mOnNewVideoLayoutListener:Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;

    if-eqz v0, :cond_4

    .line 523
    or-int/lit8 v6, v6, 0x2

    .line 524
    :cond_4
    monitor-exit v7

    goto :goto_0

    .line 525
    .end local v6    # "flags":I
    :catchall_0
    move-exception v0

    monitor-exit v7
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method private setBuffersGeometry(Landroid/view/Surface;III)Z
    .locals 9
    .param p1, "surface"    # Landroid/view/Surface;
    .param p2, "width"    # I
    .param p3, "height"    # I
    .param p4, "format"    # I

    .prologue
    const/4 v7, 0x0

    .line 549
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isICSOrLater:Z

    if-eqz v0, :cond_0

    move v0, v7

    .line 599
    :goto_0
    return v0

    .line 551
    :cond_0
    mul-int v0, p2, p3

    if-nez v0, :cond_1

    move v0, v7

    .line 552
    goto :goto_0

    .line 553
    :cond_1
    const-string v0, "AWindow"

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "configureSurface: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, "x"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 555
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v1

    .line 556
    :try_start_0
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    invoke-static {v0}, Lorg/videolan/libvlc/AWindow$NativeLock;->access$1000(Lorg/videolan/libvlc/AWindow$NativeLock;)Z

    move-result v0

    if-nez v0, :cond_2

    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    invoke-static {v0}, Lorg/videolan/libvlc/AWindow$NativeLock;->access$1100(Lorg/videolan/libvlc/AWindow$NativeLock;)Z

    move-result v0

    if-eqz v0, :cond_3

    .line 557
    :cond_2
    monitor-exit v1

    move v0, v7

    goto :goto_0

    .line 558
    :cond_3
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_1

    .line 560
    iget-object v8, p0, Lorg/videolan/libvlc/AWindow;->mHandler:Landroid/os/Handler;

    new-instance v0, Lorg/videolan/libvlc/AWindow$1;

    move-object v1, p0

    move-object v2, p1

    move v3, p4

    move v4, p2

    move v5, p3

    invoke-direct/range {v0 .. v5}, Lorg/videolan/libvlc/AWindow$1;-><init>(Lorg/videolan/libvlc/AWindow;Landroid/view/Surface;III)V

    invoke-virtual {v8, v0}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    .line 591
    :try_start_1
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v1
    :try_end_1
    .catch Ljava/lang/InterruptedException; {:try_start_1 .. :try_end_1} :catch_0

    .line 592
    :goto_1
    :try_start_2
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    invoke-static {v0}, Lorg/videolan/libvlc/AWindow$NativeLock;->access$1000(Lorg/videolan/libvlc/AWindow$NativeLock;)Z

    move-result v0

    if-nez v0, :cond_4

    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    invoke-static {v0}, Lorg/videolan/libvlc/AWindow$NativeLock;->access$1100(Lorg/videolan/libvlc/AWindow$NativeLock;)Z

    move-result v0

    if-nez v0, :cond_4

    .line 593
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    invoke-virtual {v0}, Ljava/lang/Object;->wait()V

    goto :goto_1

    .line 595
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_0

    :try_start_3
    throw v0
    :try_end_3
    .catch Ljava/lang/InterruptedException; {:try_start_3 .. :try_end_3} :catch_0

    .line 596
    :catch_0
    move-exception v6

    .local v6, "e":Ljava/lang/InterruptedException;
    move v0, v7

    .line 597
    goto :goto_0

    .line 558
    .end local v6    # "e":Ljava/lang/InterruptedException;
    :catchall_1
    move-exception v0

    :try_start_4
    monitor-exit v1
    :try_end_4
    .catchall {:try_start_4 .. :try_end_4} :catchall_1

    throw v0

    .line 594
    :cond_4
    :try_start_5
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    const/4 v2, 0x0

    invoke-static {v0, v2}, Lorg/videolan/libvlc/AWindow$NativeLock;->access$1002(Lorg/videolan/libvlc/AWindow$NativeLock;Z)Z

    .line 595
    monitor-exit v1
    :try_end_5
    .catchall {:try_start_5 .. :try_end_5} :catchall_0

    .line 599
    const/4 v0, 0x1

    goto :goto_0
.end method

.method private setNativeSurface(ILandroid/view/Surface;)V
    .locals 2
    .param p1, "id"    # I
    .param p2, "surface"    # Landroid/view/Surface;

    .prologue
    .line 427
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v1

    .line 428
    :try_start_0
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaces:[Landroid/view/Surface;

    aput-object p2, v0, p1

    .line 429
    monitor-exit v1

    .line 430
    return-void

    .line 429
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method private setSurface(ILandroid/view/Surface;Landroid/view/SurfaceHolder;)V
    .locals 8
    .param p1, "id"    # I
    .param p2, "surface"    # Landroid/view/Surface;
    .param p3, "surfaceHolder"    # Landroid/view/SurfaceHolder;

    .prologue
    .line 262
    invoke-direct {p0}, Lorg/videolan/libvlc/AWindow;->ensureInitState()V

    .line 263
    invoke-virtual {p2}, Landroid/view/Surface;->isValid()Z

    move-result v0

    if-nez v0, :cond_0

    if-nez p3, :cond_0

    .line 264
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "surface is not attached and holder is null"

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 265
    :cond_0
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v6, v0, p1

    .line 266
    .local v6, "surfaceHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    if-eqz v6, :cond_1

    .line 267
    invoke-virtual {v6}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;->release()V

    .line 269
    :cond_1
    iget-object v7, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    new-instance v0, Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    const/4 v5, 0x0

    move-object v1, p0

    move v2, p1

    move-object v3, p2

    move-object v4, p3

    invoke-direct/range {v0 .. v5}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;-><init>(Lorg/videolan/libvlc/AWindow;ILandroid/view/Surface;Landroid/view/SurfaceHolder;Lorg/videolan/libvlc/AWindow$1;)V

    aput-object v0, v7, p1

    .line 270
    return-void
.end method

.method private setVideoLayout(IIIIII)V
    .locals 9
    .param p1, "width"    # I
    .param p2, "height"    # I
    .param p3, "visibleWidth"    # I
    .param p4, "visibleHeight"    # I
    .param p5, "sarNum"    # I
    .param p6, "sarDen"    # I

    .prologue
    .line 617
    iget-object v8, p0, Lorg/videolan/libvlc/AWindow;->mHandler:Landroid/os/Handler;

    new-instance v0, Lorg/videolan/libvlc/AWindow$2;

    move-object v1, p0

    move v2, p1

    move v3, p2

    move v4, p3

    move v5, p4

    move v6, p5

    move v7, p6

    invoke-direct/range {v0 .. v7}, Lorg/videolan/libvlc/AWindow$2;-><init>(Lorg/videolan/libvlc/AWindow;IIIIII)V

    invoke-virtual {v8, v0}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    .line 626
    return-void
.end method

.method private setView(ILandroid/view/SurfaceView;)V
    .locals 4
    .param p1, "id"    # I
    .param p2, "view"    # Landroid/view/SurfaceView;

    .prologue
    .line 238
    invoke-direct {p0}, Lorg/videolan/libvlc/AWindow;->ensureInitState()V

    .line 239
    if-nez p2, :cond_0

    .line 240
    new-instance v1, Ljava/lang/NullPointerException;

    const-string v2, "view is null"

    invoke-direct {v1, v2}, Ljava/lang/NullPointerException;-><init>(Ljava/lang/String;)V

    throw v1

    .line 241
    :cond_0
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v0, v1, p1

    .line 242
    .local v0, "surfaceHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    if-eqz v0, :cond_1

    .line 243
    invoke-virtual {v0}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;->release()V

    .line 245
    :cond_1
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    new-instance v2, Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    const/4 v3, 0x0

    invoke-direct {v2, p0, p1, p2, v3}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;-><init>(Lorg/videolan/libvlc/AWindow;ILandroid/view/SurfaceView;Lorg/videolan/libvlc/AWindow$1;)V

    aput-object v2, v1, p1

    .line 246
    return-void
.end method

.method private setView(ILandroid/view/TextureView;)V
    .locals 4
    .param p1, "id"    # I
    .param p2, "view"    # Landroid/view/TextureView;

    .prologue
    .line 249
    sget-boolean v1, Lorg/videolan/libvlc/util/AndroidUtil;->isICSOrLater:Z

    if-nez v1, :cond_0

    .line 250
    new-instance v1, Ljava/lang/IllegalArgumentException;

    const-string v2, "TextureView not implemented in this android version"

    invoke-direct {v1, v2}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v1

    .line 251
    :cond_0
    invoke-direct {p0}, Lorg/videolan/libvlc/AWindow;->ensureInitState()V

    .line 252
    if-nez p2, :cond_1

    .line 253
    new-instance v1, Ljava/lang/NullPointerException;

    const-string v2, "view is null"

    invoke-direct {v1, v2}, Ljava/lang/NullPointerException;-><init>(Ljava/lang/String;)V

    throw v1

    .line 254
    :cond_1
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v0, v1, p1

    .line 255
    .local v0, "surfaceHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    if-eqz v0, :cond_2

    .line 256
    invoke-virtual {v0}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;->release()V

    .line 258
    :cond_2
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    new-instance v2, Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    const/4 v3, 0x0

    invoke-direct {v2, p0, p1, p2, v3}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;-><init>(Lorg/videolan/libvlc/AWindow;ILandroid/view/TextureView;Lorg/videolan/libvlc/AWindow$1;)V

    aput-object v2, v1, p1

    .line 259
    return-void
.end method

.method private unregisterNative()V
    .locals 6

    .prologue
    const-wide/16 v4, 0x0

    .line 530
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v1

    .line 531
    :try_start_0
    iget-wide v2, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    cmp-long v0, v2, v4

    if-nez v0, :cond_0

    .line 532
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v2, "unregister called when not registered"

    invoke-direct {v0, v2}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 534
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0

    .line 533
    :cond_0
    const-wide/16 v2, 0x0

    :try_start_1
    iput-wide v2, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    .line 534
    monitor-exit v1
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 535
    return-void
.end method


# virtual methods
.method SurfaceTexture_attachToGLContext(I)Z
    .locals 1
    .param p1, "texName"    # I

    .prologue
    .line 764
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanOrLater:Z

    if-eqz v0, :cond_0

    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceTextureThread:Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;

    invoke-static {v0, p1}, Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;->access$1700(Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;I)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public addCallback(Lorg/videolan/libvlc/IVLCVout$Callback;)V
    .locals 1
    .param p1, "callback"    # Lorg/videolan/libvlc/IVLCVout$Callback;

    .prologue
    .line 446
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mIVLCVoutCallbacks:Ljava/util/ArrayList;

    invoke-virtual {v0, p1}, Ljava/util/ArrayList;->contains(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_0

    .line 447
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mIVLCVoutCallbacks:Ljava/util/ArrayList;

    invoke-virtual {v0, p1}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 448
    :cond_0
    return-void
.end method

.method areSurfacesWaiting()Z
    .locals 2

    .prologue
    const/4 v0, 0x1

    .line 400
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v1}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v1

    if-ne v1, v0, :cond_0

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public areViewsAttached()Z
    .locals 1
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    .line 372
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v0}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public attachViews()V
    .locals 1
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    .line 339
    const/4 v0, 0x0

    invoke-virtual {p0, v0}, Lorg/videolan/libvlc/AWindow;->attachViews(Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;)V

    .line 340
    return-void
.end method

.method public attachViews(Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;)V
    .locals 5
    .param p1, "onNewVideoLayoutListener"    # Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    const/4 v3, 0x0

    .line 321
    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v2}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v2

    if-nez v2, :cond_0

    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v2, v2, v3

    if-nez v2, :cond_1

    .line 322
    :cond_0
    new-instance v2, Ljava/lang/IllegalStateException;

    const-string v3, "already attached or video view not configured"

    invoke-direct {v2, v3}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v2

    .line 323
    :cond_1
    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    const/4 v3, 0x1

    invoke-virtual {v2, v3}, Ljava/util/concurrent/atomic/AtomicInteger;->set(I)V

    .line 324
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v3

    .line 325
    :try_start_0
    iput-object p1, p0, Lorg/videolan/libvlc/AWindow;->mOnNewVideoLayoutListener:Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;

    .line 326
    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    const/4 v4, 0x0

    invoke-static {v2, v4}, Lorg/videolan/libvlc/AWindow$NativeLock;->access$1002(Lorg/videolan/libvlc/AWindow$NativeLock;Z)Z

    .line 327
    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    const/4 v4, 0x0

    invoke-static {v2, v4}, Lorg/videolan/libvlc/AWindow$NativeLock;->access$1102(Lorg/videolan/libvlc/AWindow$NativeLock;Z)Z

    .line 328
    monitor-exit v3
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 329
    const/4 v0, 0x0

    .local v0, "id":I
    :goto_0
    const/4 v2, 0x2

    if-ge v0, v2, :cond_3

    .line 330
    iget-object v2, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v1, v2, v0

    .line 331
    .local v1, "surfaceHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    if-eqz v1, :cond_2

    .line 332
    invoke-virtual {v1}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;->attach()V

    .line 329
    :cond_2
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 328
    .end local v0    # "id":I
    .end local v1    # "surfaceHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    :catchall_0
    move-exception v2

    :try_start_1
    monitor-exit v3
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v2

    .line 334
    .restart local v0    # "id":I
    :cond_3
    return-void
.end method

.method public detachViews()V
    .locals 7
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    const/4 v6, 0x0

    .line 345
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v3}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v3

    if-nez v3, :cond_1

    .line 367
    :cond_0
    :goto_0
    return-void

    .line 348
    :cond_1
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfacesState:Ljava/util/concurrent/atomic/AtomicInteger;

    const/4 v4, 0x0

    invoke-virtual {v3, v4}, Ljava/util/concurrent/atomic/AtomicInteger;->set(I)V

    .line 349
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mHandler:Landroid/os/Handler;

    invoke-virtual {v3, v6}, Landroid/os/Handler;->removeCallbacksAndMessages(Ljava/lang/Object;)V

    .line 350
    iget-object v4, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v4

    .line 351
    const/4 v3, 0x0

    :try_start_0
    iput-object v3, p0, Lorg/videolan/libvlc/AWindow;->mOnNewVideoLayoutListener:Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;

    .line 352
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    const/4 v5, 0x1

    invoke-static {v3, v5}, Lorg/videolan/libvlc/AWindow$NativeLock;->access$1102(Lorg/videolan/libvlc/AWindow$NativeLock;Z)Z

    .line 353
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    invoke-virtual {v3}, Ljava/lang/Object;->notifyAll()V

    .line 354
    monitor-exit v4
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 355
    const/4 v1, 0x0

    .local v1, "id":I
    :goto_1
    const/4 v3, 0x2

    if-ge v1, v3, :cond_3

    .line 356
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aget-object v2, v3, v1

    .line 357
    .local v2, "surfaceHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    if-eqz v2, :cond_2

    .line 358
    invoke-virtual {v2}, Lorg/videolan/libvlc/AWindow$SurfaceHelper;->release()V

    .line 359
    :cond_2
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceHelpers:[Lorg/videolan/libvlc/AWindow$SurfaceHelper;

    aput-object v6, v3, v1

    .line 355
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 354
    .end local v1    # "id":I
    .end local v2    # "surfaceHelper":Lorg/videolan/libvlc/AWindow$SurfaceHelper;
    :catchall_0
    move-exception v3

    :try_start_1
    monitor-exit v4
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v3

    .line 361
    .restart local v1    # "id":I
    :cond_3
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mIVLCVoutCallbacks:Ljava/util/ArrayList;

    invoke-virtual {v3}, Ljava/util/ArrayList;->iterator()Ljava/util/Iterator;

    move-result-object v3

    :goto_2
    invoke-interface {v3}, Ljava/util/Iterator;->hasNext()Z

    move-result v4

    if-eqz v4, :cond_4

    invoke-interface {v3}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/libvlc/IVLCVout$Callback;

    .line 362
    .local v0, "cb":Lorg/videolan/libvlc/IVLCVout$Callback;
    invoke-interface {v0, p0}, Lorg/videolan/libvlc/IVLCVout$Callback;->onSurfacesDestroyed(Lorg/videolan/libvlc/IVLCVout;)V

    goto :goto_2

    .line 363
    .end local v0    # "cb":Lorg/videolan/libvlc/IVLCVout$Callback;
    :cond_4
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceCallback:Lorg/videolan/libvlc/AWindow$SurfaceCallback;

    if-eqz v3, :cond_5

    .line 364
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceCallback:Lorg/videolan/libvlc/AWindow$SurfaceCallback;

    invoke-interface {v3, p0}, Lorg/videolan/libvlc/AWindow$SurfaceCallback;->onSurfacesDestroyed(Lorg/videolan/libvlc/AWindow;)V

    .line 365
    :cond_5
    sget-boolean v3, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanOrLater:Z

    if-eqz v3, :cond_0

    .line 366
    iget-object v3, p0, Lorg/videolan/libvlc/AWindow;->mSurfaceTextureThread:Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;

    invoke-static {v3}, Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;->access$1200(Lorg/videolan/libvlc/AWindow$SurfaceTextureThread;)V

    goto :goto_0
.end method

.method public removeCallback(Lorg/videolan/libvlc/IVLCVout$Callback;)V
    .locals 1
    .param p1, "callback"    # Lorg/videolan/libvlc/IVLCVout$Callback;

    .prologue
    .line 452
    iget-object v0, p0, Lorg/videolan/libvlc/AWindow;->mIVLCVoutCallbacks:Ljava/util/ArrayList;

    invoke-virtual {v0, p1}, Ljava/util/ArrayList;->remove(Ljava/lang/Object;)Z

    .line 453
    return-void
.end method

.method public sendMouseEvent(IIII)V
    .locals 7
    .param p1, "action"    # I
    .param p2, "button"    # I
    .param p3, "x"    # I
    .param p4, "y"    # I

    .prologue
    .line 405
    iget-object v6, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v6

    .line 406
    :try_start_0
    iget-wide v0, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-eqz v0, :cond_1

    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mMouseAction:I

    if-ne v0, p1, :cond_0

    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mMouseButton:I

    if-ne v0, p2, :cond_0

    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mMouseX:I

    if-ne v0, p3, :cond_0

    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mMouseY:I

    if-eq v0, p4, :cond_1

    .line 408
    :cond_0
    iget-wide v0, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    move v2, p1

    move v3, p2

    move v4, p3

    move v5, p4

    invoke-static/range {v0 .. v5}, Lorg/videolan/libvlc/AWindow;->nativeOnMouseEvent(JIIII)V

    .line 409
    :cond_1
    iput p1, p0, Lorg/videolan/libvlc/AWindow;->mMouseAction:I

    .line 410
    iput p2, p0, Lorg/videolan/libvlc/AWindow;->mMouseButton:I

    .line 411
    iput p3, p0, Lorg/videolan/libvlc/AWindow;->mMouseX:I

    .line 412
    iput p4, p0, Lorg/videolan/libvlc/AWindow;->mMouseY:I

    .line 413
    monitor-exit v6

    .line 414
    return-void

    .line 413
    :catchall_0
    move-exception v0

    monitor-exit v6
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public setSubtitlesSurface(Landroid/graphics/SurfaceTexture;)V
    .locals 3
    .param p1, "subtitlesSurfaceTexture"    # Landroid/graphics/SurfaceTexture;
    .annotation build Landroid/annotation/TargetApi;
        value = 0xe
    .end annotation

    .prologue
    .line 315
    const/4 v0, 0x1

    new-instance v1, Landroid/view/Surface;

    invoke-direct {v1, p1}, Landroid/view/Surface;-><init>(Landroid/graphics/SurfaceTexture;)V

    const/4 v2, 0x0

    invoke-direct {p0, v0, v1, v2}, Lorg/videolan/libvlc/AWindow;->setSurface(ILandroid/view/Surface;Landroid/view/SurfaceHolder;)V

    .line 316
    return-void
.end method

.method public setSubtitlesSurface(Landroid/view/Surface;Landroid/view/SurfaceHolder;)V
    .locals 1
    .param p1, "subtitlesSurface"    # Landroid/view/Surface;
    .param p2, "surfaceHolder"    # Landroid/view/SurfaceHolder;

    .prologue
    .line 309
    const/4 v0, 0x1

    invoke-direct {p0, v0, p1, p2}, Lorg/videolan/libvlc/AWindow;->setSurface(ILandroid/view/Surface;Landroid/view/SurfaceHolder;)V

    .line 310
    return-void
.end method

.method public setSubtitlesView(Landroid/view/SurfaceView;)V
    .locals 1
    .param p1, "subtitlesSurfaceView"    # Landroid/view/SurfaceView;
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    .line 298
    const/4 v0, 0x1

    invoke-direct {p0, v0, p1}, Lorg/videolan/libvlc/AWindow;->setView(ILandroid/view/SurfaceView;)V

    .line 299
    return-void
.end method

.method public setSubtitlesView(Landroid/view/TextureView;)V
    .locals 1
    .param p1, "subtitlesTextureView"    # Landroid/view/TextureView;
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    .line 304
    const/4 v0, 0x1

    invoke-direct {p0, v0, p1}, Lorg/videolan/libvlc/AWindow;->setView(ILandroid/view/TextureView;)V

    .line 305
    return-void
.end method

.method public setVideoSurface(Landroid/graphics/SurfaceTexture;)V
    .locals 3
    .param p1, "videoSurfaceTexture"    # Landroid/graphics/SurfaceTexture;
    .annotation build Landroid/annotation/TargetApi;
        value = 0xe
    .end annotation

    .prologue
    .line 292
    const/4 v0, 0x0

    new-instance v1, Landroid/view/Surface;

    invoke-direct {v1, p1}, Landroid/view/Surface;-><init>(Landroid/graphics/SurfaceTexture;)V

    const/4 v2, 0x0

    invoke-direct {p0, v0, v1, v2}, Lorg/videolan/libvlc/AWindow;->setSurface(ILandroid/view/Surface;Landroid/view/SurfaceHolder;)V

    .line 293
    return-void
.end method

.method public setVideoSurface(Landroid/view/Surface;Landroid/view/SurfaceHolder;)V
    .locals 1
    .param p1, "videoSurface"    # Landroid/view/Surface;
    .param p2, "surfaceHolder"    # Landroid/view/SurfaceHolder;

    .prologue
    .line 286
    const/4 v0, 0x0

    invoke-direct {p0, v0, p1, p2}, Lorg/videolan/libvlc/AWindow;->setSurface(ILandroid/view/Surface;Landroid/view/SurfaceHolder;)V

    .line 287
    return-void
.end method

.method public setVideoView(Landroid/view/SurfaceView;)V
    .locals 1
    .param p1, "videoSurfaceView"    # Landroid/view/SurfaceView;
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    .line 275
    const/4 v0, 0x0

    invoke-direct {p0, v0, p1}, Lorg/videolan/libvlc/AWindow;->setView(ILandroid/view/SurfaceView;)V

    .line 276
    return-void
.end method

.method public setVideoView(Landroid/view/TextureView;)V
    .locals 1
    .param p1, "videoTextureView"    # Landroid/view/TextureView;
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    .prologue
    .line 281
    const/4 v0, 0x0

    invoke-direct {p0, v0, p1}, Lorg/videolan/libvlc/AWindow;->setView(ILandroid/view/TextureView;)V

    .line 282
    return-void
.end method

.method public setWindowSize(II)V
    .locals 6
    .param p1, "width"    # I
    .param p2, "height"    # I

    .prologue
    .line 418
    iget-object v1, p0, Lorg/videolan/libvlc/AWindow;->mNativeLock:Lorg/videolan/libvlc/AWindow$NativeLock;

    monitor-enter v1

    .line 419
    :try_start_0
    iget-wide v2, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    const-wide/16 v4, 0x0

    cmp-long v0, v2, v4

    if-eqz v0, :cond_1

    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mWindowWidth:I

    if-ne v0, p1, :cond_0

    iget v0, p0, Lorg/videolan/libvlc/AWindow;->mWindowHeight:I

    if-eq v0, p2, :cond_1

    .line 420
    :cond_0
    iget-wide v2, p0, Lorg/videolan/libvlc/AWindow;->mCallbackNativeHandle:J

    invoke-static {v2, v3, p1, p2}, Lorg/videolan/libvlc/AWindow;->nativeOnWindowSize(JII)V

    .line 421
    :cond_1
    iput p1, p0, Lorg/videolan/libvlc/AWindow;->mWindowWidth:I

    .line 422
    iput p2, p0, Lorg/videolan/libvlc/AWindow;->mWindowHeight:I

    .line 423
    monitor-exit v1

    .line 424
    return-void

    .line 423
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method
