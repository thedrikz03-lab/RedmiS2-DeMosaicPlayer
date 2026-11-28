.class public final Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/sdk/proto/nano/Session;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "TrackerState"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/vr/sdk/proto/nano/Session$TrackerState;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$TrackerState;


# instance fields
.field private bitField0_:I

.field public gyroscopeBias:[D

.field public lastGyroscopeSample:[D

.field private lastGyroscopeTimestamp_:D

.field public lensOffset:[F

.field private magCalibrationTimeSinceEpochSeconds_:J

.field private magneticFieldStrength_:D

.field public magnetometerBias:[D

.field public q:[D

.field public rightLensOffset:[F

.field private timeSinceEpochSeconds_:J

.field private trackingInVrcore_:Z


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 47
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 48
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->clear()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    .line 49
    return-void
.end method

.method public static emptyArray()[Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 2

    .prologue
    .line 1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    if-nez v0, :cond_1

    .line 2
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 3
    :try_start_0
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    if-nez v0, :cond_0

    .line 4
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    sput-object v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    .line 5
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 6
    :cond_1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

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

.method public static parseFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 366
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;-><init>()V

    invoke-virtual {v0, p0}, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    move-result-object v0

    return-object v0
.end method

.method public static parseFrom([B)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException;
        }
    .end annotation

    .prologue
    .line 365
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;-><init>()V

    invoke-static {v0, p0}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    return-object v0
.end method


# virtual methods
.method public final clear()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 6

    .prologue
    const-wide/16 v4, 0x0

    const/4 v1, 0x0

    const-wide/16 v2, 0x0

    .line 50
    iput v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 51
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_DOUBLE_ARRAY:[D

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    .line 52
    iput-wide v4, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->timeSinceEpochSeconds_:J

    .line 53
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_DOUBLE_ARRAY:[D

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    .line 54
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    .line 55
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_DOUBLE_ARRAY:[D

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    .line 56
    iput-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeTimestamp_:D

    .line 57
    iput-boolean v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->trackingInVrcore_:Z

    .line 58
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_DOUBLE_ARRAY:[D

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    .line 59
    iput-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magneticFieldStrength_:D

    .line 60
    iput-wide v4, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magCalibrationTimeSinceEpochSeconds_:J

    .line 61
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    .line 62
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 63
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->cachedSize:I

    .line 64
    return-object p0
.end method

.method public final clearLastGyroscopeTimestamp()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 2

    .prologue
    .line 17
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeTimestamp_:D

    .line 18
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, -0x3

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 19
    return-object p0
.end method

.method public final clearMagCalibrationTimeSinceEpochSeconds()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 2

    .prologue
    .line 41
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magCalibrationTimeSinceEpochSeconds_:J

    .line 42
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, -0x11

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 43
    return-object p0
.end method

.method public final clearMagneticFieldStrength()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 2

    .prologue
    .line 33
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magneticFieldStrength_:D

    .line 34
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, -0x9

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 35
    return-object p0
.end method

.method public final clearTimeSinceEpochSeconds()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 2

    .prologue
    .line 9
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->timeSinceEpochSeconds_:J

    .line 10
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, -0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 11
    return-object p0
.end method

.method public final clearTrackingInVrcore()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 1

    .prologue
    .line 25
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->trackingInVrcore_:Z

    .line 26
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, -0x5

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 27
    return-object p0
.end method

.method public final bridge synthetic clone()Lcom/google/protobuf/nano/ExtendableMessageNano;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/CloneNotSupportedException;
        }
    .end annotation

    .prologue
    .line 367
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->clone()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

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
    .line 368
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->clone()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    move-result-object v0

    return-object v0
.end method

.method public final clone()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 2

    .prologue
    .line 65
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 69
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    array-length v1, v1

    if-lez v1, :cond_0

    .line 70
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    invoke-virtual {v1}, [D->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [D

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    .line 71
    :cond_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    array-length v1, v1

    if-lez v1, :cond_1

    .line 72
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    invoke-virtual {v1}, [D->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [D

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    .line 73
    :cond_1
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    if-eqz v1, :cond_2

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    array-length v1, v1

    if-lez v1, :cond_2

    .line 74
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    .line 75
    :cond_2
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    if-eqz v1, :cond_3

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    array-length v1, v1

    if-lez v1, :cond_3

    .line 76
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    invoke-virtual {v1}, [D->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [D

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    .line 77
    :cond_3
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    if-eqz v1, :cond_4

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    array-length v1, v1

    if-lez v1, :cond_4

    .line 78
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    invoke-virtual {v1}, [D->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [D

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    .line 79
    :cond_4
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    if-eqz v1, :cond_5

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    array-length v1, v1

    if-lez v1, :cond_5

    .line 80
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    .line 81
    :cond_5
    return-object v0

    .line 67
    :catch_0
    move-exception v0

    .line 68
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1
.end method

.method public final bridge synthetic clone()Ljava/lang/Object;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/CloneNotSupportedException;
        }
    .end annotation

    .prologue
    .line 370
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->clone()Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 4

    .prologue
    .line 136
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 137
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    array-length v1, v1

    if-lez v1, :cond_0

    .line 138
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x8

    .line 139
    add-int/2addr v0, v1

    .line 140
    add-int/lit8 v0, v0, 0x1

    .line 142
    invoke-static {v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeRawVarint32Size(I)I

    move-result v1

    add-int/2addr v0, v1

    .line 143
    :cond_0
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v1, v1, 0x1

    if-eqz v1, :cond_1

    .line 144
    const/4 v1, 0x2

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->timeSinceEpochSeconds_:J

    .line 145
    invoke-static {v1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt64Size(IJ)I

    move-result v1

    add-int/2addr v0, v1

    .line 146
    :cond_1
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    if-eqz v1, :cond_2

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    array-length v1, v1

    if-lez v1, :cond_2

    .line 147
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x8

    .line 148
    add-int/2addr v0, v1

    .line 149
    add-int/lit8 v0, v0, 0x1

    .line 151
    invoke-static {v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeRawVarint32Size(I)I

    move-result v1

    add-int/2addr v0, v1

    .line 152
    :cond_2
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    if-eqz v1, :cond_3

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    array-length v1, v1

    if-lez v1, :cond_3

    .line 153
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 154
    add-int/2addr v0, v1

    .line 155
    add-int/lit8 v0, v0, 0x1

    .line 157
    invoke-static {v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeRawVarint32Size(I)I

    move-result v1

    add-int/2addr v0, v1

    .line 158
    :cond_3
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    if-eqz v1, :cond_4

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    array-length v1, v1

    if-lez v1, :cond_4

    .line 159
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x8

    .line 160
    add-int/2addr v0, v1

    .line 161
    add-int/lit8 v0, v0, 0x1

    .line 163
    invoke-static {v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeRawVarint32Size(I)I

    move-result v1

    add-int/2addr v0, v1

    .line 164
    :cond_4
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v1, v1, 0x2

    if-eqz v1, :cond_5

    .line 165
    const/4 v1, 0x6

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeTimestamp_:D

    .line 166
    invoke-static {v1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeDoubleSize(ID)I

    move-result v1

    add-int/2addr v0, v1

    .line 167
    :cond_5
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v1, v1, 0x4

    if-eqz v1, :cond_6

    .line 168
    const/4 v1, 0x7

    iget-boolean v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->trackingInVrcore_:Z

    .line 169
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeBoolSize(IZ)I

    move-result v1

    add-int/2addr v0, v1

    .line 170
    :cond_6
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    if-eqz v1, :cond_7

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    array-length v1, v1

    if-lez v1, :cond_7

    .line 171
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x8

    .line 172
    add-int/2addr v0, v1

    .line 173
    add-int/lit8 v0, v0, 0x1

    .line 175
    invoke-static {v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeRawVarint32Size(I)I

    move-result v1

    add-int/2addr v0, v1

    .line 176
    :cond_7
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v1, v1, 0x8

    if-eqz v1, :cond_8

    .line 177
    const/16 v1, 0x9

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magneticFieldStrength_:D

    .line 178
    invoke-static {v1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeDoubleSize(ID)I

    move-result v1

    add-int/2addr v0, v1

    .line 179
    :cond_8
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v1, v1, 0x10

    if-eqz v1, :cond_9

    .line 180
    const/16 v1, 0xa

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magCalibrationTimeSinceEpochSeconds_:J

    .line 181
    invoke-static {v1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt64Size(IJ)I

    move-result v1

    add-int/2addr v0, v1

    .line 182
    :cond_9
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    if-eqz v1, :cond_a

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    array-length v1, v1

    if-lez v1, :cond_a

    .line 183
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 184
    add-int/2addr v0, v1

    .line 185
    add-int/lit8 v0, v0, 0x1

    .line 187
    invoke-static {v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeRawVarint32Size(I)I

    move-result v1

    add-int/2addr v0, v1

    .line 188
    :cond_a
    return v0
.end method

.method public final getLastGyroscopeTimestamp()D
    .locals 2

    .prologue
    .line 15
    iget-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeTimestamp_:D

    return-wide v0
.end method

.method public final getMagCalibrationTimeSinceEpochSeconds()J
    .locals 2

    .prologue
    .line 39
    iget-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magCalibrationTimeSinceEpochSeconds_:J

    return-wide v0
.end method

.method public final getMagneticFieldStrength()D
    .locals 2

    .prologue
    .line 31
    iget-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magneticFieldStrength_:D

    return-wide v0
.end method

.method public final getTimeSinceEpochSeconds()J
    .locals 2

    .prologue
    .line 7
    iget-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->timeSinceEpochSeconds_:J

    return-wide v0
.end method

.method public final getTrackingInVrcore()Z
    .locals 1

    .prologue
    .line 23
    iget-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->trackingInVrcore_:Z

    return v0
.end method

.method public final hasLastGyroscopeTimestamp()Z
    .locals 1

    .prologue
    .line 16
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x2

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasMagCalibrationTimeSinceEpochSeconds()Z
    .locals 1

    .prologue
    .line 40
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x10

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasMagneticFieldStrength()Z
    .locals 1

    .prologue
    .line 32
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x8

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasTimeSinceEpochSeconds()Z
    .locals 1

    .prologue
    .line 8
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasTrackingInVrcore()Z
    .locals 1

    .prologue
    .line 24
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x4

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final bridge synthetic mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/protobuf/nano/MessageNano;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 369
    invoke-virtual {p0, p1}, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;

    move-result-object v0

    return-object v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 6
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 189
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 190
    sparse-switch v0, :sswitch_data_0

    .line 192
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 193
    :sswitch_0
    return-object p0

    .line 194
    :sswitch_1
    const/16 v0, 0x9

    .line 195
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 196
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    if-nez v0, :cond_2

    move v0, v1

    .line 197
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [D

    .line 198
    if-eqz v0, :cond_1

    .line 199
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 200
    :cond_1
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_3

    .line 201
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v2, v0

    .line 202
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 203
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 196
    :cond_2
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    array-length v0, v0

    goto :goto_1

    .line 204
    :cond_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v2, v0

    .line 205
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    goto :goto_0

    .line 207
    :sswitch_2
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 208
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 209
    div-int/lit8 v3, v0, 0x8

    .line 210
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    if-nez v0, :cond_5

    move v0, v1

    .line 211
    :goto_3
    add-int/2addr v3, v0

    new-array v3, v3, [D

    .line 212
    if-eqz v0, :cond_4

    .line 213
    iget-object v4, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 214
    :cond_4
    :goto_4
    array-length v4, v3

    if-ge v0, v4, :cond_6

    .line 215
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v3, v0

    .line 216
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 210
    :cond_5
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    array-length v0, v0

    goto :goto_3

    .line 217
    :cond_6
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    .line 218
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto :goto_0

    .line 220
    :sswitch_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt64()J

    move-result-wide v2

    iput-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->timeSinceEpochSeconds_:J

    .line 221
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    goto :goto_0

    .line 223
    :sswitch_4
    const/16 v0, 0x19

    .line 224
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 225
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    if-nez v0, :cond_8

    move v0, v1

    .line 226
    :goto_5
    add-int/2addr v2, v0

    new-array v2, v2, [D

    .line 227
    if-eqz v0, :cond_7

    .line 228
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 229
    :cond_7
    :goto_6
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_9

    .line 230
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v2, v0

    .line 231
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 232
    add-int/lit8 v0, v0, 0x1

    goto :goto_6

    .line 225
    :cond_8
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    array-length v0, v0

    goto :goto_5

    .line 233
    :cond_9
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v2, v0

    .line 234
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    goto/16 :goto_0

    .line 236
    :sswitch_5
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 237
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 238
    div-int/lit8 v3, v0, 0x8

    .line 239
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    if-nez v0, :cond_b

    move v0, v1

    .line 240
    :goto_7
    add-int/2addr v3, v0

    new-array v3, v3, [D

    .line 241
    if-eqz v0, :cond_a

    .line 242
    iget-object v4, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 243
    :cond_a
    :goto_8
    array-length v4, v3

    if-ge v0, v4, :cond_c

    .line 244
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v3, v0

    .line 245
    add-int/lit8 v0, v0, 0x1

    goto :goto_8

    .line 239
    :cond_b
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    array-length v0, v0

    goto :goto_7

    .line 246
    :cond_c
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    .line 247
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 249
    :sswitch_6
    const/16 v0, 0x25

    .line 250
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 251
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    if-nez v0, :cond_e

    move v0, v1

    .line 252
    :goto_9
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 253
    if-eqz v0, :cond_d

    .line 254
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 255
    :cond_d
    :goto_a
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_f

    .line 256
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 257
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 258
    add-int/lit8 v0, v0, 0x1

    goto :goto_a

    .line 251
    :cond_e
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    array-length v0, v0

    goto :goto_9

    .line 259
    :cond_f
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 260
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    goto/16 :goto_0

    .line 262
    :sswitch_7
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 263
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 264
    div-int/lit8 v3, v0, 0x4

    .line 265
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    if-nez v0, :cond_11

    move v0, v1

    .line 266
    :goto_b
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 267
    if-eqz v0, :cond_10

    .line 268
    iget-object v4, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 269
    :cond_10
    :goto_c
    array-length v4, v3

    if-ge v0, v4, :cond_12

    .line 270
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 271
    add-int/lit8 v0, v0, 0x1

    goto :goto_c

    .line 265
    :cond_11
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    array-length v0, v0

    goto :goto_b

    .line 272
    :cond_12
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    .line 273
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 275
    :sswitch_8
    const/16 v0, 0x29

    .line 276
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 277
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    if-nez v0, :cond_14

    move v0, v1

    .line 278
    :goto_d
    add-int/2addr v2, v0

    new-array v2, v2, [D

    .line 279
    if-eqz v0, :cond_13

    .line 280
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 281
    :cond_13
    :goto_e
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_15

    .line 282
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v2, v0

    .line 283
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 284
    add-int/lit8 v0, v0, 0x1

    goto :goto_e

    .line 277
    :cond_14
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    array-length v0, v0

    goto :goto_d

    .line 285
    :cond_15
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v2, v0

    .line 286
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    goto/16 :goto_0

    .line 288
    :sswitch_9
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 289
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 290
    div-int/lit8 v3, v0, 0x8

    .line 291
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    if-nez v0, :cond_17

    move v0, v1

    .line 292
    :goto_f
    add-int/2addr v3, v0

    new-array v3, v3, [D

    .line 293
    if-eqz v0, :cond_16

    .line 294
    iget-object v4, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 295
    :cond_16
    :goto_10
    array-length v4, v3

    if-ge v0, v4, :cond_18

    .line 296
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v3, v0

    .line 297
    add-int/lit8 v0, v0, 0x1

    goto :goto_10

    .line 291
    :cond_17
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    array-length v0, v0

    goto :goto_f

    .line 298
    :cond_18
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    .line 299
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 301
    :sswitch_a
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v2

    iput-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeTimestamp_:D

    .line 302
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    goto/16 :goto_0

    .line 304
    :sswitch_b
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readBool()Z

    move-result v0

    iput-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->trackingInVrcore_:Z

    .line 305
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x4

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    goto/16 :goto_0

    .line 307
    :sswitch_c
    const/16 v0, 0x41

    .line 308
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 309
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    if-nez v0, :cond_1a

    move v0, v1

    .line 310
    :goto_11
    add-int/2addr v2, v0

    new-array v2, v2, [D

    .line 311
    if-eqz v0, :cond_19

    .line 312
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 313
    :cond_19
    :goto_12
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_1b

    .line 314
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v2, v0

    .line 315
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 316
    add-int/lit8 v0, v0, 0x1

    goto :goto_12

    .line 309
    :cond_1a
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    array-length v0, v0

    goto :goto_11

    .line 317
    :cond_1b
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v2, v0

    .line 318
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    goto/16 :goto_0

    .line 320
    :sswitch_d
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 321
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 322
    div-int/lit8 v3, v0, 0x8

    .line 323
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    if-nez v0, :cond_1d

    move v0, v1

    .line 324
    :goto_13
    add-int/2addr v3, v0

    new-array v3, v3, [D

    .line 325
    if-eqz v0, :cond_1c

    .line 326
    iget-object v4, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 327
    :cond_1c
    :goto_14
    array-length v4, v3

    if-ge v0, v4, :cond_1e

    .line 328
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v4

    aput-wide v4, v3, v0

    .line 329
    add-int/lit8 v0, v0, 0x1

    goto :goto_14

    .line 323
    :cond_1d
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    array-length v0, v0

    goto :goto_13

    .line 330
    :cond_1e
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    .line 331
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 333
    :sswitch_e
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readDouble()D

    move-result-wide v2

    iput-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magneticFieldStrength_:D

    .line 334
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x8

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    goto/16 :goto_0

    .line 336
    :sswitch_f
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt64()J

    move-result-wide v2

    iput-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magCalibrationTimeSinceEpochSeconds_:J

    .line 337
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x10

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    goto/16 :goto_0

    .line 339
    :sswitch_10
    const/16 v0, 0x5d

    .line 340
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 341
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    if-nez v0, :cond_20

    move v0, v1

    .line 342
    :goto_15
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 343
    if-eqz v0, :cond_1f

    .line 344
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 345
    :cond_1f
    :goto_16
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_21

    .line 346
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 347
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 348
    add-int/lit8 v0, v0, 0x1

    goto :goto_16

    .line 341
    :cond_20
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    array-length v0, v0

    goto :goto_15

    .line 349
    :cond_21
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 350
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    goto/16 :goto_0

    .line 352
    :sswitch_11
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 353
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 354
    div-int/lit8 v3, v0, 0x4

    .line 355
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    if-nez v0, :cond_23

    move v0, v1

    .line 356
    :goto_17
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 357
    if-eqz v0, :cond_22

    .line 358
    iget-object v4, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 359
    :cond_22
    :goto_18
    array-length v4, v3

    if-ge v0, v4, :cond_24

    .line 360
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 361
    add-int/lit8 v0, v0, 0x1

    goto :goto_18

    .line 355
    :cond_23
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    array-length v0, v0

    goto :goto_17

    .line 362
    :cond_24
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    .line 363
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 190
    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x9 -> :sswitch_1
        0xa -> :sswitch_2
        0x10 -> :sswitch_3
        0x19 -> :sswitch_4
        0x1a -> :sswitch_5
        0x22 -> :sswitch_7
        0x25 -> :sswitch_6
        0x29 -> :sswitch_8
        0x2a -> :sswitch_9
        0x31 -> :sswitch_a
        0x38 -> :sswitch_b
        0x41 -> :sswitch_c
        0x42 -> :sswitch_d
        0x49 -> :sswitch_e
        0x50 -> :sswitch_f
        0x5a -> :sswitch_11
        0x5d -> :sswitch_10
    .end sparse-switch
.end method

.method public final setLastGyroscopeTimestamp(D)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 1

    .prologue
    .line 20
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 21
    iput-wide p1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeTimestamp_:D

    .line 22
    return-object p0
.end method

.method public final setMagCalibrationTimeSinceEpochSeconds(J)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 1

    .prologue
    .line 44
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x10

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 45
    iput-wide p1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magCalibrationTimeSinceEpochSeconds_:J

    .line 46
    return-object p0
.end method

.method public final setMagneticFieldStrength(D)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 1

    .prologue
    .line 36
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x8

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 37
    iput-wide p1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magneticFieldStrength_:D

    .line 38
    return-object p0
.end method

.method public final setTimeSinceEpochSeconds(J)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 1

    .prologue
    .line 12
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 13
    iput-wide p1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->timeSinceEpochSeconds_:J

    .line 14
    return-object p0
.end method

.method public final setTrackingInVrcore(Z)Lcom/google/vr/sdk/proto/nano/Session$TrackerState;
    .locals 1

    .prologue
    .line 28
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    or-int/lit8 v0, v0, 0x4

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    .line 29
    iput-boolean p1, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->trackingInVrcore_:Z

    .line 30
    return-object p0
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/16 v4, 0xa

    const/4 v1, 0x0

    .line 82
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    array-length v0, v0

    if-lez v0, :cond_0

    .line 83
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    array-length v0, v0

    mul-int/lit8 v0, v0, 0x8

    .line 84
    invoke-virtual {p1, v4}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 85
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    move v0, v1

    .line 86
    :goto_0
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    array-length v2, v2

    if-ge v0, v2, :cond_0

    .line 87
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->q:[D

    aget-wide v2, v2, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeDoubleNoTag(D)V

    .line 88
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 89
    :cond_0
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_1

    .line 90
    const/4 v0, 0x2

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->timeSinceEpochSeconds_:J

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt64(IJ)V

    .line 91
    :cond_1
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    if-eqz v0, :cond_2

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    array-length v0, v0

    if-lez v0, :cond_2

    .line 92
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    array-length v0, v0

    mul-int/lit8 v0, v0, 0x8

    .line 93
    const/16 v2, 0x1a

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 94
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    move v0, v1

    .line 95
    :goto_1
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    array-length v2, v2

    if-ge v0, v2, :cond_2

    .line 96
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->gyroscopeBias:[D

    aget-wide v2, v2, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeDoubleNoTag(D)V

    .line 97
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 98
    :cond_2
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    if-eqz v0, :cond_3

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    array-length v0, v0

    if-lez v0, :cond_3

    .line 99
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    array-length v0, v0

    mul-int/lit8 v0, v0, 0x4

    .line 100
    const/16 v2, 0x22

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 101
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    move v0, v1

    .line 102
    :goto_2
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    array-length v2, v2

    if-ge v0, v2, :cond_3

    .line 103
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lensOffset:[F

    aget v2, v2, v0

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloatNoTag(F)V

    .line 104
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 105
    :cond_3
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    if-eqz v0, :cond_4

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    array-length v0, v0

    if-lez v0, :cond_4

    .line 106
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    array-length v0, v0

    mul-int/lit8 v0, v0, 0x8

    .line 107
    const/16 v2, 0x2a

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 108
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    move v0, v1

    .line 109
    :goto_3
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    array-length v2, v2

    if-ge v0, v2, :cond_4

    .line 110
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeSample:[D

    aget-wide v2, v2, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeDoubleNoTag(D)V

    .line 111
    add-int/lit8 v0, v0, 0x1

    goto :goto_3

    .line 112
    :cond_4
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x2

    if-eqz v0, :cond_5

    .line 113
    const/4 v0, 0x6

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->lastGyroscopeTimestamp_:D

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeDouble(ID)V

    .line 114
    :cond_5
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x4

    if-eqz v0, :cond_6

    .line 115
    const/4 v0, 0x7

    iget-boolean v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->trackingInVrcore_:Z

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeBool(IZ)V

    .line 116
    :cond_6
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    if-eqz v0, :cond_7

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    array-length v0, v0

    if-lez v0, :cond_7

    .line 117
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    array-length v0, v0

    mul-int/lit8 v0, v0, 0x8

    .line 118
    const/16 v2, 0x42

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 119
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    move v0, v1

    .line 120
    :goto_4
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    array-length v2, v2

    if-ge v0, v2, :cond_7

    .line 121
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magnetometerBias:[D

    aget-wide v2, v2, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeDoubleNoTag(D)V

    .line 122
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 123
    :cond_7
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x8

    if-eqz v0, :cond_8

    .line 124
    const/16 v0, 0x9

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magneticFieldStrength_:D

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeDouble(ID)V

    .line 125
    :cond_8
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->bitField0_:I

    and-int/lit8 v0, v0, 0x10

    if-eqz v0, :cond_9

    .line 126
    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->magCalibrationTimeSinceEpochSeconds_:J

    invoke-virtual {p1, v4, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt64(IJ)V

    .line 127
    :cond_9
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    if-eqz v0, :cond_a

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    array-length v0, v0

    if-lez v0, :cond_a

    .line 128
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    array-length v0, v0

    mul-int/lit8 v0, v0, 0x4

    .line 129
    const/16 v2, 0x5a

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 130
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 131
    :goto_5
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    array-length v0, v0

    if-ge v1, v0, :cond_a

    .line 132
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$TrackerState;->rightLensOffset:[F

    aget v0, v0, v1

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloatNoTag(F)V

    .line 133
    add-int/lit8 v1, v1, 0x1

    goto :goto_5

    .line 134
    :cond_a
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 135
    return-void
.end method
