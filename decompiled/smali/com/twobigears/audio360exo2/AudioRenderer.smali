.class public abstract Lcom/twobigears/audio360exo2/AudioRenderer;
.super Lcom/google/android/exoplayer2/BaseRenderer;
.source "AudioRenderer.java"

# interfaces
.implements Lcom/google/android/exoplayer2/util/MediaClock;


# static fields
.field private static final REINITIALIZATION_STATE_NONE:I = 0x0

.field private static final REINITIALIZATION_STATE_SIGNAL_END_OF_STREAM:I = 0x1

.field private static final REINITIALIZATION_STATE_WAIT_END_OF_STREAM:I = 0x2


# instance fields
.field private allowPositionDiscontinuity:Z

.field private audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

.field private audioTrackNeedsConfigure:Z

.field private currentPositionUs:J

.field private decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/exoplayer2/decoder/SimpleDecoder",
            "<",
            "Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;",
            "+",
            "Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;",
            "+",
            "Lcom/google/android/exoplayer2/audio/AudioDecoderException;",
            ">;"
        }
    .end annotation
.end field

.field private decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

.field private decoderReceivedBuffers:Z

.field private decoderReinitializationState:I

.field private final flagsOnlyBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

.field private final formatHolder:Lcom/google/android/exoplayer2/FormatHolder;

.field private inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

.field private inputFormat:Lcom/google/android/exoplayer2/Format;

.field private inputStreamEnded:Z

.field private outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

.field private outputStreamEnded:Z

.field private useMediaClock:Z


# direct methods
.method public constructor <init>(Lcom/twobigears/audio360exo/AudioTrackInterface;)V
    .locals 1
    .param p1, "track"    # Lcom/twobigears/audio360exo/AudioTrackInterface;

    .prologue
    .line 85
    const/4 v0, 0x1

    invoke-direct {p0, p1, v0}, Lcom/twobigears/audio360exo2/AudioRenderer;-><init>(Lcom/twobigears/audio360exo/AudioTrackInterface;Z)V

    .line 86
    return-void
.end method

.method public constructor <init>(Lcom/twobigears/audio360exo/AudioTrackInterface;Z)V
    .locals 2
    .param p1, "track"    # Lcom/twobigears/audio360exo/AudioTrackInterface;
    .param p2, "useAsMediaClock"    # Z

    .prologue
    const/4 v1, 0x1

    .line 93
    invoke-direct {p0, v1}, Lcom/google/android/exoplayer2/BaseRenderer;-><init>(I)V

    .line 94
    iput-object p1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    .line 95
    new-instance v0, Lcom/google/android/exoplayer2/FormatHolder;

    invoke-direct {v0}, Lcom/google/android/exoplayer2/FormatHolder;-><init>()V

    iput-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->formatHolder:Lcom/google/android/exoplayer2/FormatHolder;

    .line 96
    const/4 v0, 0x0

    iput v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReinitializationState:I

    .line 97
    iput-boolean v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrackNeedsConfigure:Z

    .line 98
    iput-boolean p2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->useMediaClock:Z

    .line 99
    invoke-static {}, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->newFlagsOnlyInstance()Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    move-result-object v0

    iput-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->flagsOnlyBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    .line 100
    return-void
.end method

.method private drainOutputBuffer()Z
    .locals 9
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;,
            Lcom/google/android/exoplayer2/audio/AudioDecoderException;,
            Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;,
            Lcom/google/android/exoplayer2/audio/AudioTrack$InitializationException;,
            Lcom/google/android/exoplayer2/audio/AudioTrack$WriteException;
        }
    .end annotation

    .prologue
    const/4 v8, 0x0

    const/4 v7, 0x2

    const/4 v3, 0x1

    const/4 v2, 0x0

    .line 181
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    if-nez v1, :cond_2

    .line 182
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;->dequeueOutputBuffer()Lcom/google/android/exoplayer2/decoder/OutputBuffer;

    move-result-object v1

    check-cast v1, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    iput-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    .line 183
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    if-nez v1, :cond_1

    .line 220
    :cond_0
    :goto_0
    return v2

    .line 186
    :cond_1
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    iget v4, v1, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->skippedOutputBufferCount:I

    iget-object v5, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    iget v5, v5, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->skippedOutputBufferCount:I

    add-int/2addr v4, v5

    iput v4, v1, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->skippedOutputBufferCount:I

    .line 189
    :cond_2
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->isEndOfStream()Z

    move-result v1

    if-eqz v1, :cond_4

    .line 190
    iget v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReinitializationState:I

    if-ne v1, v7, :cond_3

    .line 192
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->releaseDecoder()V

    .line 193
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->maybeInitDecoder()V

    .line 195
    iput-boolean v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrackNeedsConfigure:Z

    goto :goto_0

    .line 197
    :cond_3
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->release()V

    .line 198
    iput-object v8, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    .line 199
    iput-boolean v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputStreamEnded:Z

    .line 200
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    invoke-interface {v1}, Lcom/twobigears/audio360exo/AudioTrackInterface;->handleEndOfStream()V

    goto :goto_0

    .line 205
    :cond_4
    iget-boolean v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrackNeedsConfigure:Z

    if-eqz v1, :cond_5

    .line 206
    invoke-virtual {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->getOutputFormat()Lcom/google/android/exoplayer2/Format;

    move-result-object v0

    .line 207
    .local v0, "outputFormat":Lcom/google/android/exoplayer2/Format;
    iget-object v4, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    iget v5, v0, Lcom/google/android/exoplayer2/Format;->channelCount:I

    iget v6, v0, Lcom/google/android/exoplayer2/Format;->sampleRate:I

    iget v1, v0, Lcom/google/android/exoplayer2/Format;->pcmEncoding:I

    if-ne v1, v7, :cond_6

    const/16 v1, 0x10

    :goto_1
    invoke-interface {v4, v5, v6, v1}, Lcom/twobigears/audio360exo/AudioTrackInterface;->configure(III)V

    .line 210
    iput-boolean v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrackNeedsConfigure:Z

    .line 213
    .end local v0    # "outputFormat":Lcom/google/android/exoplayer2/Format;
    :cond_5
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    iget-object v4, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    iget-object v4, v4, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->data:Ljava/nio/ByteBuffer;

    iget-object v5, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    iget-wide v6, v5, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->timeUs:J

    invoke-interface {v1, v4, v6, v7}, Lcom/twobigears/audio360exo/AudioTrackInterface;->handleBuffer(Ljava/nio/ByteBuffer;J)Z

    move-result v1

    if-eqz v1, :cond_0

    .line 214
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    iget v2, v1, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->renderedOutputBufferCount:I

    add-int/lit8 v2, v2, 0x1

    iput v2, v1, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->renderedOutputBufferCount:I

    .line 215
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->release()V

    .line 216
    iput-object v8, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    move v2, v3

    .line 217
    goto :goto_0

    .restart local v0    # "outputFormat":Lcom/google/android/exoplayer2/Format;
    :cond_6
    move v1, v2

    .line 207
    goto :goto_1
.end method

.method private feedInputBuffer()Z
    .locals 6
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/audio/AudioDecoderException;,
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    const/4 v4, 0x2

    const/4 v5, 0x0

    const/4 v2, 0x1

    const/4 v1, 0x0

    .line 224
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    if-eqz v3, :cond_0

    iget v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReinitializationState:I

    if-eq v3, v4, :cond_0

    iget-boolean v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputStreamEnded:Z

    if-eqz v3, :cond_1

    .line 265
    :cond_0
    :goto_0
    return v1

    .line 230
    :cond_1
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    if-nez v3, :cond_2

    .line 231
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;->dequeueInputBuffer()Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    move-result-object v3

    iput-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    .line 232
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    if-eqz v3, :cond_0

    .line 237
    :cond_2
    iget v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReinitializationState:I

    if-ne v3, v2, :cond_3

    .line 238
    iget-object v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    const/4 v3, 0x4

    invoke-virtual {v2, v3}, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->setFlags(I)V

    .line 239
    iget-object v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {v2, v3}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;->queueInputBuffer(Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;)V

    .line 240
    iput-object v5, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    .line 241
    iput v4, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReinitializationState:I

    goto :goto_0

    .line 245
    :cond_3
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->formatHolder:Lcom/google/android/exoplayer2/FormatHolder;

    iget-object v4, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {p0, v3, v4, v1}, Lcom/twobigears/audio360exo2/AudioRenderer;->readSource(Lcom/google/android/exoplayer2/FormatHolder;Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;Z)I

    move-result v0

    .line 247
    .local v0, "result":I
    const/4 v3, -0x3

    if-eq v0, v3, :cond_0

    .line 250
    const/4 v3, -0x5

    if-ne v0, v3, :cond_4

    .line 251
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->formatHolder:Lcom/google/android/exoplayer2/FormatHolder;

    iget-object v1, v1, Lcom/google/android/exoplayer2/FormatHolder;->format:Lcom/google/android/exoplayer2/Format;

    invoke-direct {p0, v1}, Lcom/twobigears/audio360exo2/AudioRenderer;->onInputFormatChanged(Lcom/google/android/exoplayer2/Format;)V

    move v1, v2

    .line 252
    goto :goto_0

    .line 254
    :cond_4
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->isEndOfStream()Z

    move-result v3

    if-eqz v3, :cond_5

    .line 255
    iput-boolean v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputStreamEnded:Z

    .line 256
    iget-object v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {v2, v3}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;->queueInputBuffer(Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;)V

    .line 257
    iput-object v5, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    goto :goto_0

    .line 260
    :cond_5
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->flip()V

    .line 261
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {v1, v3}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;->queueInputBuffer(Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;)V

    .line 262
    iput-boolean v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReceivedBuffers:Z

    .line 263
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    iget v3, v1, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->inputBufferCount:I

    add-int/lit8 v3, v3, 0x1

    iput v3, v1, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->inputBufferCount:I

    .line 264
    iput-object v5, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    move v1, v2

    .line 265
    goto :goto_0
.end method

.method private flushDecoder()V
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 269
    iget v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReinitializationState:I

    if-eqz v0, :cond_0

    .line 270
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->releaseDecoder()V

    .line 271
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->maybeInitDecoder()V

    .line 281
    :goto_0
    return-void

    .line 273
    :cond_0
    iput-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    .line 274
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    if-eqz v0, :cond_1

    .line 275
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->release()V

    .line 276
    iput-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    .line 278
    :cond_1
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;->flush()V

    .line 279
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReceivedBuffers:Z

    goto :goto_0
.end method

.method private maybeInitDecoder()V
    .locals 3
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    .line 345
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    if-eqz v1, :cond_0

    .line 357
    :goto_0
    return-void

    .line 350
    :cond_0
    :try_start_0
    const-string v1, "createAudioDecoder"

    invoke-static {v1}, Lcom/google/android/exoplayer2/util/TraceUtil;->beginSection(Ljava/lang/String;)V

    .line 351
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputFormat:Lcom/google/android/exoplayer2/Format;

    invoke-virtual {p0, v1}, Lcom/twobigears/audio360exo2/AudioRenderer;->createDecoder(Lcom/google/android/exoplayer2/Format;)Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    move-result-object v1

    iput-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    .line 352
    invoke-static {}, Lcom/google/android/exoplayer2/util/TraceUtil;->endSection()V

    .line 353
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    iget v2, v1, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->decoderInitCount:I

    add-int/lit8 v2, v2, 0x1

    iput v2, v1, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->decoderInitCount:I
    :try_end_0
    .catch Lcom/google/android/exoplayer2/audio/AudioDecoderException; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_0

    .line 354
    :catch_0
    move-exception v0

    .line 355
    .local v0, "e":Lcom/google/android/exoplayer2/audio/AudioDecoderException;
    invoke-virtual {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->getIndex()I

    move-result v1

    invoke-static {v0, v1}, Lcom/google/android/exoplayer2/ExoPlaybackException;->createForRenderer(Ljava/lang/Exception;I)Lcom/google/android/exoplayer2/ExoPlaybackException;

    move-result-object v1

    throw v1
.end method

.method private onInputFormatChanged(Lcom/google/android/exoplayer2/Format;)V
    .locals 2
    .param p1, "newFormat"    # Lcom/google/android/exoplayer2/Format;
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x1

    .line 389
    iput-object p1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputFormat:Lcom/google/android/exoplayer2/Format;

    .line 390
    iget-boolean v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReceivedBuffers:Z

    if-eqz v0, :cond_0

    .line 392
    iput v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReinitializationState:I

    .line 399
    :goto_0
    return-void

    .line 395
    :cond_0
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->releaseDecoder()V

    .line 396
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->maybeInitDecoder()V

    .line 397
    iput-boolean v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrackNeedsConfigure:Z

    goto :goto_0
.end method

.method private readFormat()Z
    .locals 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    const/4 v2, 0x0

    const/4 v1, 0x1

    .line 374
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->flagsOnlyBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->clear()V

    .line 375
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->formatHolder:Lcom/google/android/exoplayer2/FormatHolder;

    iget-object v4, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->flagsOnlyBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {p0, v3, v4, v1}, Lcom/twobigears/audio360exo2/AudioRenderer;->readSource(Lcom/google/android/exoplayer2/FormatHolder;Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;Z)I

    move-result v0

    .line 376
    .local v0, "result":I
    const/4 v3, -0x5

    if-ne v0, v3, :cond_0

    .line 377
    iget-object v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->formatHolder:Lcom/google/android/exoplayer2/FormatHolder;

    iget-object v2, v2, Lcom/google/android/exoplayer2/FormatHolder;->format:Lcom/google/android/exoplayer2/Format;

    invoke-direct {p0, v2}, Lcom/twobigears/audio360exo2/AudioRenderer;->onInputFormatChanged(Lcom/google/android/exoplayer2/Format;)V

    .line 385
    :goto_0
    return v1

    .line 379
    :cond_0
    const/4 v3, -0x4

    if-ne v0, v3, :cond_1

    .line 381
    iget-object v3, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->flagsOnlyBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->isEndOfStream()Z

    move-result v3

    invoke-static {v3}, Lcom/google/android/exoplayer2/util/Assertions;->checkState(Z)V

    .line 382
    iput-boolean v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputStreamEnded:Z

    move v1, v2

    .line 383
    goto :goto_0

    :cond_1
    move v1, v2

    .line 385
    goto :goto_0
.end method

.method private releaseDecoder()V
    .locals 3

    .prologue
    const/4 v2, 0x0

    const/4 v1, 0x0

    .line 360
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    if-nez v0, :cond_0

    .line 371
    :goto_0
    return-void

    .line 364
    :cond_0
    iput-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputBuffer:Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    .line 365
    iput-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    .line 366
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;->release()V

    .line 367
    iput-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    .line 368
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    iget v1, v0, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->decoderReleaseCount:I

    add-int/lit8 v1, v1, 0x1

    iput v1, v0, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->decoderReleaseCount:I

    .line 369
    iput v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReinitializationState:I

    .line 370
    iput-boolean v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderReceivedBuffers:Z

    goto :goto_0
.end method


# virtual methods
.method protected abstract createDecoder(Lcom/google/android/exoplayer2/Format;)Lcom/google/android/exoplayer2/decoder/SimpleDecoder;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/exoplayer2/Format;",
            ")",
            "Lcom/google/android/exoplayer2/decoder/SimpleDecoder",
            "<",
            "Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;",
            "+",
            "Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;",
            "+",
            "Lcom/google/android/exoplayer2/audio/AudioDecoderException;",
            ">;"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/audio/AudioDecoderException;
        }
    .end annotation
.end method

.method public getMediaClock()Lcom/google/android/exoplayer2/util/MediaClock;
    .locals 1

    .prologue
    .line 104
    iget-boolean v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->useMediaClock:Z

    if-eqz v0, :cond_0

    .end local p0    # "this":Lcom/twobigears/audio360exo2/AudioRenderer;
    :goto_0
    return-object p0

    .restart local p0    # "this":Lcom/twobigears/audio360exo2/AudioRenderer;
    :cond_0
    const/4 p0, 0x0

    goto :goto_0
.end method

.method protected getOutputFormat()Lcom/google/android/exoplayer2/Format;
    .locals 12

    .prologue
    const/4 v3, -0x1

    const/4 v0, 0x0

    .line 174
    const-string v1, "audio/raw"

    iget-object v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputFormat:Lcom/google/android/exoplayer2/Format;

    iget v5, v2, Lcom/google/android/exoplayer2/Format;->channelCount:I

    iget-object v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputFormat:Lcom/google/android/exoplayer2/Format;

    iget v6, v2, Lcom/google/android/exoplayer2/Format;->sampleRate:I

    const/4 v7, 0x2

    const/4 v10, 0x0

    move-object v2, v0

    move v4, v3

    move-object v8, v0

    move-object v9, v0

    move-object v11, v0

    invoke-static/range {v0 .. v11}, Lcom/google/android/exoplayer2/Format;->createAudioSampleFormat(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IIIIILjava/util/List;Lcom/google/android/exoplayer2/drm/DrmInitData;ILjava/lang/String;)Lcom/google/android/exoplayer2/Format;

    move-result-object v0

    return-object v0
.end method

.method public getPositionUs()J
    .locals 4

    .prologue
    .line 296
    iget-object v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    invoke-virtual {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->isEnded()Z

    move-result v3

    invoke-interface {v2, v3}, Lcom/twobigears/audio360exo/AudioTrackInterface;->getCurrentPositionUs(Z)J

    move-result-wide v0

    .line 297
    .local v0, "newCurrentPositionUs":J
    const-wide/high16 v2, -0x8000000000000000L

    cmp-long v2, v0, v2

    if-eqz v2, :cond_0

    .line 298
    iget-boolean v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->allowPositionDiscontinuity:Z

    if-eqz v2, :cond_1

    .line 299
    .end local v0    # "newCurrentPositionUs":J
    :goto_0
    iput-wide v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->currentPositionUs:J

    .line 300
    const/4 v2, 0x0

    iput-boolean v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->allowPositionDiscontinuity:Z

    .line 302
    :cond_0
    iget-wide v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->currentPositionUs:J

    return-wide v2

    .line 298
    .restart local v0    # "newCurrentPositionUs":J
    :cond_1
    iget-wide v2, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->currentPositionUs:J

    .line 299
    invoke-static {v2, v3, v0, v1}, Ljava/lang/Math;->max(JJ)J

    move-result-wide v0

    goto :goto_0
.end method

.method public handleMessage(ILjava/lang/Object;)V
    .locals 2
    .param p1, "messageType"    # I
    .param p2, "message"    # Ljava/lang/Object;
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    .line 403
    packed-switch p1, :pswitch_data_0

    .line 408
    invoke-super {p0, p1, p2}, Lcom/google/android/exoplayer2/BaseRenderer;->handleMessage(ILjava/lang/Object;)V

    .line 411
    .end local p2    # "message":Ljava/lang/Object;
    :goto_0
    return-void

    .line 405
    .restart local p2    # "message":Ljava/lang/Object;
    :pswitch_0
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    check-cast p2, Ljava/lang/Float;

    .end local p2    # "message":Ljava/lang/Object;
    invoke-virtual {p2}, Ljava/lang/Float;->floatValue()F

    move-result v1

    invoke-interface {v0, v1}, Lcom/twobigears/audio360exo/AudioTrackInterface;->setVolume(F)V

    goto :goto_0

    .line 403
    nop

    :pswitch_data_0
    .packed-switch 0x2
        :pswitch_0
    .end packed-switch
.end method

.method public isEnded()Z
    .locals 1

    .prologue
    .line 285
    iget-boolean v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputStreamEnded:Z

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    invoke-interface {v0}, Lcom/twobigears/audio360exo/AudioTrackInterface;->hasPendingData()Z

    move-result v0

    if-nez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public isReady()Z
    .locals 1

    .prologue
    .line 290
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    invoke-interface {v0}, Lcom/twobigears/audio360exo/AudioTrackInterface;->hasPendingData()Z

    move-result v0

    if-nez v0, :cond_0

    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputFormat:Lcom/google/android/exoplayer2/Format;

    if-eqz v0, :cond_1

    .line 291
    invoke-virtual {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->isSourceReady()Z

    move-result v0

    if-nez v0, :cond_0

    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputBuffer:Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    if-eqz v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    .line 290
    :goto_0
    return v0

    .line 291
    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method protected onDisabled()V
    .locals 2

    .prologue
    .line 334
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputFormat:Lcom/google/android/exoplayer2/Format;

    .line 335
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrackNeedsConfigure:Z

    .line 337
    :try_start_0
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->releaseDecoder()V

    .line 338
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    invoke-interface {v0}, Lcom/twobigears/audio360exo/AudioTrackInterface;->release()V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 340
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->ensureUpdated()V

    .line 342
    return-void

    .line 340
    :catchall_0
    move-exception v0

    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->ensureUpdated()V

    throw v0
.end method

.method protected onEnabled(Z)V
    .locals 1
    .param p1, "joining"    # Z
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    .line 307
    new-instance v0, Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    invoke-direct {v0}, Lcom/google/android/exoplayer2/decoder/DecoderCounters;-><init>()V

    iput-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    .line 308
    return-void
.end method

.method protected onPositionReset(JZ)V
    .locals 3
    .param p1, "positionUs"    # J
    .param p3, "joining"    # Z
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 312
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    invoke-interface {v0}, Lcom/twobigears/audio360exo/AudioTrackInterface;->reset()V

    .line 313
    iput-wide p1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->currentPositionUs:J

    .line 314
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->allowPositionDiscontinuity:Z

    .line 315
    iput-boolean v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputStreamEnded:Z

    .line 316
    iput-boolean v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputStreamEnded:Z

    .line 317
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    if-eqz v0, :cond_0

    .line 318
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->flushDecoder()V

    .line 320
    :cond_0
    return-void
.end method

.method protected onStarted()V
    .locals 1

    .prologue
    .line 324
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    invoke-interface {v0}, Lcom/twobigears/audio360exo/AudioTrackInterface;->play()V

    .line 325
    return-void
.end method

.method protected onStopped()V
    .locals 1

    .prologue
    .line 329
    iget-object v0, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->audioTrack:Lcom/twobigears/audio360exo/AudioTrackInterface;

    invoke-interface {v0}, Lcom/twobigears/audio360exo/AudioTrackInterface;->pause()V

    .line 330
    return-void
.end method

.method public render(JJ)V
    .locals 2
    .param p1, "positionUs"    # J
    .param p3, "elapsedRealtimeUs"    # J
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/ExoPlaybackException;
        }
    .end annotation

    .prologue
    .line 128
    iget-boolean v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->outputStreamEnded:Z

    if-eqz v1, :cond_1

    .line 154
    :cond_0
    :goto_0
    return-void

    .line 133
    :cond_1
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->inputFormat:Lcom/google/android/exoplayer2/Format;

    if-nez v1, :cond_2

    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->readFormat()Z

    move-result v1

    if-eqz v1, :cond_0

    .line 139
    :cond_2
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->maybeInitDecoder()V

    .line 141
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoder:Lcom/google/android/exoplayer2/decoder/SimpleDecoder;

    if-eqz v1, :cond_0

    .line 144
    :try_start_0
    const-string v1, "drainAndFeed"

    invoke-static {v1}, Lcom/google/android/exoplayer2/util/TraceUtil;->beginSection(Ljava/lang/String;)V

    .line 145
    :cond_3
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->drainOutputBuffer()Z

    move-result v1

    if-nez v1, :cond_3

    .line 146
    :cond_4
    invoke-direct {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->feedInputBuffer()Z

    move-result v1

    if-nez v1, :cond_4

    .line 147
    invoke-static {}, Lcom/google/android/exoplayer2/util/TraceUtil;->endSection()V
    :try_end_0
    .catch Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException; {:try_start_0 .. :try_end_0} :catch_3
    .catch Lcom/google/android/exoplayer2/audio/AudioTrack$InitializationException; {:try_start_0 .. :try_end_0} :catch_1
    .catch Lcom/google/android/exoplayer2/audio/AudioTrack$WriteException; {:try_start_0 .. :try_end_0} :catch_0
    .catch Lcom/google/android/exoplayer2/audio/AudioDecoderException; {:try_start_0 .. :try_end_0} :catch_2

    .line 152
    iget-object v1, p0, Lcom/twobigears/audio360exo2/AudioRenderer;->decoderCounters:Lcom/google/android/exoplayer2/decoder/DecoderCounters;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/decoder/DecoderCounters;->ensureUpdated()V

    goto :goto_0

    .line 148
    :catch_0
    move-exception v0

    .line 150
    .local v0, "e":Ljava/lang/Exception;
    :goto_1
    invoke-virtual {p0}, Lcom/twobigears/audio360exo2/AudioRenderer;->getIndex()I

    move-result v1

    invoke-static {v0, v1}, Lcom/google/android/exoplayer2/ExoPlaybackException;->createForRenderer(Ljava/lang/Exception;I)Lcom/google/android/exoplayer2/ExoPlaybackException;

    move-result-object v1

    throw v1

    .line 148
    .end local v0    # "e":Ljava/lang/Exception;
    :catch_1
    move-exception v0

    goto :goto_1

    :catch_2
    move-exception v0

    goto :goto_1

    :catch_3
    move-exception v0

    goto :goto_1
.end method

.method public final supportsFormat(Lcom/google/android/exoplayer2/Format;)I
    .locals 4
    .param p1, "format"    # Lcom/google/android/exoplayer2/Format;

    .prologue
    .line 109
    invoke-virtual {p0, p1}, Lcom/twobigears/audio360exo2/AudioRenderer;->supportsFormatInternal(Lcom/google/android/exoplayer2/Format;)I

    move-result v0

    .line 110
    .local v0, "formatSupport":I
    if-eqz v0, :cond_0

    const/4 v2, 0x1

    if-ne v0, v2, :cond_1

    .line 114
    .end local v0    # "formatSupport":I
    :cond_0
    :goto_0
    return v0

    .line 113
    .restart local v0    # "formatSupport":I
    :cond_1
    sget v2, Lcom/google/android/exoplayer2/util/Util;->SDK_INT:I

    const/16 v3, 0x15

    if-lt v2, v3, :cond_2

    const/16 v1, 0x20

    .line 114
    .local v1, "tunnelingSupport":I
    :goto_1
    or-int/lit8 v2, v1, 0x8

    or-int/2addr v0, v2

    goto :goto_0

    .line 113
    .end local v1    # "tunnelingSupport":I
    :cond_2
    const/4 v1, 0x0

    goto :goto_1
.end method

.method protected abstract supportsFormatInternal(Lcom/google/android/exoplayer2/Format;)I
.end method
