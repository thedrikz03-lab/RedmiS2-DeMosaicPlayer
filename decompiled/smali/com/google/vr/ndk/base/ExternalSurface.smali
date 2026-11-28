.class public Lcom/google/vr/ndk/base/ExternalSurface;
.super Ljava/lang/Object;
.source "SourceFile"


# static fields
.field private static final TAG:Ljava/lang/String;


# instance fields
.field private nativeExternalSurface:J


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 31
    const-class v0, Lcom/google/vr/ndk/base/ExternalSurface;

    invoke-virtual {v0}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/google/vr/ndk/base/ExternalSurface;->TAG:Ljava/lang/String;

    return-void
.end method

.method constructor <init>(J)V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    iput-wide p1, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    .line 3
    return-void
.end method

.method constructor <init>(Lcom/google/vr/ndk/base/GvrApi;Lcom/google/vr/ndk/base/GvrLayout$ExternalSurfaceListener;Landroid/os/Handler;)V
    .locals 4

    .prologue
    .line 4
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 5
    if-nez p2, :cond_0

    .line 6
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "ExternalSurface creation requires a valid listener."

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 7
    :cond_0
    if-nez p3, :cond_1

    .line 8
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "ExternalSurface creation requires a valid Handler."

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 9
    :cond_1
    new-instance v0, Lcom/google/vr/ndk/base/ExternalSurface$1;

    invoke-direct {v0, p0, p2}, Lcom/google/vr/ndk/base/ExternalSurface$1;-><init>(Lcom/google/vr/ndk/base/ExternalSurface;Lcom/google/vr/ndk/base/GvrLayout$ExternalSurfaceListener;)V

    .line 10
    new-instance v1, Lcom/google/vr/ndk/base/ExternalSurface$2;

    invoke-direct {v1, p0, p2}, Lcom/google/vr/ndk/base/ExternalSurface$2;-><init>(Lcom/google/vr/ndk/base/ExternalSurface;Lcom/google/vr/ndk/base/GvrLayout$ExternalSurfaceListener;)V

    .line 12
    invoke-virtual {p1}, Lcom/google/vr/ndk/base/GvrApi;->getNativeGvrContext()J

    move-result-wide v2

    .line 13
    invoke-static {v2, v3, v0, v1, p3}, Lcom/google/vr/ndk/base/GvrApi;->nativeExternalSurfaceCreateWithListeners(JLjava/lang/Runnable;Ljava/lang/Runnable;Landroid/os/Handler;)J

    move-result-wide v0

    iput-wide v0, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    .line 14
    iget-wide v0, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-nez v0, :cond_2

    .line 15
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "ExternalSurface creation failed. Is reprojection enabled?"

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 16
    :cond_2
    return-void
.end method

.method static synthetic access$000()Ljava/lang/String;
    .locals 1

    .prologue
    .line 30
    sget-object v0, Lcom/google/vr/ndk/base/ExternalSurface;->TAG:Ljava/lang/String;

    return-object v0
.end method


# virtual methods
.method protected finalize()V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Throwable;
        }
    .end annotation

    .prologue
    .line 17
    :try_start_0
    iget-wide v0, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 18
    sget-object v0, Lcom/google/vr/ndk/base/ExternalSurface;->TAG:Ljava/lang/String;

    const-string v1, "ExternalSurface.shutdown() should be called to ensure resource cleanup"

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 19
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/ExternalSurface;->shutdown()V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 20
    :cond_0
    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    .line 21
    return-void

    .line 22
    :catchall_0
    move-exception v0

    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    throw v0
.end method

.method public getId()I
    .locals 2

    .prologue
    .line 24
    iget-wide v0, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeExternalSurfaceGetId(J)I

    move-result v0

    return v0
.end method

.method getNativeExternalSurface()J
    .locals 2

    .prologue
    .line 29
    iget-wide v0, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    return-wide v0
.end method

.method public getSurface()Landroid/view/Surface;
    .locals 2

    .prologue
    .line 23
    iget-wide v0, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeExternalSurfaceGetSurface(J)Landroid/view/Surface;

    move-result-object v0

    return-object v0
.end method

.method public shutdown()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 25
    iget-wide v0, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 26
    iget-wide v0, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeExternalSurfaceDestroy(J)V

    .line 27
    iput-wide v2, p0, Lcom/google/vr/ndk/base/ExternalSurface;->nativeExternalSurface:J

    .line 28
    :cond_0
    return-void
.end method
