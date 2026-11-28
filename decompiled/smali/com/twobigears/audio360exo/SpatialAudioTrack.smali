.class public Lcom/twobigears/audio360exo/SpatialAudioTrack;
.super Ljava/lang/Object;
.source "SpatialAudioTrack.java"

# interfaces
.implements Lcom/twobigears/audio360exo/AudioTrackInterface;


# instance fields
.field private final NUM_BITS:I

.field private final NUM_BYTES_PER_SAMPLE:I

.field private final SAMPLE_RATE:D

.field private final SECONDS_TO_US:J

.field private channelMap:Lcom/twobigears/audio360/ChannelMap;

.field private resetTimeStampOffset:Z

.field private spat:Lcom/twobigears/audio360/SpatDecoderQueue;

.field private timeStampOffset:J


# direct methods
.method public constructor <init>(Lcom/twobigears/audio360/SpatDecoderQueue;Lcom/twobigears/audio360/ChannelMap;)V
    .locals 2
    .param p1, "spatDecoderQueue"    # Lcom/twobigears/audio360/SpatDecoderQueue;
    .param p2, "map"    # Lcom/twobigears/audio360/ChannelMap;

    .prologue
    .line 27
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 17
    const-wide v0, 0x40e7700000000000L    # 48000.0

    iput-wide v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->SAMPLE_RATE:D

    .line 18
    const/16 v0, 0x10

    iput v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->NUM_BITS:I

    .line 19
    const/4 v0, 0x2

    iput v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->NUM_BYTES_PER_SAMPLE:I

    .line 20
    const-wide/32 v0, 0xf4240

    iput-wide v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->SECONDS_TO_US:J

    .line 28
    iput-object p1, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    .line 29
    iput-object p2, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->channelMap:Lcom/twobigears/audio360/ChannelMap;

    .line 30
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->timeStampOffset:J

    .line 31
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->resetTimeStampOffset:Z

    .line 32
    return-void
.end method


# virtual methods
.method public configure(III)V
    .locals 4
    .param p1, "channelCount"    # I
    .param p2, "sampleRate"    # I
    .param p3, "numBits"    # I
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;
        }
    .end annotation

    .prologue
    .line 38
    const/16 v1, 0x10

    if-eq p3, v1, :cond_0

    .line 39
    new-instance v1, Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;

    const-string v2, "Incompatible bit depth"

    invoke-direct {v1, v2}, Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;-><init>(Ljava/lang/String;)V

    throw v1

    .line 42
    :cond_0
    const v1, 0xbb80

    if-eq p2, v1, :cond_1

    .line 43
    new-instance v1, Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;

    const-string v2, "Incompatible sample rate"

    invoke-direct {v1, v2}, Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;-><init>(Ljava/lang/String;)V

    throw v1

    .line 46
    :cond_1
    iget-object v1, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->channelMap:Lcom/twobigears/audio360/ChannelMap;

    invoke-static {v1}, Lcom/twobigears/audio360/Audio360;->getNumChannelsForMap(Lcom/twobigears/audio360/ChannelMap;)I

    move-result v0

    .line 47
    .local v0, "channels_for_map":I
    if-eq v0, p1, :cond_2

    .line 48
    new-instance v1, Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Incorrect number of channels for defined ChannelMap. The stream has "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, " channels, expected "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, " channels."

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-direct {v1, v2}, Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;-><init>(Ljava/lang/String;)V

    throw v1

    .line 52
    :cond_2
    return-void
.end method

.method public getCurrentPositionUs(Z)J
    .locals 8
    .param p1, "isEnded"    # Z

    .prologue
    .line 85
    iget-object v6, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v6}, Lcom/twobigears/audio360/SpatDecoderQueue;->getNumSamplesDequeuedPerChannel()Ljava/math/BigInteger;

    move-result-object v6

    invoke-virtual {v6}, Ljava/math/BigInteger;->doubleValue()D

    move-result-wide v2

    .line 86
    .local v2, "samples":D
    const-wide v6, 0x40e7700000000000L    # 48000.0

    div-double v4, v2, v6

    .line 87
    .local v4, "seconds":D
    const-wide v6, 0x412e848000000000L    # 1000000.0

    mul-double/2addr v6, v4

    double-to-long v0, v6

    .line 88
    .local v0, "engine_time":J
    iget-wide v6, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->timeStampOffset:J

    add-long/2addr v6, v0

    return-wide v6
.end method

.method public handleBuffer(Ljava/nio/ByteBuffer;J)Z
    .locals 4
    .param p1, "buffer"    # Ljava/nio/ByteBuffer;
    .param p2, "presentationTimeUs"    # J

    .prologue
    const/4 v1, 0x0

    .line 59
    iget-boolean v2, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->resetTimeStampOffset:Z

    if-eqz v2, :cond_0

    .line 60
    iput-wide p2, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->timeStampOffset:J

    .line 61
    iput-boolean v1, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->resetTimeStampOffset:Z

    .line 64
    :cond_0
    invoke-virtual {p1}, Ljava/nio/ByteBuffer;->capacity()I

    move-result v2

    div-int/lit8 v0, v2, 0x2

    .line 65
    .local v0, "num_samples":I
    iget-object v2, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    iget-object v3, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->channelMap:Lcom/twobigears/audio360/ChannelMap;

    invoke-virtual {v2, v3}, Lcom/twobigears/audio360/SpatDecoderQueue;->getFreeSpaceInQueue(Lcom/twobigears/audio360/ChannelMap;)I

    move-result v2

    if-lt v2, v0, :cond_1

    .line 67
    iget-object v1, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    iget-object v2, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->channelMap:Lcom/twobigears/audio360/ChannelMap;

    invoke-virtual {v1, p1, v0, v2}, Lcom/twobigears/audio360/SpatDecoderQueue;->enqueueDataInt16(Ljava/nio/ByteBuffer;ILcom/twobigears/audio360/ChannelMap;)I

    .line 68
    const/4 v1, 0x1

    .line 70
    :cond_1
    return v1
.end method

.method public handleEndOfStream()V
    .locals 2

    .prologue
    .line 75
    iget-object v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/twobigears/audio360/SpatDecoderQueue;->setEndOfStream(Z)V

    .line 76
    return-void
.end method

.method public hasPendingData()Z
    .locals 2

    .prologue
    .line 80
    iget-object v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    iget-object v1, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->channelMap:Lcom/twobigears/audio360/ChannelMap;

    invoke-virtual {v0, v1}, Lcom/twobigears/audio360/SpatDecoderQueue;->getFreeSpaceInQueue(Lcom/twobigears/audio360/ChannelMap;)I

    move-result v0

    if-lez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public pause()V
    .locals 1

    .prologue
    .line 104
    iget-object v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v0}, Lcom/twobigears/audio360/SpatDecoderQueue;->pause()Lcom/twobigears/audio360/EngineError;

    .line 105
    return-void
.end method

.method public play()V
    .locals 1

    .prologue
    .line 99
    iget-object v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v0}, Lcom/twobigears/audio360/SpatDecoderQueue;->play()Lcom/twobigears/audio360/EngineError;

    .line 100
    return-void
.end method

.method public release()V
    .locals 1

    .prologue
    .line 109
    iget-object v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v0}, Lcom/twobigears/audio360/SpatDecoderQueue;->flushQueue()V

    .line 110
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->resetTimeStampOffset:Z

    .line 111
    return-void
.end method

.method public reset()V
    .locals 1

    .prologue
    .line 93
    iget-object v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v0}, Lcom/twobigears/audio360/SpatDecoderQueue;->flushQueue()V

    .line 94
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->resetTimeStampOffset:Z

    .line 95
    return-void
.end method

.method public setVolume(F)V
    .locals 2
    .param p1, "volume"    # F

    .prologue
    .line 115
    iget-object v0, p0, Lcom/twobigears/audio360exo/SpatialAudioTrack;->spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    const/4 v1, 0x0

    invoke-virtual {v0, p1, v1}, Lcom/twobigears/audio360/SpatDecoderQueue;->setVolume(FF)V

    .line 116
    return-void
.end method
