.class public final Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/common/logging/nano/Vr$VREvent;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "AudioStats"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# instance fields
.field public cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public framesPerBuffer:Ljava/lang/Integer;

.field public numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public renderingMode:Ljava/lang/Integer;
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/common/logging/nano/Vr$VREvent$AudioStats$RenderingMode;
    .end annotation
.end field

.field public renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public sampleRate:Ljava/lang/Integer;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 4
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 5
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->clear()Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    .line 6
    return-void
.end method

.method public static checkRenderingModeOrThrow(I)I
    .locals 3
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/common/logging/nano/Vr$VREvent$AudioStats$RenderingMode;
    .end annotation

    .prologue
    .line 1
    packed-switch p0, :pswitch_data_0

    .line 3
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const/16 v1, 0x2d

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v1}, Ljava/lang/StringBuilder;-><init>(I)V

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, " is not a valid enum RenderingMode"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 2
    :pswitch_0
    return p0

    .line 1
    nop

    :pswitch_data_0
    .packed-switch 0x0
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_0
    .end packed-switch
.end method


# virtual methods
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 7
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingMode:Ljava/lang/Integer;

    .line 8
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->sampleRate:Ljava/lang/Integer;

    .line 9
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->framesPerBuffer:Ljava/lang/Integer;

    .line 10
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 11
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 12
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 13
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 14
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 15
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cachedSize:I

    .line 16
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;
    .locals 5

    .prologue
    const/4 v2, 0x0

    .line 17
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 21
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_1

    .line 22
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 23
    :goto_0
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_1

    .line 24
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_0

    .line 25
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 26
    :cond_0
    add-int/lit8 v1, v1, 0x1

    goto :goto_0

    .line 19
    :catch_0
    move-exception v0

    .line 20
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1

    .line 27
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_3

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_3

    .line 28
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 29
    :goto_1
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_3

    .line 30
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_2

    .line 31
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 32
    :cond_2
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 33
    :cond_3
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_5

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_5

    .line 34
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 35
    :goto_2
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_5

    .line 36
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_4

    .line 37
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 38
    :cond_4
    add-int/lit8 v1, v1, 0x1

    goto :goto_2

    .line 39
    :cond_5
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_7

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_7

    .line 40
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 41
    :goto_3
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-ge v2, v1, :cond_7

    .line 42
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v1, v1, v2

    if-eqz v1, :cond_6

    .line 43
    iget-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v2

    invoke-virtual {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v3

    aput-object v3, v1, v2

    .line 44
    :cond_6
    add-int/lit8 v2, v2, 0x1

    goto :goto_3

    .line 45
    :cond_7
    return-object v0
.end method

.method public final bridge synthetic clone()Lcom/google/protobuf/nano/ExtendableMessageNano;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/CloneNotSupportedException;
        }
    .end annotation

    .prologue
    .line 193
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    move-result-object v0

    return-object v0
.end method

.method public final bridge synthetic clone()Lcom/google/protobuf/nano/MessageNano;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/CloneNotSupportedException;
        }
    .end annotation

    .prologue
    .line 194
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    move-result-object v0

    return-object v0
.end method

.method public final bridge synthetic clone()Ljava/lang/Object;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/CloneNotSupportedException;
        }
    .end annotation

    .prologue
    .line 196
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 5

    .prologue
    const/4 v1, 0x0

    .line 78
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 79
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingMode:Ljava/lang/Integer;

    if-eqz v2, :cond_0

    .line 80
    const/4 v2, 0x1

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingMode:Ljava/lang/Integer;

    .line 81
    invoke-virtual {v3}, Ljava/lang/Integer;->intValue()I

    move-result v3

    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v2

    add-int/2addr v0, v2

    .line 82
    :cond_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->sampleRate:Ljava/lang/Integer;

    if-eqz v2, :cond_1

    .line 83
    const/4 v2, 0x2

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->sampleRate:Ljava/lang/Integer;

    .line 84
    invoke-virtual {v3}, Ljava/lang/Integer;->intValue()I

    move-result v3

    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v2

    add-int/2addr v0, v2

    .line 85
    :cond_1
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->framesPerBuffer:Ljava/lang/Integer;

    if-eqz v2, :cond_2

    .line 86
    const/4 v2, 0x3

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->framesPerBuffer:Ljava/lang/Integer;

    .line 87
    invoke-virtual {v3}, Ljava/lang/Integer;->intValue()I

    move-result v3

    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v2

    add-int/2addr v0, v2

    .line 88
    :cond_2
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_5

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_5

    move v2, v0

    move v0, v1

    .line 89
    :goto_0
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_4

    .line 90
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 91
    if-eqz v3, :cond_3

    .line 92
    const/4 v4, 0x4

    .line 93
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 94
    :cond_3
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    :cond_4
    move v0, v2

    .line 95
    :cond_5
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_8

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_8

    move v2, v0

    move v0, v1

    .line 96
    :goto_1
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_7

    .line 97
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 98
    if-eqz v3, :cond_6

    .line 99
    const/4 v4, 0x5

    .line 100
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 101
    :cond_6
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    :cond_7
    move v0, v2

    .line 102
    :cond_8
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_b

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_b

    move v2, v0

    move v0, v1

    .line 103
    :goto_2
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_a

    .line 104
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 105
    if-eqz v3, :cond_9

    .line 106
    const/4 v4, 0x6

    .line 107
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 108
    :cond_9
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    :cond_a
    move v0, v2

    .line 109
    :cond_b
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_d

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_d

    .line 110
    :goto_3
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v1, v2, :cond_d

    .line 111
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v1

    .line 112
    if-eqz v2, :cond_c

    .line 113
    const/4 v3, 0x7

    .line 114
    invoke-static {v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v2

    add-int/2addr v0, v2

    .line 115
    :cond_c
    add-int/lit8 v1, v1, 0x1

    goto :goto_3

    .line 116
    :cond_d
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 117
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 118
    sparse-switch v0, :sswitch_data_0

    .line 120
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 121
    :sswitch_0
    return-object p0

    .line 122
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->getPosition()I

    move-result v2

    .line 123
    :try_start_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v3

    invoke-static {v3}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->checkRenderingModeOrThrow(I)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingMode:Ljava/lang/Integer;
    :try_end_0
    .catch Ljava/lang/IllegalArgumentException; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_0

    .line 126
    :catch_0
    move-exception v3

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->rewindToPosition(I)V

    .line 127
    invoke-virtual {p0, p1, v0}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    goto :goto_0

    .line 129
    :sswitch_2
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->sampleRate:Ljava/lang/Integer;

    goto :goto_0

    .line 131
    :sswitch_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->framesPerBuffer:Ljava/lang/Integer;

    goto :goto_0

    .line 133
    :sswitch_4
    const/16 v0, 0x22

    .line 134
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 135
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_2

    move v0, v1

    .line 136
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 137
    if-eqz v0, :cond_1

    .line 138
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 139
    :cond_1
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_3

    .line 140
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 141
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 142
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 143
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 135
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_1

    .line 144
    :cond_3
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 145
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 146
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto :goto_0

    .line 148
    :sswitch_5
    const/16 v0, 0x2a

    .line 149
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 150
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_5

    move v0, v1

    .line 151
    :goto_3
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 152
    if-eqz v0, :cond_4

    .line 153
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 154
    :cond_4
    :goto_4
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_6

    .line 155
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 156
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 157
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 158
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 150
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_3

    .line 159
    :cond_6
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 160
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 161
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 163
    :sswitch_6
    const/16 v0, 0x32

    .line 164
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 165
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_8

    move v0, v1

    .line 166
    :goto_5
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 167
    if-eqz v0, :cond_7

    .line 168
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 169
    :cond_7
    :goto_6
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_9

    .line 170
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 171
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 172
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 173
    add-int/lit8 v0, v0, 0x1

    goto :goto_6

    .line 165
    :cond_8
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_5

    .line 174
    :cond_9
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 175
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 176
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 178
    :sswitch_7
    const/16 v0, 0x3a

    .line 179
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 180
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_b

    move v0, v1

    .line 181
    :goto_7
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 182
    if-eqz v0, :cond_a

    .line 183
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 184
    :cond_a
    :goto_8
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_c

    .line 185
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 186
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 187
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 188
    add-int/lit8 v0, v0, 0x1

    goto :goto_8

    .line 180
    :cond_b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_7

    .line 189
    :cond_c
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 190
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 191
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 118
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x10 -> :sswitch_2
        0x18 -> :sswitch_3
        0x22 -> :sswitch_4
        0x2a -> :sswitch_5
        0x32 -> :sswitch_6
        0x3a -> :sswitch_7
    .end sparse-switch
.end method

.method public final bridge synthetic mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/protobuf/nano/MessageNano;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 195
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    move-result-object v0

    return-object v0
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 46
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingMode:Ljava/lang/Integer;

    if-eqz v0, :cond_0

    .line 47
    const/4 v0, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingMode:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 48
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->sampleRate:Ljava/lang/Integer;

    if-eqz v0, :cond_1

    .line 49
    const/4 v0, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->sampleRate:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 50
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->framesPerBuffer:Ljava/lang/Integer;

    if-eqz v0, :cond_2

    .line 51
    const/4 v0, 0x3

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->framesPerBuffer:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 52
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_4

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_4

    move v0, v1

    .line 53
    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_4

    .line 54
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->renderingTimePerBufferMilliseconds:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 55
    if-eqz v2, :cond_3

    .line 56
    const/4 v3, 0x4

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 57
    :cond_3
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 58
    :cond_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_6

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_6

    move v0, v1

    .line 59
    :goto_1
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_6

    .line 60
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundObjects:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 61
    if-eqz v2, :cond_5

    .line 62
    const/4 v3, 0x5

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 63
    :cond_5
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 64
    :cond_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_8

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_8

    move v0, v1

    .line 65
    :goto_2
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_8

    .line 66
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->numberOfSimultaneousSoundFields:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 67
    if-eqz v2, :cond_7

    .line 68
    const/4 v3, 0x6

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 69
    :cond_7
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 70
    :cond_8
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_a

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_a

    .line 71
    :goto_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-ge v1, v0, :cond_a

    .line 72
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->cpuMeasurementsPercent:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v0, v0, v1

    .line 73
    if-eqz v0, :cond_9

    .line 74
    const/4 v2, 0x7

    invoke-virtual {p1, v2, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 75
    :cond_9
    add-int/lit8 v1, v1, 0x1

    goto :goto_3

    .line 76
    :cond_a
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 77
    return-void
.end method
