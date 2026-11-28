.class public final Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "PeriodicReport"
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;,
        Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# instance fields
.field public endTimestampMs:Ljava/lang/Long;

.field public recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

.field public safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

.field public startTimestampMs:Ljava/lang/Long;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 2
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->clear()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;

    .line 3
    return-void
.end method


# virtual methods
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 4
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->startTimestampMs:Ljava/lang/Long;

    .line 5
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->endTimestampMs:Ljava/lang/Long;

    .line 6
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    .line 7
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    .line 8
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 9
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->cachedSize:I

    .line 10
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;
    .locals 5

    .prologue
    const/4 v2, 0x0

    .line 11
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 15
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    array-length v1, v1

    if-lez v1, :cond_1

    .line 16
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    move v1, v2

    .line 17
    :goto_0
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    array-length v3, v3

    if-ge v1, v3, :cond_1

    .line 18
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    aget-object v3, v3, v1

    if-eqz v3, :cond_0

    .line 19
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    move-result-object v4

    aput-object v4, v3, v1

    .line 20
    :cond_0
    add-int/lit8 v1, v1, 0x1

    goto :goto_0

    .line 13
    :catch_0
    move-exception v0

    .line 14
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1

    .line 21
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    if-eqz v1, :cond_3

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    array-length v1, v1

    if-lez v1, :cond_3

    .line 22
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    .line 23
    :goto_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    array-length v1, v1

    if-ge v2, v1, :cond_3

    .line 24
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    aget-object v1, v1, v2

    if-eqz v1, :cond_2

    .line 25
    iget-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    aget-object v3, v3, v2

    invoke-virtual {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    move-result-object v3

    aput-object v3, v1, v2

    .line 26
    :cond_2
    add-int/lit8 v2, v2, 0x1

    goto :goto_1

    .line 27
    :cond_3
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
    .line 107
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;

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
    .line 108
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;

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
    .line 110
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 6

    .prologue
    const/4 v1, 0x0

    .line 46
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 47
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->startTimestampMs:Ljava/lang/Long;

    if-eqz v2, :cond_0

    .line 48
    const/4 v2, 0x1

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->startTimestampMs:Ljava/lang/Long;

    .line 49
    invoke-virtual {v3}, Ljava/lang/Long;->longValue()J

    move-result-wide v4

    invoke-static {v2, v4, v5}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt64Size(IJ)I

    move-result v2

    add-int/2addr v0, v2

    .line 50
    :cond_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->endTimestampMs:Ljava/lang/Long;

    if-eqz v2, :cond_1

    .line 51
    const/4 v2, 0x2

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->endTimestampMs:Ljava/lang/Long;

    .line 52
    invoke-virtual {v3}, Ljava/lang/Long;->longValue()J

    move-result-wide v4

    invoke-static {v2, v4, v5}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt64Size(IJ)I

    move-result v2

    add-int/2addr v0, v2

    .line 53
    :cond_1
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    if-eqz v2, :cond_4

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    array-length v2, v2

    if-lez v2, :cond_4

    move v2, v0

    move v0, v1

    .line 54
    :goto_0
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    array-length v3, v3

    if-ge v0, v3, :cond_3

    .line 55
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    aget-object v3, v3, v0

    .line 56
    if-eqz v3, :cond_2

    .line 57
    const/4 v4, 0x3

    .line 58
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 59
    :cond_2
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    :cond_3
    move v0, v2

    .line 60
    :cond_4
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    if-eqz v2, :cond_6

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    array-length v2, v2

    if-lez v2, :cond_6

    .line 61
    :goto_1
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    array-length v2, v2

    if-ge v1, v2, :cond_6

    .line 62
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    aget-object v2, v2, v1

    .line 63
    if-eqz v2, :cond_5

    .line 64
    const/4 v3, 0x4

    .line 65
    invoke-static {v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v2

    add-int/2addr v0, v2

    .line 66
    :cond_5
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 67
    :cond_6
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 68
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 69
    sparse-switch v0, :sswitch_data_0

    .line 71
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 72
    :sswitch_0
    return-object p0

    .line 73
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt64()J

    move-result-wide v2

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->startTimestampMs:Ljava/lang/Long;

    goto :goto_0

    .line 75
    :sswitch_2
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt64()J

    move-result-wide v2

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->endTimestampMs:Ljava/lang/Long;

    goto :goto_0

    .line 77
    :sswitch_3
    const/16 v0, 0x1a

    .line 78
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 79
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    if-nez v0, :cond_2

    move v0, v1

    .line 80
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    .line 81
    if-eqz v0, :cond_1

    .line 82
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 83
    :cond_1
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_3

    .line 84
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;-><init>()V

    aput-object v3, v2, v0

    .line 85
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 86
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 87
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 79
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    array-length v0, v0

    goto :goto_1

    .line 88
    :cond_3
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;-><init>()V

    aput-object v3, v2, v0

    .line 89
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 90
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    goto :goto_0

    .line 92
    :sswitch_4
    const/16 v0, 0x22

    .line 93
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 94
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    if-nez v0, :cond_5

    move v0, v1

    .line 95
    :goto_3
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    .line 96
    if-eqz v0, :cond_4

    .line 97
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 98
    :cond_4
    :goto_4
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_6

    .line 99
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;-><init>()V

    aput-object v3, v2, v0

    .line 100
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 101
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 102
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 94
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    array-length v0, v0

    goto :goto_3

    .line 103
    :cond_6
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;-><init>()V

    aput-object v3, v2, v0

    .line 104
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 105
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    goto/16 :goto_0

    .line 69
    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x10 -> :sswitch_2
        0x1a -> :sswitch_3
        0x22 -> :sswitch_4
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
    .line 109
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;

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

    .line 28
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->startTimestampMs:Ljava/lang/Long;

    if-eqz v0, :cond_0

    .line 29
    const/4 v0, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->startTimestampMs:Ljava/lang/Long;

    invoke-virtual {v2}, Ljava/lang/Long;->longValue()J

    move-result-wide v2

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt64(IJ)V

    .line 30
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->endTimestampMs:Ljava/lang/Long;

    if-eqz v0, :cond_1

    .line 31
    const/4 v0, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->endTimestampMs:Ljava/lang/Long;

    invoke-virtual {v2}, Ljava/lang/Long;->longValue()J

    move-result-wide v2

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt64(IJ)V

    .line 32
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    if-eqz v0, :cond_3

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    array-length v0, v0

    if-lez v0, :cond_3

    move v0, v1

    .line 33
    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    array-length v2, v2

    if-ge v0, v2, :cond_3

    .line 34
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->recenterEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$RecenterEvent;

    aget-object v2, v2, v0

    .line 35
    if-eqz v2, :cond_2

    .line 36
    const/4 v3, 0x3

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 37
    :cond_2
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 38
    :cond_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    if-eqz v0, :cond_5

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    array-length v0, v0

    if-lez v0, :cond_5

    .line 39
    :goto_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    array-length v0, v0

    if-ge v1, v0, :cond_5

    .line 40
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport;->safeRegionEvent:[Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking$PeriodicReport$SafeRegionEvent;

    aget-object v0, v0, v1

    .line 41
    if-eqz v0, :cond_4

    .line 42
    const/4 v2, 0x4

    invoke-virtual {p1, v2, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 43
    :cond_4
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 44
    :cond_5
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 45
    return-void
.end method
