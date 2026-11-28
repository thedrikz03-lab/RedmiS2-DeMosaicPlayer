.class public final Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Llogs/proto/wireless/performance/mobile/nano/MemoryMetric;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "AndroidMemoryStats"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# instance fields
.field public availableMemoryKb:Ljava/lang/Integer;

.field public dalvikPrivateDirtyKb:Ljava/lang/Integer;

.field public dalvikPssKb:Ljava/lang/Integer;

.field public nativePrivateDirtyKb:Ljava/lang/Integer;

.field public nativePssKb:Ljava/lang/Integer;

.field public otherGraphicsPssKb:Ljava/lang/Integer;

.field public otherPrivateDirtyKb:Ljava/lang/Integer;

.field public otherPssKb:Ljava/lang/Integer;

.field public summaryCodeKb:Ljava/lang/Integer;

.field public summaryGraphicsKb:Ljava/lang/Integer;

.field public summaryJavaHeapKb:Ljava/lang/Integer;

.field public summaryPrivateOtherKb:Ljava/lang/Integer;

.field public summaryStackKb:Ljava/lang/Integer;

.field public summarySystemKb:Ljava/lang/Integer;

.field public totalMemoryMb:Ljava/lang/Integer;

.field public totalPrivateCleanKb:Ljava/lang/Integer;

.field public totalSharedDirtyKb:Ljava/lang/Integer;

.field public totalSwappablePssKb:Ljava/lang/Integer;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 2
    invoke-virtual {p0}, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->clear()Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;

    .line 3
    return-void
.end method


# virtual methods
.method public final clear()Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;
    .locals 1

    .prologue
    const/4 v0, 0x0

    .line 4
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPssKb:Ljava/lang/Integer;

    .line 5
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePssKb:Ljava/lang/Integer;

    .line 6
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPssKb:Ljava/lang/Integer;

    .line 7
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPrivateDirtyKb:Ljava/lang/Integer;

    .line 8
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePrivateDirtyKb:Ljava/lang/Integer;

    .line 9
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPrivateDirtyKb:Ljava/lang/Integer;

    .line 10
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalPrivateCleanKb:Ljava/lang/Integer;

    .line 11
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSharedDirtyKb:Ljava/lang/Integer;

    .line 12
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSwappablePssKb:Ljava/lang/Integer;

    .line 13
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherGraphicsPssKb:Ljava/lang/Integer;

    .line 14
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryJavaHeapKb:Ljava/lang/Integer;

    .line 15
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryCodeKb:Ljava/lang/Integer;

    .line 16
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryStackKb:Ljava/lang/Integer;

    .line 17
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryGraphicsKb:Ljava/lang/Integer;

    .line 18
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryPrivateOtherKb:Ljava/lang/Integer;

    .line 19
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summarySystemKb:Ljava/lang/Integer;

    .line 20
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->availableMemoryKb:Ljava/lang/Integer;

    .line 21
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalMemoryMb:Ljava/lang/Integer;

    .line 22
    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 23
    const/4 v0, -0x1

    iput v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->cachedSize:I

    .line 24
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
    .line 165
    invoke-virtual {p0}, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->clone()Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;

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
    .line 166
    invoke-virtual {p0}, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->clone()Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;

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
    .line 168
    invoke-virtual {p0}, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->clone()Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;

    move-result-object v0

    return-object v0
.end method

.method public final clone()Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;
    .locals 2

    .prologue
    .line 25
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 29
    return-object v0

    .line 27
    :catch_0
    move-exception v0

    .line 28
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1
.end method

.method protected final computeSerializedSize()I
    .locals 3

    .prologue
    .line 68
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 69
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPssKb:Ljava/lang/Integer;

    if-eqz v1, :cond_0

    .line 70
    const/4 v1, 0x1

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPssKb:Ljava/lang/Integer;

    .line 71
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 72
    :cond_0
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePssKb:Ljava/lang/Integer;

    if-eqz v1, :cond_1

    .line 73
    const/4 v1, 0x2

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePssKb:Ljava/lang/Integer;

    .line 74
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 75
    :cond_1
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPssKb:Ljava/lang/Integer;

    if-eqz v1, :cond_2

    .line 76
    const/4 v1, 0x3

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPssKb:Ljava/lang/Integer;

    .line 77
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 78
    :cond_2
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPrivateDirtyKb:Ljava/lang/Integer;

    if-eqz v1, :cond_3

    .line 79
    const/4 v1, 0x4

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPrivateDirtyKb:Ljava/lang/Integer;

    .line 80
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 81
    :cond_3
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePrivateDirtyKb:Ljava/lang/Integer;

    if-eqz v1, :cond_4

    .line 82
    const/4 v1, 0x5

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePrivateDirtyKb:Ljava/lang/Integer;

    .line 83
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 84
    :cond_4
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPrivateDirtyKb:Ljava/lang/Integer;

    if-eqz v1, :cond_5

    .line 85
    const/4 v1, 0x6

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPrivateDirtyKb:Ljava/lang/Integer;

    .line 86
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 87
    :cond_5
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalPrivateCleanKb:Ljava/lang/Integer;

    if-eqz v1, :cond_6

    .line 88
    const/4 v1, 0x7

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalPrivateCleanKb:Ljava/lang/Integer;

    .line 89
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 90
    :cond_6
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSharedDirtyKb:Ljava/lang/Integer;

    if-eqz v1, :cond_7

    .line 91
    const/16 v1, 0x8

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSharedDirtyKb:Ljava/lang/Integer;

    .line 92
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 93
    :cond_7
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSwappablePssKb:Ljava/lang/Integer;

    if-eqz v1, :cond_8

    .line 94
    const/16 v1, 0x9

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSwappablePssKb:Ljava/lang/Integer;

    .line 95
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 96
    :cond_8
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherGraphicsPssKb:Ljava/lang/Integer;

    if-eqz v1, :cond_9

    .line 97
    const/16 v1, 0xa

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherGraphicsPssKb:Ljava/lang/Integer;

    .line 98
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 99
    :cond_9
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryJavaHeapKb:Ljava/lang/Integer;

    if-eqz v1, :cond_a

    .line 100
    const/16 v1, 0xb

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryJavaHeapKb:Ljava/lang/Integer;

    .line 101
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 102
    :cond_a
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryCodeKb:Ljava/lang/Integer;

    if-eqz v1, :cond_b

    .line 103
    const/16 v1, 0xc

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryCodeKb:Ljava/lang/Integer;

    .line 104
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 105
    :cond_b
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryStackKb:Ljava/lang/Integer;

    if-eqz v1, :cond_c

    .line 106
    const/16 v1, 0xd

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryStackKb:Ljava/lang/Integer;

    .line 107
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 108
    :cond_c
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryGraphicsKb:Ljava/lang/Integer;

    if-eqz v1, :cond_d

    .line 109
    const/16 v1, 0xe

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryGraphicsKb:Ljava/lang/Integer;

    .line 110
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 111
    :cond_d
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryPrivateOtherKb:Ljava/lang/Integer;

    if-eqz v1, :cond_e

    .line 112
    const/16 v1, 0xf

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryPrivateOtherKb:Ljava/lang/Integer;

    .line 113
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 114
    :cond_e
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summarySystemKb:Ljava/lang/Integer;

    if-eqz v1, :cond_f

    .line 115
    const/16 v1, 0x10

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summarySystemKb:Ljava/lang/Integer;

    .line 116
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 117
    :cond_f
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->availableMemoryKb:Ljava/lang/Integer;

    if-eqz v1, :cond_10

    .line 118
    const/16 v1, 0x11

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->availableMemoryKb:Ljava/lang/Integer;

    .line 119
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 120
    :cond_10
    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalMemoryMb:Ljava/lang/Integer;

    if-eqz v1, :cond_11

    .line 121
    const/16 v1, 0x12

    iget-object v2, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalMemoryMb:Ljava/lang/Integer;

    .line 122
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 123
    :cond_11
    return v0
.end method

.method public final bridge synthetic mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/protobuf/nano/MessageNano;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 167
    invoke-virtual {p0, p1}, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;

    move-result-object v0

    return-object v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 124
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 125
    sparse-switch v0, :sswitch_data_0

    .line 127
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 128
    :sswitch_0
    return-object p0

    .line 129
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPssKb:Ljava/lang/Integer;

    goto :goto_0

    .line 131
    :sswitch_2
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePssKb:Ljava/lang/Integer;

    goto :goto_0

    .line 133
    :sswitch_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPssKb:Ljava/lang/Integer;

    goto :goto_0

    .line 135
    :sswitch_4
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPrivateDirtyKb:Ljava/lang/Integer;

    goto :goto_0

    .line 137
    :sswitch_5
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePrivateDirtyKb:Ljava/lang/Integer;

    goto :goto_0

    .line 139
    :sswitch_6
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPrivateDirtyKb:Ljava/lang/Integer;

    goto :goto_0

    .line 141
    :sswitch_7
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalPrivateCleanKb:Ljava/lang/Integer;

    goto :goto_0

    .line 143
    :sswitch_8
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSharedDirtyKb:Ljava/lang/Integer;

    goto :goto_0

    .line 145
    :sswitch_9
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSwappablePssKb:Ljava/lang/Integer;

    goto :goto_0

    .line 147
    :sswitch_a
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherGraphicsPssKb:Ljava/lang/Integer;

    goto :goto_0

    .line 149
    :sswitch_b
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryJavaHeapKb:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 151
    :sswitch_c
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryCodeKb:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 153
    :sswitch_d
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryStackKb:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 155
    :sswitch_e
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryGraphicsKb:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 157
    :sswitch_f
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryPrivateOtherKb:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 159
    :sswitch_10
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summarySystemKb:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 161
    :sswitch_11
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->availableMemoryKb:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 163
    :sswitch_12
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalMemoryMb:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 125
    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x10 -> :sswitch_2
        0x18 -> :sswitch_3
        0x20 -> :sswitch_4
        0x28 -> :sswitch_5
        0x30 -> :sswitch_6
        0x38 -> :sswitch_7
        0x40 -> :sswitch_8
        0x48 -> :sswitch_9
        0x50 -> :sswitch_a
        0x58 -> :sswitch_b
        0x60 -> :sswitch_c
        0x68 -> :sswitch_d
        0x70 -> :sswitch_e
        0x78 -> :sswitch_f
        0x80 -> :sswitch_10
        0x88 -> :sswitch_11
        0x90 -> :sswitch_12
    .end sparse-switch
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 30
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPssKb:Ljava/lang/Integer;

    if-eqz v0, :cond_0

    .line 31
    const/4 v0, 0x1

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPssKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 32
    :cond_0
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePssKb:Ljava/lang/Integer;

    if-eqz v0, :cond_1

    .line 33
    const/4 v0, 0x2

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePssKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 34
    :cond_1
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPssKb:Ljava/lang/Integer;

    if-eqz v0, :cond_2

    .line 35
    const/4 v0, 0x3

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPssKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 36
    :cond_2
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPrivateDirtyKb:Ljava/lang/Integer;

    if-eqz v0, :cond_3

    .line 37
    const/4 v0, 0x4

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->dalvikPrivateDirtyKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 38
    :cond_3
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePrivateDirtyKb:Ljava/lang/Integer;

    if-eqz v0, :cond_4

    .line 39
    const/4 v0, 0x5

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->nativePrivateDirtyKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 40
    :cond_4
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPrivateDirtyKb:Ljava/lang/Integer;

    if-eqz v0, :cond_5

    .line 41
    const/4 v0, 0x6

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherPrivateDirtyKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 42
    :cond_5
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalPrivateCleanKb:Ljava/lang/Integer;

    if-eqz v0, :cond_6

    .line 43
    const/4 v0, 0x7

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalPrivateCleanKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 44
    :cond_6
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSharedDirtyKb:Ljava/lang/Integer;

    if-eqz v0, :cond_7

    .line 45
    const/16 v0, 0x8

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSharedDirtyKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 46
    :cond_7
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSwappablePssKb:Ljava/lang/Integer;

    if-eqz v0, :cond_8

    .line 47
    const/16 v0, 0x9

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalSwappablePssKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 48
    :cond_8
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherGraphicsPssKb:Ljava/lang/Integer;

    if-eqz v0, :cond_9

    .line 49
    const/16 v0, 0xa

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->otherGraphicsPssKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 50
    :cond_9
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryJavaHeapKb:Ljava/lang/Integer;

    if-eqz v0, :cond_a

    .line 51
    const/16 v0, 0xb

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryJavaHeapKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 52
    :cond_a
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryCodeKb:Ljava/lang/Integer;

    if-eqz v0, :cond_b

    .line 53
    const/16 v0, 0xc

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryCodeKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 54
    :cond_b
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryStackKb:Ljava/lang/Integer;

    if-eqz v0, :cond_c

    .line 55
    const/16 v0, 0xd

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryStackKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 56
    :cond_c
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryGraphicsKb:Ljava/lang/Integer;

    if-eqz v0, :cond_d

    .line 57
    const/16 v0, 0xe

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryGraphicsKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 58
    :cond_d
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryPrivateOtherKb:Ljava/lang/Integer;

    if-eqz v0, :cond_e

    .line 59
    const/16 v0, 0xf

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summaryPrivateOtherKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 60
    :cond_e
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summarySystemKb:Ljava/lang/Integer;

    if-eqz v0, :cond_f

    .line 61
    const/16 v0, 0x10

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->summarySystemKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 62
    :cond_f
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->availableMemoryKb:Ljava/lang/Integer;

    if-eqz v0, :cond_10

    .line 63
    const/16 v0, 0x11

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->availableMemoryKb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 64
    :cond_10
    iget-object v0, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalMemoryMb:Ljava/lang/Integer;

    if-eqz v0, :cond_11

    .line 65
    const/16 v0, 0x12

    iget-object v1, p0, Llogs/proto/wireless/performance/mobile/nano/MemoryMetric$AndroidMemoryStats;->totalMemoryMb:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 66
    :cond_11
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 67
    return-void
.end method
