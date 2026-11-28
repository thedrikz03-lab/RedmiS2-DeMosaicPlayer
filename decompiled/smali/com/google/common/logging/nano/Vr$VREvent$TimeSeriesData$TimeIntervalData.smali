.class public final Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "TimeIntervalData"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;


# instance fields
.field public batteryLevel:Ljava/lang/Integer;

.field public batteryLevelDelta:Ljava/lang/Integer;

.field public batteryTemperature:[F

.field public cpuTemperature:[F

.field public edsThreadFrameDropCount:Ljava/lang/Integer;

.field public gpuTemperature:[F

.field public intervalStartTimeSeconds:Ljava/lang/Integer;

.field public skinTemperature:Ljava/lang/Float;

.field public thermalWarningsShown:Ljava/lang/Integer;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 7
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 8
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->clear()Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

    .line 9
    return-void
.end method

.method public static emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;
    .locals 2

    .prologue
    .line 1
    sget-object v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->_emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

    if-nez v0, :cond_1

    .line 2
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 3
    :try_start_0
    sget-object v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->_emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

    if-nez v0, :cond_0

    .line 4
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

    sput-object v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->_emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

    .line 5
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 6
    :cond_1
    sget-object v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->_emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

    return-object v0

    .line 5
    :catchall_0
    move-exception v0

    :try_start_1
    monitor-exit v1
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v0
.end method


# virtual methods
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 10
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->intervalStartTimeSeconds:Ljava/lang/Integer;

    .line 11
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->skinTemperature:Ljava/lang/Float;

    .line 12
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->edsThreadFrameDropCount:Ljava/lang/Integer;

    .line 13
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevel:Ljava/lang/Integer;

    .line 14
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevelDelta:Ljava/lang/Integer;

    .line 15
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->thermalWarningsShown:Ljava/lang/Integer;

    .line 16
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    .line 17
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    .line 18
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    .line 19
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 20
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cachedSize:I

    .line 21
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;
    .locals 2

    .prologue
    .line 22
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 26
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_0

    .line 27
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    .line 28
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_1

    .line 29
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    .line 30
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    if-eqz v1, :cond_2

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_2

    .line 31
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    .line 32
    :cond_2
    return-object v0

    .line 24
    :catch_0
    move-exception v0

    .line 25
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1
.end method

.method public final bridge synthetic clone()Lcom/google/protobuf/nano/ExtendableMessageNano;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/CloneNotSupportedException;
        }
    .end annotation

    .prologue
    .line 186
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->clone()Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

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
    .line 187
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->clone()Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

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
    .line 189
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->clone()Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 3

    .prologue
    .line 59
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 60
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->intervalStartTimeSeconds:Ljava/lang/Integer;

    if-eqz v1, :cond_0

    .line 61
    const/4 v1, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->intervalStartTimeSeconds:Ljava/lang/Integer;

    .line 62
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 63
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->skinTemperature:Ljava/lang/Float;

    if-eqz v1, :cond_1

    .line 64
    const/4 v1, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->skinTemperature:Ljava/lang/Float;

    .line 65
    invoke-virtual {v2}, Ljava/lang/Float;->floatValue()F

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeFloatSize(IF)I

    move-result v1

    add-int/2addr v0, v1

    .line 66
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->edsThreadFrameDropCount:Ljava/lang/Integer;

    if-eqz v1, :cond_2

    .line 67
    const/4 v1, 0x3

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->edsThreadFrameDropCount:Ljava/lang/Integer;

    .line 68
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 69
    :cond_2
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevel:Ljava/lang/Integer;

    if-eqz v1, :cond_3

    .line 70
    const/4 v1, 0x4

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevel:Ljava/lang/Integer;

    .line 71
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 72
    :cond_3
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevelDelta:Ljava/lang/Integer;

    if-eqz v1, :cond_4

    .line 73
    const/4 v1, 0x5

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevelDelta:Ljava/lang/Integer;

    .line 74
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 75
    :cond_4
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->thermalWarningsShown:Ljava/lang/Integer;

    if-eqz v1, :cond_5

    .line 76
    const/4 v1, 0x6

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->thermalWarningsShown:Ljava/lang/Integer;

    .line 77
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 78
    :cond_5
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    if-eqz v1, :cond_6

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_6

    .line 79
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 80
    add-int/2addr v0, v1

    .line 81
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x1

    add-int/2addr v0, v1

    .line 82
    :cond_6
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    if-eqz v1, :cond_7

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_7

    .line 83
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 84
    add-int/2addr v0, v1

    .line 85
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x1

    add-int/2addr v0, v1

    .line 86
    :cond_7
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    if-eqz v1, :cond_8

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_8

    .line 87
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 88
    add-int/2addr v0, v1

    .line 89
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x1

    add-int/2addr v0, v1

    .line 90
    :cond_8
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;
    .locals 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 91
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 92
    sparse-switch v0, :sswitch_data_0

    .line 94
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 95
    :sswitch_0
    return-object p0

    .line 96
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->intervalStartTimeSeconds:Ljava/lang/Integer;

    goto :goto_0

    .line 98
    :sswitch_2
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v0

    invoke-static {v0}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->skinTemperature:Ljava/lang/Float;

    goto :goto_0

    .line 100
    :sswitch_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->edsThreadFrameDropCount:Ljava/lang/Integer;

    goto :goto_0

    .line 102
    :sswitch_4
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevel:Ljava/lang/Integer;

    goto :goto_0

    .line 104
    :sswitch_5
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevelDelta:Ljava/lang/Integer;

    goto :goto_0

    .line 106
    :sswitch_6
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->thermalWarningsShown:Ljava/lang/Integer;

    goto :goto_0

    .line 108
    :sswitch_7
    const/16 v0, 0x3d

    .line 109
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 110
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    if-nez v0, :cond_2

    move v0, v1

    .line 111
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 112
    if-eqz v0, :cond_1

    .line 113
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 114
    :cond_1
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_3

    .line 115
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 116
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 117
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 110
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    array-length v0, v0

    goto :goto_1

    .line 118
    :cond_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 119
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    goto/16 :goto_0

    .line 121
    :sswitch_8
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 122
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 123
    div-int/lit8 v3, v0, 0x4

    .line 124
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    if-nez v0, :cond_5

    move v0, v1

    .line 125
    :goto_3
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 126
    if-eqz v0, :cond_4

    .line 127
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 128
    :cond_4
    :goto_4
    array-length v4, v3

    if-ge v0, v4, :cond_6

    .line 129
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 130
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 124
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    array-length v0, v0

    goto :goto_3

    .line 131
    :cond_6
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    .line 132
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 134
    :sswitch_9
    const/16 v0, 0x45

    .line 135
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 136
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    if-nez v0, :cond_8

    move v0, v1

    .line 137
    :goto_5
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 138
    if-eqz v0, :cond_7

    .line 139
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 140
    :cond_7
    :goto_6
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_9

    .line 141
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 142
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 143
    add-int/lit8 v0, v0, 0x1

    goto :goto_6

    .line 136
    :cond_8
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    array-length v0, v0

    goto :goto_5

    .line 144
    :cond_9
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 145
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    goto/16 :goto_0

    .line 147
    :sswitch_a
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 148
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 149
    div-int/lit8 v3, v0, 0x4

    .line 150
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    if-nez v0, :cond_b

    move v0, v1

    .line 151
    :goto_7
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 152
    if-eqz v0, :cond_a

    .line 153
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 154
    :cond_a
    :goto_8
    array-length v4, v3

    if-ge v0, v4, :cond_c

    .line 155
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 156
    add-int/lit8 v0, v0, 0x1

    goto :goto_8

    .line 150
    :cond_b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    array-length v0, v0

    goto :goto_7

    .line 157
    :cond_c
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    .line 158
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 160
    :sswitch_b
    const/16 v0, 0x4d

    .line 161
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 162
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    if-nez v0, :cond_e

    move v0, v1

    .line 163
    :goto_9
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 164
    if-eqz v0, :cond_d

    .line 165
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 166
    :cond_d
    :goto_a
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_f

    .line 167
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 168
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 169
    add-int/lit8 v0, v0, 0x1

    goto :goto_a

    .line 162
    :cond_e
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    array-length v0, v0

    goto :goto_9

    .line 170
    :cond_f
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 171
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    goto/16 :goto_0

    .line 173
    :sswitch_c
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 174
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 175
    div-int/lit8 v3, v0, 0x4

    .line 176
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    if-nez v0, :cond_11

    move v0, v1

    .line 177
    :goto_b
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 178
    if-eqz v0, :cond_10

    .line 179
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 180
    :cond_10
    :goto_c
    array-length v4, v3

    if-ge v0, v4, :cond_12

    .line 181
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 182
    add-int/lit8 v0, v0, 0x1

    goto :goto_c

    .line 176
    :cond_11
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    array-length v0, v0

    goto :goto_b

    .line 183
    :cond_12
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    .line 184
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 92
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x15 -> :sswitch_2
        0x18 -> :sswitch_3
        0x20 -> :sswitch_4
        0x28 -> :sswitch_5
        0x30 -> :sswitch_6
        0x3a -> :sswitch_8
        0x3d -> :sswitch_7
        0x42 -> :sswitch_a
        0x45 -> :sswitch_9
        0x4a -> :sswitch_c
        0x4d -> :sswitch_b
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
    .line 188
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;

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

    .line 33
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->intervalStartTimeSeconds:Ljava/lang/Integer;

    if-eqz v0, :cond_0

    .line 34
    const/4 v0, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->intervalStartTimeSeconds:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 35
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->skinTemperature:Ljava/lang/Float;

    if-eqz v0, :cond_1

    .line 36
    const/4 v0, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->skinTemperature:Ljava/lang/Float;

    invoke-virtual {v2}, Ljava/lang/Float;->floatValue()F

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 37
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->edsThreadFrameDropCount:Ljava/lang/Integer;

    if-eqz v0, :cond_2

    .line 38
    const/4 v0, 0x3

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->edsThreadFrameDropCount:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 39
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevel:Ljava/lang/Integer;

    if-eqz v0, :cond_3

    .line 40
    const/4 v0, 0x4

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevel:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 41
    :cond_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevelDelta:Ljava/lang/Integer;

    if-eqz v0, :cond_4

    .line 42
    const/4 v0, 0x5

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryLevelDelta:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 43
    :cond_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->thermalWarningsShown:Ljava/lang/Integer;

    if-eqz v0, :cond_5

    .line 44
    const/4 v0, 0x6

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->thermalWarningsShown:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 45
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    if-eqz v0, :cond_6

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_6

    move v0, v1

    .line 46
    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    array-length v2, v2

    if-ge v0, v2, :cond_6

    .line 47
    const/4 v2, 0x7

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->cpuTemperature:[F

    aget v3, v3, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 48
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 49
    :cond_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    if-eqz v0, :cond_7

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_7

    move v0, v1

    .line 50
    :goto_1
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    array-length v2, v2

    if-ge v0, v2, :cond_7

    .line 51
    const/16 v2, 0x8

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->gpuTemperature:[F

    aget v3, v3, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 52
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 53
    :cond_7
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    if-eqz v0, :cond_8

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_8

    .line 54
    :goto_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    array-length v0, v0

    if-ge v1, v0, :cond_8

    .line 55
    const/16 v0, 0x9

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData$TimeIntervalData;->batteryTemperature:[F

    aget v2, v2, v1

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 56
    add-int/lit8 v1, v1, 0x1

    goto :goto_2

    .line 57
    :cond_8
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 58
    return-void
.end method
