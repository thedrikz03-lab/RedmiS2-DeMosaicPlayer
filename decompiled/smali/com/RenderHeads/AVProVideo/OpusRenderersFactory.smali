.class public final Lcom/RenderHeads/AVProVideo/OpusRenderersFactory;
.super Ljava/lang/Object;
.source "OpusRenderersFactory.java"

# interfaces
.implements Lcom/google/android/exoplayer2/RenderersFactory;


# instance fields
.field private m_RenderersFactory:Lcom/google/android/exoplayer2/DefaultRenderersFactory;

.field private m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

.field private m_SpatialTrack:Lcom/twobigears/audio360exo/SpatialAudioTrack;


# direct methods
.method public constructor <init>(Lcom/twobigears/audio360/SpatDecoderQueue;Lcom/google/android/exoplayer2/DefaultRenderersFactory;Lcom/twobigears/audio360exo/SpatialAudioTrack;)V
    .locals 0
    .param p1, "spat"    # Lcom/twobigears/audio360/SpatDecoderQueue;
    .param p2, "renderersFactory"    # Lcom/google/android/exoplayer2/DefaultRenderersFactory;
    .param p3, "spatialTrack"    # Lcom/twobigears/audio360exo/SpatialAudioTrack;

    .prologue
    .line 30
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 31
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/OpusRenderersFactory;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    .line 32
    iput-object p2, p0, Lcom/RenderHeads/AVProVideo/OpusRenderersFactory;->m_RenderersFactory:Lcom/google/android/exoplayer2/DefaultRenderersFactory;

    .line 33
    iput-object p3, p0, Lcom/RenderHeads/AVProVideo/OpusRenderersFactory;->m_SpatialTrack:Lcom/twobigears/audio360exo/SpatialAudioTrack;

    .line 34
    return-void
.end method


# virtual methods
.method public final createRenderers(Landroid/os/Handler;Lcom/google/android/exoplayer2/video/VideoRendererEventListener;Lcom/google/android/exoplayer2/audio/AudioRendererEventListener;Lcom/google/android/exoplayer2/text/TextRenderer$Output;Lcom/google/android/exoplayer2/metadata/MetadataRenderer$Output;)[Lcom/google/android/exoplayer2/Renderer;
    .locals 8
    .param p1, "eventHandler"    # Landroid/os/Handler;
    .param p2, "videoRendererEventListener"    # Lcom/google/android/exoplayer2/video/VideoRendererEventListener;
    .param p3, "audioRendererEventListener"    # Lcom/google/android/exoplayer2/audio/AudioRendererEventListener;
    .param p4, "textRendererOutput"    # Lcom/google/android/exoplayer2/text/TextRenderer$Output;
    .param p5, "metadataRendererOutput"    # Lcom/google/android/exoplayer2/metadata/MetadataRenderer$Output;

    .prologue
    .line 42
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/OpusRenderersFactory;->m_RenderersFactory:Lcom/google/android/exoplayer2/DefaultRenderersFactory;

    move-object v1, p1

    move-object v2, p2

    move-object v3, p3

    move-object v4, p4

    move-object v5, p5

    invoke-virtual/range {v0 .. v5}, Lcom/google/android/exoplayer2/DefaultRenderersFactory;->createRenderers(Landroid/os/Handler;Lcom/google/android/exoplayer2/video/VideoRendererEventListener;Lcom/google/android/exoplayer2/audio/AudioRendererEventListener;Lcom/google/android/exoplayer2/text/TextRenderer$Output;Lcom/google/android/exoplayer2/metadata/MetadataRenderer$Output;)[Lcom/google/android/exoplayer2/Renderer;

    move-result-object v7

    .line 45
    .local v7, "renderers":[Lcom/google/android/exoplayer2/Renderer;
    const/4 v6, 0x0

    .local v6, "i":I
    :goto_0
    array-length v0, v7

    if-ge v6, v0, :cond_1

    .line 47
    aget-object v0, v7, v6

    invoke-interface {v0}, Lcom/google/android/exoplayer2/Renderer;->getTrackType()I

    move-result v0

    const/4 v1, 0x1

    if-ne v0, v1, :cond_0

    .line 49
    new-instance v0, Lcom/twobigears/audio360exo2/OpusRenderer;

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/OpusRenderersFactory;->m_SpatialTrack:Lcom/twobigears/audio360exo/SpatialAudioTrack;

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/twobigears/audio360exo2/OpusRenderer;-><init>(Lcom/twobigears/audio360exo/AudioTrackInterface;Z)V

    aput-object v0, v7, v6

    .line 45
    :cond_0
    add-int/lit8 v6, v6, 0x1

    goto :goto_0

    .line 53
    :cond_1
    return-object v7
.end method
