.class public Lcom/google/vr/ndk/base/BufferViewport;
.super Ljava/lang/Object;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/ndk/base/BufferViewport$Reprojection;,
        Lcom/google/vr/ndk/base/BufferViewport$EyeType;
    }
.end annotation


# static fields
.field public static final BUFFER_INDEX_EXTERNAL_SURFACE:I = -0x1

.field public static final EXTERNAL_SURFACE_ID_NONE:I = -0x1

.field private static final TAG:Ljava/lang/String;


# instance fields
.field nativeBufferViewport:J


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 58
    const-class v0, Lcom/google/vr/ndk/base/BufferViewport;

    invoke-virtual {v0}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/google/vr/ndk/base/BufferViewport;->TAG:Ljava/lang/String;

    return-void
.end method

.method constructor <init>(J)V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    iput-wide p1, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    .line 3
    return-void
.end method


# virtual methods
.method public equals(Ljava/lang/Object;)Z
    .locals 4

    .prologue
    .line 4
    instance-of v0, p1, Lcom/google/vr/ndk/base/BufferViewport;

    if-nez v0, :cond_0

    .line 5
    const/4 v0, 0x0

    .line 7
    :goto_0
    return v0

    .line 6
    :cond_0
    check-cast p1, Lcom/google/vr/ndk/base/BufferViewport;

    .line 7
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    iget-wide v2, p1, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, v2, v3}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportEqual(JJ)Z

    move-result v0

    goto :goto_0
.end method

.method protected finalize()V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Throwable;
        }
    .end annotation

    .prologue
    .line 8
    :try_start_0
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 9
    sget-object v0, Lcom/google/vr/ndk/base/BufferViewport;->TAG:Ljava/lang/String;

    const-string v1, "BufferViewport.shutdown() should be called to ensure resource cleanup"

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 10
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/BufferViewport;->shutdown()V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 11
    :cond_0
    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    .line 12
    return-void

    .line 13
    :catchall_0
    move-exception v0

    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    throw v0
.end method

.method public getExternalSurfaceId()I
    .locals 2

    .prologue
    .line 36
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportGetExternalSurfaceId(J)I

    move-result v0

    return v0
.end method

.method public getOpacity()F
    .locals 2

    .prologue
    .line 48
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportGetOpacity(J)F

    move-result v0

    return v0
.end method

.method public getReprojection()I
    .locals 2

    .prologue
    .line 43
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportGetReprojection(J)I

    move-result v0

    return v0
.end method

.method public getSourceBufferIndex()I
    .locals 2

    .prologue
    .line 33
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportGetSourceBufferIndex(J)I

    move-result v0

    return v0
.end method

.method public getSourceFov(Landroid/graphics/RectF;)V
    .locals 2

    .prologue
    .line 22
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportGetSourceFov(JLandroid/graphics/RectF;)V

    .line 23
    return-void
.end method

.method public getSourceUv(Landroid/graphics/RectF;)V
    .locals 2

    .prologue
    .line 18
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportGetSourceUv(JLandroid/graphics/RectF;)V

    .line 19
    return-void
.end method

.method public getTargetEye()I
    .locals 2

    .prologue
    .line 30
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportGetTargetEye(J)I

    move-result v0

    return v0
.end method

.method public getTransform([F)V
    .locals 2

    .prologue
    .line 26
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportGetTransform(J[F)V

    .line 27
    return-void
.end method

.method public getVignetteFraction(Landroid/graphics/PointF;)V
    .locals 2

    .prologue
    const v0, 0x3d23d70a    # 0.04f

    .line 51
    invoke-virtual {p1, v0, v0}, Landroid/graphics/PointF;->set(FF)V

    .line 52
    sget-object v0, Lcom/google/vr/ndk/base/BufferViewport;->TAG:Ljava/lang/String;

    const-string v1, "getVignetteFraction requires experimental GVR SDK"

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 53
    return-void
.end method

.method public setExternalSurface(Lcom/google/vr/ndk/base/ExternalSurface;)V
    .locals 4

    .prologue
    .line 39
    iget-wide v2, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    .line 40
    if-eqz p1, :cond_0

    invoke-virtual {p1}, Lcom/google/vr/ndk/base/ExternalSurface;->getNativeExternalSurface()J

    move-result-wide v0

    .line 41
    :goto_0
    invoke-static {v2, v3, v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetExternalSurface(JJ)V

    .line 42
    return-void

    .line 40
    :cond_0
    const-wide/16 v0, 0x0

    goto :goto_0
.end method

.method public setExternalSurfaceId(I)V
    .locals 2

    .prologue
    .line 37
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetExternalSurfaceId(JI)V

    .line 38
    return-void
.end method

.method public setEyeFromWorldMatrix([F)V
    .locals 0

    .prologue
    .line 56
    return-void
.end method

.method public setOpacity(F)V
    .locals 2

    .prologue
    .line 49
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetOpacity(JF)V

    .line 50
    return-void
.end method

.method public setReprojection(I)V
    .locals 2

    .prologue
    .line 44
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetReprojection(JI)V

    .line 45
    return-void
.end method

.method public setSourceBufferIndex(I)V
    .locals 2

    .prologue
    .line 34
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetSourceBufferIndex(JI)V

    .line 35
    return-void
.end method

.method public setSourceFov(Landroid/graphics/RectF;)V
    .locals 6

    .prologue
    .line 24
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    iget v2, p1, Landroid/graphics/RectF;->left:F

    iget v3, p1, Landroid/graphics/RectF;->top:F

    iget v4, p1, Landroid/graphics/RectF;->right:F

    iget v5, p1, Landroid/graphics/RectF;->bottom:F

    invoke-static/range {v0 .. v5}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetSourceFov(JFFFF)V

    .line 25
    return-void
.end method

.method public setSourceLayer(I)V
    .locals 2

    .prologue
    .line 46
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetSourceLayer(JI)V

    .line 47
    return-void
.end method

.method public setSourceUv(Landroid/graphics/RectF;)V
    .locals 6

    .prologue
    .line 20
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    iget v2, p1, Landroid/graphics/RectF;->left:F

    iget v3, p1, Landroid/graphics/RectF;->top:F

    iget v4, p1, Landroid/graphics/RectF;->right:F

    iget v5, p1, Landroid/graphics/RectF;->bottom:F

    invoke-static/range {v0 .. v5}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetSourceUv(JFFFF)V

    .line 21
    return-void
.end method

.method public setTargetEye(I)V
    .locals 2

    .prologue
    .line 31
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetTargetEye(JI)V

    .line 32
    return-void
.end method

.method public setTransform([F)V
    .locals 2

    .prologue
    .line 28
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportSetTransform(J[F)V

    .line 29
    return-void
.end method

.method public setVignetteFraction(Landroid/graphics/PointF;)V
    .locals 2

    .prologue
    .line 54
    sget-object v0, Lcom/google/vr/ndk/base/BufferViewport;->TAG:Ljava/lang/String;

    const-string v1, "setVignetteFraction requires experimental GVR SDK"

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 55
    return-void
.end method

.method public shutdown()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 14
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 15
    iget-wide v0, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeBufferViewportDestroy(J)V

    .line 16
    iput-wide v2, p0, Lcom/google/vr/ndk/base/BufferViewport;->nativeBufferViewport:J

    .line 17
    :cond_0
    return-void
.end method

.method public unsetEyeFromWorldMatrix()V
    .locals 0

    .prologue
    .line 57
    return-void
.end method
