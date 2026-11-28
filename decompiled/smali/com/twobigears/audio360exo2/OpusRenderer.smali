.class public final Lcom/twobigears/audio360exo2/OpusRenderer;
.super Lcom/twobigears/audio360exo2/AudioRenderer;
.source "OpusRenderer.java"


# static fields
.field private static final INITIAL_INPUT_BUFFER_SIZE:I = 0x1680

.field private static final NUM_BUFFERS:I = 0x10


# instance fields
.field private playbackParams:Lcom/google/android/exoplayer2/PlaybackParameters;


# direct methods
.method public constructor <init>(Lcom/twobigears/audio360exo/AudioTrackInterface;)V
    .locals 0
    .param p1, "track"    # Lcom/twobigears/audio360exo/AudioTrackInterface;

    .prologue
    .line 28
    invoke-direct {p0, p1}, Lcom/twobigears/audio360exo2/AudioRenderer;-><init>(Lcom/twobigears/audio360exo/AudioTrackInterface;)V

    .line 29
    return-void
.end method

.method public constructor <init>(Lcom/twobigears/audio360exo/AudioTrackInterface;Z)V
    .locals 0
    .param p1, "track"    # Lcom/twobigears/audio360exo/AudioTrackInterface;
    .param p2, "useAsMediaClock"    # Z

    .prologue
    .line 36
    invoke-direct {p0, p1, p2}, Lcom/twobigears/audio360exo2/AudioRenderer;-><init>(Lcom/twobigears/audio360exo/AudioTrackInterface;Z)V

    .line 37
    return-void
.end method


# virtual methods
.method protected bridge synthetic createDecoder(Lcom/google/android/exoplayer2/Format;)Lcom/google/android/exoplayer2/decoder/SimpleDecoder;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/audio/AudioDecoderException;
        }
    .end annotation

    .prologue
    .line 18
    invoke-virtual {p0, p1}, Lcom/twobigears/audio360exo2/OpusRenderer;->createDecoder(Lcom/google/android/exoplayer2/Format;)Lcom/twobigears/audio360exo2/OpusDecoder;

    move-result-object v0

    return-object v0
.end method

.method protected createDecoder(Lcom/google/android/exoplayer2/Format;)Lcom/twobigears/audio360exo2/OpusDecoder;
    .locals 4
    .param p1, "format"    # Lcom/google/android/exoplayer2/Format;
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/twobigears/audio360exo2/OpusDecoderException;
        }
    .end annotation

    .prologue
    const/16 v3, 0x10

    .line 50
    new-instance v0, Lcom/twobigears/audio360exo2/OpusDecoder;

    const/16 v1, 0x1680

    iget-object v2, p1, Lcom/google/android/exoplayer2/Format;->initializationData:Ljava/util/List;

    invoke-direct {v0, v3, v3, v1, v2}, Lcom/twobigears/audio360exo2/OpusDecoder;-><init>(IIILjava/util/List;)V

    return-object v0
.end method

.method public getPlaybackParameters()Lcom/google/android/exoplayer2/PlaybackParameters;
    .locals 2

    .prologue
    const/high16 v1, 0x3f800000    # 1.0f

    .line 62
    iget-object v0, p0, Lcom/twobigears/audio360exo2/OpusRenderer;->playbackParams:Lcom/google/android/exoplayer2/PlaybackParameters;

    if-nez v0, :cond_0

    .line 65
    new-instance v0, Lcom/google/android/exoplayer2/PlaybackParameters;

    invoke-direct {v0, v1, v1}, Lcom/google/android/exoplayer2/PlaybackParameters;-><init>(FF)V

    .line 67
    :goto_0
    return-object v0

    :cond_0
    iget-object v0, p0, Lcom/twobigears/audio360exo2/OpusRenderer;->playbackParams:Lcom/google/android/exoplayer2/PlaybackParameters;

    goto :goto_0
.end method

.method public setPlaybackParameters(Lcom/google/android/exoplayer2/PlaybackParameters;)Lcom/google/android/exoplayer2/PlaybackParameters;
    .locals 1
    .param p1, "playbackParameters"    # Lcom/google/android/exoplayer2/PlaybackParameters;

    .prologue
    .line 56
    iput-object p1, p0, Lcom/twobigears/audio360exo2/OpusRenderer;->playbackParams:Lcom/google/android/exoplayer2/PlaybackParameters;

    .line 57
    iget-object v0, p0, Lcom/twobigears/audio360exo2/OpusRenderer;->playbackParams:Lcom/google/android/exoplayer2/PlaybackParameters;

    return-object v0
.end method

.method protected supportsFormatInternal(Lcom/google/android/exoplayer2/Format;)I
    .locals 4
    .param p1, "format"    # Lcom/google/android/exoplayer2/Format;

    .prologue
    .line 41
    sget-boolean v0, Lcom/twobigears/audio360exo/OpusJNI;->IS_AVAILABLE:Z

    .line 42
    .local v0, "libAvailable":Z
    const-string v2, "audio/opus"

    iget-object v3, p1, Lcom/google/android/exoplayer2/Format;->sampleMimeType:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v1

    .line 43
    .local v1, "mimEquals":Z
    if-eqz v0, :cond_0

    if-eqz v1, :cond_0

    const/4 v2, 0x4

    :goto_0
    return v2

    :cond_0
    const/4 v2, 0x0

    goto :goto_0
.end method
