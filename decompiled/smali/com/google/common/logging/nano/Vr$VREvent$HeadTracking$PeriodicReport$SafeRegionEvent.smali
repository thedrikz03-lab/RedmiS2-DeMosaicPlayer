.class public final Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "SafeRegionEvent"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;


# instance fields
.field public entered:Ljava/lang/Boolean;

.field public hrsPosition:[F

.field public hrsQuat:[F

.field public timestampMs:Ljava/lang/Long;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 7
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 8
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->clear()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    .line 9
    return-void
.end method

.method public static emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;
    .locals 2

    .prologue
    .line 1
    sget-object v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->_emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    if-nez v0, :cond_1

    .line 2
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 3
    :try_start_0
    sget-object v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->_emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    if-nez v0, :cond_0

    .line 4
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    sput-object v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->_emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    .line 5
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 6
    :cond_1
    sget-object v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->_emptyArray:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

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
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 10
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->timestampMs:Ljava/lang/Long;

    .line 11
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->entered:Ljava/lang/Boolean;

    .line 12
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    .line 13
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    .line 14
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 15
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->cachedSize:I

    .line 16
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;
    .locals 2

    .prologue
    .line 17
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 21
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    array-length v1, v1

    if-lez v1, :cond_0

    .line 22
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    .line 23
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    array-length v1, v1

    if-lez v1, :cond_1

    .line 24
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    .line 25
    :cond_1
    return-object v0

    .line 19
    :catch_0
    move-exception v0

    .line 20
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
    .line 117
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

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
    .line 118
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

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
    .line 120
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 4

    .prologue
    .line 40
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 41
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->timestampMs:Ljava/lang/Long;

    if-eqz v1, :cond_0

    .line 42
    const/4 v1, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->timestampMs:Ljava/lang/Long;

    .line 43
    invoke-virtual {v2}, Ljava/lang/Long;->longValue()J

    move-result-wide v2

    invoke-static {v1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt64Size(IJ)I

    move-result v1

    add-int/2addr v0, v1

    .line 44
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->entered:Ljava/lang/Boolean;

    if-eqz v1, :cond_1

    .line 45
    const/4 v1, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->entered:Ljava/lang/Boolean;

    .line 46
    invoke-virtual {v2}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeBoolSize(IZ)I

    move-result v1

    add-int/2addr v0, v1

    .line 47
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    if-eqz v1, :cond_2

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    array-length v1, v1

    if-lez v1, :cond_2

    .line 48
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 49
    add-int/2addr v0, v1

    .line 50
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x1

    add-int/2addr v0, v1

    .line 51
    :cond_2
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    if-eqz v1, :cond_3

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    array-length v1, v1

    if-lez v1, :cond_3

    .line 52
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 53
    add-int/2addr v0, v1

    .line 54
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x1

    add-int/2addr v0, v1

    .line 55
    :cond_3
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;
    .locals 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 56
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 57
    sparse-switch v0, :sswitch_data_0

    .line 59
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 60
    :sswitch_0
    return-object p0

    .line 61
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt64()J

    move-result-wide v2

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->timestampMs:Ljava/lang/Long;

    goto :goto_0

    .line 63
    :sswitch_2
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readBool()Z

    move-result v0

    invoke-static {v0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->entered:Ljava/lang/Boolean;

    goto :goto_0

    .line 65
    :sswitch_3
    const/16 v0, 0x1d

    .line 66
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 67
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    if-nez v0, :cond_2

    move v0, v1

    .line 68
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 69
    if-eqz v0, :cond_1

    .line 70
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 71
    :cond_1
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_3

    .line 72
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 73
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 74
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 67
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    array-length v0, v0

    goto :goto_1

    .line 75
    :cond_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 76
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    goto :goto_0

    .line 78
    :sswitch_4
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 79
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 80
    div-int/lit8 v3, v0, 0x4

    .line 81
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    if-nez v0, :cond_5

    move v0, v1

    .line 82
    :goto_3
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 83
    if-eqz v0, :cond_4

    .line 84
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 85
    :cond_4
    :goto_4
    array-length v4, v3

    if-ge v0, v4, :cond_6

    .line 86
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 87
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 81
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    array-length v0, v0

    goto :goto_3

    .line 88
    :cond_6
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    .line 89
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 91
    :sswitch_5
    const/16 v0, 0x25

    .line 92
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 93
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    if-nez v0, :cond_8

    move v0, v1

    .line 94
    :goto_5
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 95
    if-eqz v0, :cond_7

    .line 96
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 97
    :cond_7
    :goto_6
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_9

    .line 98
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 99
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 100
    add-int/lit8 v0, v0, 0x1

    goto :goto_6

    .line 93
    :cond_8
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    array-length v0, v0

    goto :goto_5

    .line 101
    :cond_9
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 102
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    goto/16 :goto_0

    .line 104
    :sswitch_6
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 105
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 106
    div-int/lit8 v3, v0, 0x4

    .line 107
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    if-nez v0, :cond_b

    move v0, v1

    .line 108
    :goto_7
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 109
    if-eqz v0, :cond_a

    .line 110
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 111
    :cond_a
    :goto_8
    array-length v4, v3

    if-ge v0, v4, :cond_c

    .line 112
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 113
    add-int/lit8 v0, v0, 0x1

    goto :goto_8

    .line 107
    :cond_b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    array-length v0, v0

    goto :goto_7

    .line 114
    :cond_c
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    .line 115
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 57
    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x10 -> :sswitch_2
        0x1a -> :sswitch_4
        0x1d -> :sswitch_3
        0x22 -> :sswitch_6
        0x25 -> :sswitch_5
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
    .line 119
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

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

    .line 26
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->timestampMs:Ljava/lang/Long;

    if-eqz v0, :cond_0

    .line 27
    const/4 v0, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->timestampMs:Ljava/lang/Long;

    invoke-virtual {v2}, Ljava/lang/Long;->longValue()J

    move-result-wide v2

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt64(IJ)V

    .line 28
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->entered:Ljava/lang/Boolean;

    if-eqz v0, :cond_1

    .line 29
    const/4 v0, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->entered:Ljava/lang/Boolean;

    invoke-virtual {v2}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeBool(IZ)V

    .line 30
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    if-eqz v0, :cond_2

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    array-length v0, v0

    if-lez v0, :cond_2

    move v0, v1

    .line 31
    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    array-length v2, v2

    if-ge v0, v2, :cond_2

    .line 32
    const/4 v2, 0x3

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsPosition:[F

    aget v3, v3, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 33
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 34
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    if-eqz v0, :cond_3

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    array-length v0, v0

    if-lez v0, :cond_3

    .line 35
    :goto_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    array-length v0, v0

    if-ge v1, v0, :cond_3

    .line 36
    const/4 v0, 0x4

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->hrsQuat:[F

    aget v2, v2, v1

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 37
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 38
    :cond_3
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 39
    return-void
.end method
