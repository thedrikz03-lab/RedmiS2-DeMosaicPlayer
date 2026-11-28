.class public Lcom/google/vr/ndk/base/BufferSpec;
.super Ljava/lang/Object;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/ndk/base/BufferSpec$DepthStencilFormat;,
        Lcom/google/vr/ndk/base/BufferSpec$ColorFormat;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String;


# instance fields
.field nativeBufferSpec:J


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 33
    const-class v0, Lcom/google/vr/ndk/base/BufferSpec;

    invoke-virtual {v0}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/google/vr/ndk/base/BufferSpec;->TAG:Ljava/lang/String;

    return-void
.end method

.method constructor <init>(J)V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    iput-wide p1, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    .line 3
    return-void
.end method

.method public static isValidColorFormat(I)Z
    .locals 1

    .prologue
    .line 31
    if-ltz p0, :cond_0

    const/4 v0, 0x2

    if-ge p0, v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public static isValidDepthStencilFormat(I)Z
    .locals 1

    .prologue
    .line 32
    const/16 v0, 0xff

    if-eq p0, v0, :cond_0

    if-ltz p0, :cond_1

    const/4 v0, 0x6

    if-ge p0, v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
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
    .line 4
    :try_start_0
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 5
    sget-object v0, Lcom/google/vr/ndk/base/BufferSpec;->TAG:Ljava/lang/String;

    const-string v1, "BufferSpec.shutdown() should be called to ensure resource cleanup"

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 6
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/BufferSpec;->shutdown()V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 7
    :cond_0
    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    .line 8
    return-void

    .line 9
    :catchall_0
    move-exception v0

    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    throw v0
.end method

.method public getSamples()I
    .locals 2

    .prologue
    .line 18
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferSpecGetSamples(J)I

    move-result v0

    return v0
.end method

.method public getSize(Landroid/graphics/Point;)V
    .locals 2

    .prologue
    .line 14
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferSpecGetSize(JLandroid/graphics/Point;)V

    .line 15
    return-void
.end method

.method public setColorFormat(I)V
    .locals 2

    .prologue
    .line 21
    invoke-static {p1}, Lcom/google/vr/ndk/base/BufferSpec;->isValidColorFormat(I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 22
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Invalid color format."

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 23
    :cond_0
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferSpecSetColorFormat(JI)V

    .line 24
    return-void
.end method

.method public setDepthStencilFormat(I)V
    .locals 2

    .prologue
    .line 25
    invoke-static {p1}, Lcom/google/vr/ndk/base/BufferSpec;->isValidDepthStencilFormat(I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 26
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Invalid depth-stencil format."

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 27
    :cond_0
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferSpecSetDepthStencilFormat(JI)V

    .line 28
    return-void
.end method

.method public setMultiviewLayers(I)V
    .locals 2

    .prologue
    .line 29
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferSpecSetMultiviewLayers(JI)V

    .line 30
    return-void
.end method

.method public setSamples(I)V
    .locals 2

    .prologue
    .line 19
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferSpecSetSamples(JI)V

    .line 20
    return-void
.end method

.method public setSize(Landroid/graphics/Point;)V
    .locals 4

    .prologue
    .line 16
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    iget v2, p1, Landroid/graphics/Point;->x:I

    iget v3, p1, Landroid/graphics/Point;->y:I

    invoke-static {v0, v1, v2, v3}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferSpecSetSize(JII)V

    .line 17
    return-void
.end method

.method public shutdown()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 10
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 11
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferSpecDestroy(J)V

    .line 12
    iput-wide v2, p0, Lcom/google/vr/ndk/base/BufferSpec;->nativeBufferSpec:J

    .line 13
    :cond_0
    return-void
.end method
