.class public final Lcom/twobigears/audio360exo2/OpusDecoder;
.super Lcom/google/android/exoplayer2/decoder/SimpleDecoder;
.source "OpusDecoder.java"


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/android/exoplayer2/decoder/SimpleDecoder",
        "<",
        "Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;",
        "Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;",
        "Lcom/google/android/exoplayer2/audio/AudioDecoderException;",
        ">;"
    }
.end annotation


# static fields
.field private static final DEFAULT_SEEK_PRE_ROLL_SAMPLES:I = 0xf00

.field private static final MAX_OPUS_CHANNELS:I = 0xff

.field private static final SAMPLE_RATE:I = 0xbb80


# instance fields
.field private final channelCount:I

.field private final headerSeekPreRollSamples:I

.field private final headerSkipSamples:I

.field private final nativeDecoderContext:J

.field private skipSamples:I


# direct methods
.method public constructor <init>(IIILjava/util/List;)V
    .locals 16
    .param p1, "numInputBuffers"    # I
    .param p2, "numOutputBuffers"    # I
    .param p3, "initialInputBufferSize"    # I
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(III",
            "Ljava/util/List",
            "<[B>;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/twobigears/audio360exo2/OpusDecoderException;
        }
    .end annotation

    .prologue
    .line 50
    .local p4, "initializationData":Ljava/util/List;, "Ljava/util/List<[B>;"
    move/from16 v0, p1

    new-array v2, v0, [Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    move/from16 v0, p2

    new-array v3, v0, [Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    move-object/from16 v0, p0

    invoke-direct {v0, v2, v3}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;-><init>([Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;[Lcom/google/android/exoplayer2/decoder/OutputBuffer;)V

    .line 51
    sget-boolean v2, Lcom/twobigears/audio360exo/OpusJNI;->IS_AVAILABLE:Z

    if-nez v2, :cond_0

    .line 52
    new-instance v2, Lcom/twobigears/audio360exo2/OpusDecoderException;

    const-string v3, "Failed to load decoder native libraries."

    invoke-direct {v2, v3}, Lcom/twobigears/audio360exo2/OpusDecoderException;-><init>(Ljava/lang/String;)V

    throw v2

    .line 55
    :cond_0
    const/4 v2, 0x0

    move-object/from16 v0, p4

    invoke-interface {v0, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v10

    check-cast v10, [B

    .line 56
    .local v10, "headerBytes":[B
    array-length v2, v10

    const/16 v3, 0x13

    if-ge v2, v3, :cond_1

    .line 57
    new-instance v2, Lcom/twobigears/audio360exo2/OpusDecoderException;

    const-string v3, "Header size is too small."

    invoke-direct {v2, v3}, Lcom/twobigears/audio360exo2/OpusDecoderException;-><init>(Ljava/lang/String;)V

    throw v2

    .line 62
    :cond_1
    const/16 v2, 0x9

    aget-byte v2, v10, v2

    and-int/lit16 v2, v2, 0xff

    move-object/from16 v0, p0

    iput v2, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->channelCount:I

    .line 64
    const/16 v2, 0xa

    invoke-static {v10, v2}, Lcom/twobigears/audio360exo2/OpusDecoder;->readLittleEndian16([BI)I

    move-result v11

    .line 65
    .local v11, "preskip":I
    const/16 v2, 0x10

    invoke-static {v10, v2}, Lcom/twobigears/audio360exo2/OpusDecoder;->readLittleEndian16([BI)I

    move-result v6

    .line 67
    .local v6, "gain":I
    const/16 v2, 0xff

    new-array v7, v2, [B

    .line 70
    .local v7, "streamMap":[B
    const/16 v2, 0x12

    aget-byte v2, v10, v2

    if-nez v2, :cond_5

    .line 72
    move-object/from16 v0, p0

    iget v2, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->channelCount:I

    const/4 v3, 0x2

    if-le v2, v3, :cond_2

    .line 73
    new-instance v2, Lcom/twobigears/audio360exo2/OpusDecoderException;

    const-string v3, "Invalid Header, missing stream map."

    invoke-direct {v2, v3}, Lcom/twobigears/audio360exo2/OpusDecoderException;-><init>(Ljava/lang/String;)V

    throw v2

    .line 75
    :cond_2
    const/4 v4, 0x1

    .line 76
    .local v4, "numStreams":I
    move-object/from16 v0, p0

    iget v2, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->channelCount:I

    const/4 v3, 0x2

    if-ne v2, v3, :cond_4

    const/4 v5, 0x1

    .line 77
    .local v5, "numCoupled":I
    :goto_0
    const/4 v2, 0x0

    const/4 v3, 0x0

    aput-byte v3, v7, v2

    .line 78
    const/4 v2, 0x1

    const/4 v3, 0x1

    aput-byte v3, v7, v2

    .line 88
    :goto_1
    invoke-interface/range {p4 .. p4}, Ljava/util/List;->size()I

    move-result v2

    const/4 v3, 0x3

    if-ne v2, v3, :cond_8

    .line 89
    const/4 v2, 0x1

    move-object/from16 v0, p4

    invoke-interface {v0, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v2

    check-cast v2, [B

    array-length v2, v2

    const/16 v3, 0x8

    if-ne v2, v3, :cond_3

    const/4 v2, 0x2

    move-object/from16 v0, p4

    invoke-interface {v0, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v2

    check-cast v2, [B

    array-length v2, v2

    const/16 v3, 0x8

    if-eq v2, v3, :cond_7

    .line 90
    :cond_3
    new-instance v2, Lcom/twobigears/audio360exo2/OpusDecoderException;

    const-string v3, "Invalid Codec Delay or Seek Preroll"

    invoke-direct {v2, v3}, Lcom/twobigears/audio360exo2/OpusDecoderException;-><init>(Ljava/lang/String;)V

    throw v2

    .line 76
    .end local v5    # "numCoupled":I
    :cond_4
    const/4 v5, 0x0

    goto :goto_0

    .line 80
    .end local v4    # "numStreams":I
    :cond_5
    array-length v2, v10

    move-object/from16 v0, p0

    iget v3, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->channelCount:I

    add-int/lit8 v3, v3, 0x15

    if-ge v2, v3, :cond_6

    .line 81
    new-instance v2, Lcom/twobigears/audio360exo2/OpusDecoderException;

    const-string v3, "Header size is too small."

    invoke-direct {v2, v3}, Lcom/twobigears/audio360exo2/OpusDecoderException;-><init>(Ljava/lang/String;)V

    throw v2

    .line 84
    :cond_6
    const/16 v2, 0x13

    aget-byte v2, v10, v2

    and-int/lit16 v4, v2, 0xff

    .line 85
    .restart local v4    # "numStreams":I
    const/16 v2, 0x14

    aget-byte v2, v10, v2

    and-int/lit16 v5, v2, 0xff

    .line 86
    .restart local v5    # "numCoupled":I
    const/16 v2, 0x15

    const/4 v3, 0x0

    move-object/from16 v0, p0

    iget v14, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->channelCount:I

    invoke-static {v10, v2, v7, v3, v14}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    goto :goto_1

    .line 92
    :cond_7
    const/4 v2, 0x1

    .line 93
    move-object/from16 v0, p4

    invoke-interface {v0, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v2

    check-cast v2, [B

    invoke-static {v2}, Ljava/nio/ByteBuffer;->wrap([B)Ljava/nio/ByteBuffer;

    move-result-object v2

    invoke-static {}, Ljava/nio/ByteOrder;->nativeOrder()Ljava/nio/ByteOrder;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/nio/ByteBuffer;->order(Ljava/nio/ByteOrder;)Ljava/nio/ByteBuffer;

    move-result-object v2

    invoke-virtual {v2}, Ljava/nio/ByteBuffer;->getLong()J

    move-result-wide v8

    .line 94
    .local v8, "codecDelayNs":J
    const/4 v2, 0x2

    .line 95
    move-object/from16 v0, p4

    invoke-interface {v0, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v2

    check-cast v2, [B

    invoke-static {v2}, Ljava/nio/ByteBuffer;->wrap([B)Ljava/nio/ByteBuffer;

    move-result-object v2

    invoke-static {}, Ljava/nio/ByteOrder;->nativeOrder()Ljava/nio/ByteOrder;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/nio/ByteBuffer;->order(Ljava/nio/ByteOrder;)Ljava/nio/ByteBuffer;

    move-result-object v2

    invoke-virtual {v2}, Ljava/nio/ByteBuffer;->getLong()J

    move-result-wide v12

    .line 96
    .local v12, "seekPreRollNs":J
    invoke-static {v8, v9}, Lcom/twobigears/audio360exo2/OpusDecoder;->nsToSamples(J)I

    move-result v2

    move-object/from16 v0, p0

    iput v2, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->headerSkipSamples:I

    .line 97
    invoke-static {v12, v13}, Lcom/twobigears/audio360exo2/OpusDecoder;->nsToSamples(J)I

    move-result v2

    move-object/from16 v0, p0

    iput v2, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->headerSeekPreRollSamples:I

    .line 102
    .end local v8    # "codecDelayNs":J
    .end local v12    # "seekPreRollNs":J
    :goto_2
    const v2, 0xbb80

    move-object/from16 v0, p0

    iget v3, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->channelCount:I

    invoke-static/range {v2 .. v7}, Lcom/twobigears/audio360exo/OpusJNI;->opusInit(IIIII[B)J

    move-result-wide v2

    move-object/from16 v0, p0

    iput-wide v2, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->nativeDecoderContext:J

    .line 104
    move-object/from16 v0, p0

    iget-wide v2, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->nativeDecoderContext:J

    const-wide/16 v14, 0x0

    cmp-long v2, v2, v14

    if-nez v2, :cond_9

    .line 105
    new-instance v2, Lcom/twobigears/audio360exo2/OpusDecoderException;

    const-string v3, "Failed to initialize decoder"

    invoke-direct {v2, v3}, Lcom/twobigears/audio360exo2/OpusDecoderException;-><init>(Ljava/lang/String;)V

    throw v2

    .line 99
    :cond_8
    move-object/from16 v0, p0

    iput v11, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->headerSkipSamples:I

    .line 100
    const/16 v2, 0xf00

    move-object/from16 v0, p0

    iput v2, v0, Lcom/twobigears/audio360exo2/OpusDecoder;->headerSeekPreRollSamples:I

    goto :goto_2

    .line 107
    :cond_9
    move-object/from16 v0, p0

    move/from16 v1, p3

    invoke-virtual {v0, v1}, Lcom/twobigears/audio360exo2/OpusDecoder;->setInitialInputBufferSize(I)V

    .line 108
    return-void
.end method

.method private static nsToSamples(J)I
    .locals 4
    .param p0, "ns"    # J

    .prologue
    .line 167
    const-wide/32 v0, 0xbb80

    mul-long/2addr v0, p0

    const-wide/32 v2, 0x3b9aca00

    div-long/2addr v0, v2

    long-to-int v0, v0

    return v0
.end method

.method private static readLittleEndian16([BI)I
    .locals 2
    .param p0, "input"    # [B
    .param p1, "offset"    # I

    .prologue
    .line 171
    aget-byte v1, p0, p1

    and-int/lit16 v0, v1, 0xff

    .line 172
    .local v0, "value":I
    add-int/lit8 v1, p1, 0x1

    aget-byte v1, p0, v1

    and-int/lit16 v1, v1, 0xff

    shl-int/lit8 v1, v1, 0x8

    or-int/2addr v0, v1

    .line 173
    return v0
.end method


# virtual methods
.method public createInputBuffer()Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;
    .locals 2

    .prologue
    .line 117
    new-instance v0, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;

    const/4 v1, 0x2

    invoke-direct {v0, v1}, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;-><init>(I)V

    return-object v0
.end method

.method public bridge synthetic createOutputBuffer()Lcom/google/android/exoplayer2/decoder/OutputBuffer;
    .locals 1

    .prologue
    .line 23
    invoke-virtual {p0}, Lcom/twobigears/audio360exo2/OpusDecoder;->createOutputBuffer()Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    move-result-object v0

    return-object v0
.end method

.method public createOutputBuffer()Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;
    .locals 1

    .prologue
    .line 122
    new-instance v0, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    invoke-direct {v0, p0}, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;-><init>(Lcom/google/android/exoplayer2/decoder/SimpleDecoder;)V

    return-object v0
.end method

.method public decode(Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;Z)Lcom/twobigears/audio360exo2/OpusDecoderException;
    .locals 13
    .param p1, "inputBuffer"    # Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;
    .param p2, "outputBuffer"    # Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;
    .param p3, "reset"    # Z

    .prologue
    .line 128
    if-eqz p3, :cond_0

    .line 129
    iget-wide v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->nativeDecoderContext:J

    invoke-static {v0, v1}, Lcom/twobigears/audio360exo/OpusJNI;->opusReset(J)V

    .line 132
    iget-wide v0, p1, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->timeUs:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-nez v0, :cond_1

    iget v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->headerSkipSamples:I

    :goto_0
    iput v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->skipSamples:I

    .line 134
    :cond_0
    iget-object v4, p1, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->data:Ljava/nio/ByteBuffer;

    .line 135
    .local v4, "inputData":Ljava/nio/ByteBuffer;
    iget-wide v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->nativeDecoderContext:J

    iget-wide v2, p1, Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;->timeUs:J

    .line 136
    invoke-virtual {v4}, Ljava/nio/ByteBuffer;->limit()I

    move-result v5

    const v7, 0xbb80

    iget v8, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->channelCount:I

    move-object v6, p2

    .line 135
    invoke-static/range {v0 .. v8}, Lcom/twobigears/audio360exo/OpusJNI;->opusDecode(JJLjava/nio/ByteBuffer;ILjava/lang/Object;II)I

    move-result v11

    .line 138
    .local v11, "result":I
    if-gez v11, :cond_2

    .line 139
    new-instance v0, Lcom/twobigears/audio360exo2/OpusDecoderException;

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Decode error: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, v11}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Lcom/twobigears/audio360exo2/OpusDecoderException;-><init>(Ljava/lang/String;)V

    .line 157
    :goto_1
    return-object v0

    .line 132
    .end local v4    # "inputData":Ljava/nio/ByteBuffer;
    .end local v11    # "result":I
    :cond_1
    iget v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->headerSeekPreRollSamples:I

    goto :goto_0

    .line 142
    .restart local v4    # "inputData":Ljava/nio/ByteBuffer;
    .restart local v11    # "result":I
    :cond_2
    iget-object v10, p2, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->data:Ljava/nio/ByteBuffer;

    .line 143
    .local v10, "outputData":Ljava/nio/ByteBuffer;
    const/4 v0, 0x0

    invoke-virtual {v10, v0}, Ljava/nio/ByteBuffer;->position(I)Ljava/nio/Buffer;

    .line 144
    invoke-virtual {v10, v11}, Ljava/nio/ByteBuffer;->limit(I)Ljava/nio/Buffer;

    .line 145
    iget v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->skipSamples:I

    if-lez v0, :cond_3

    .line 146
    iget v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->channelCount:I

    mul-int/lit8 v9, v0, 0x2

    .line 147
    .local v9, "bytesPerSample":I
    iget v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->skipSamples:I

    mul-int v12, v0, v9

    .line 148
    .local v12, "skipBytes":I
    if-gt v11, v12, :cond_4

    .line 149
    iget v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->skipSamples:I

    div-int v1, v11, v9

    sub-int/2addr v0, v1

    iput v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->skipSamples:I

    .line 150
    const/high16 v0, -0x80000000

    invoke-virtual {p2, v0}, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;->addFlag(I)V

    .line 151
    invoke-virtual {v10, v11}, Ljava/nio/ByteBuffer;->position(I)Ljava/nio/Buffer;

    .line 157
    .end local v9    # "bytesPerSample":I
    .end local v12    # "skipBytes":I
    :cond_3
    :goto_2
    const/4 v0, 0x0

    goto :goto_1

    .line 153
    .restart local v9    # "bytesPerSample":I
    .restart local v12    # "skipBytes":I
    :cond_4
    const/4 v0, 0x0

    iput v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->skipSamples:I

    .line 154
    invoke-virtual {v10, v12}, Ljava/nio/ByteBuffer;->position(I)Ljava/nio/Buffer;

    goto :goto_2
.end method

.method public bridge synthetic decode(Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;Lcom/google/android/exoplayer2/decoder/OutputBuffer;Z)Ljava/lang/Exception;
    .locals 1

    .prologue
    .line 23
    check-cast p2, Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;

    invoke-virtual {p0, p1, p2, p3}, Lcom/twobigears/audio360exo2/OpusDecoder;->decode(Lcom/google/android/exoplayer2/decoder/DecoderInputBuffer;Lcom/google/android/exoplayer2/decoder/SimpleOutputBuffer;Z)Lcom/twobigears/audio360exo2/OpusDecoderException;

    move-result-object v0

    return-object v0
.end method

.method public getName()Ljava/lang/String;
    .locals 1

    .prologue
    .line 112
    const-string v0, "libopus"

    return-object v0
.end method

.method public release()V
    .locals 2

    .prologue
    .line 162
    invoke-super {p0}, Lcom/google/android/exoplayer2/decoder/SimpleDecoder;->release()V

    .line 163
    iget-wide v0, p0, Lcom/twobigears/audio360exo2/OpusDecoder;->nativeDecoderContext:J

    invoke-static {v0, v1}, Lcom/twobigears/audio360exo/OpusJNI;->opusClose(J)V

    .line 164
    return-void
.end method
