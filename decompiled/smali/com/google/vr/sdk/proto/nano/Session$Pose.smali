.class public final Lcom/google/vr/sdk/proto/nano/Session$Pose;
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
    name = "Pose"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/vr/sdk/proto/nano/Session$Pose;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$Pose;


# instance fields
.field public p:[F

.field public q:[F


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 7
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 8
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$Pose;->clear()Lcom/google/vr/sdk/proto/nano/Session$Pose;

    .line 9
    return-void
.end method

.method public static emptyArray()[Lcom/google/vr/sdk/proto/nano/Session$Pose;
    .locals 2

    .prologue
    .line 1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$Pose;

    if-nez v0, :cond_1

    .line 2
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 3
    :try_start_0
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$Pose;

    if-nez v0, :cond_0

    .line 4
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/vr/sdk/proto/nano/Session$Pose;

    sput-object v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$Pose;

    .line 5
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 6
    :cond_1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$Pose;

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

.method public static parseFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$Pose;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 112
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$Pose;-><init>()V

    invoke-virtual {v0, p0}, Lcom/google/vr/sdk/proto/nano/Session$Pose;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$Pose;

    move-result-object v0

    return-object v0
.end method

.method public static parseFrom([B)Lcom/google/vr/sdk/proto/nano/Session$Pose;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException;
        }
    .end annotation

    .prologue
    .line 111
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$Pose;-><init>()V

    invoke-static {v0, p0}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;

    return-object v0
.end method


# virtual methods
.method public final clear()Lcom/google/vr/sdk/proto/nano/Session$Pose;
    .locals 1

    .prologue
    .line 10
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    .line 11
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    .line 12
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 13
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->cachedSize:I

    .line 14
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
    .line 113
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$Pose;->clone()Lcom/google/vr/sdk/proto/nano/Session$Pose;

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
    .line 114
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$Pose;->clone()Lcom/google/vr/sdk/proto/nano/Session$Pose;

    move-result-object v0

    return-object v0
.end method

.method public final clone()Lcom/google/vr/sdk/proto/nano/Session$Pose;
    .locals 2

    .prologue
    .line 15
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 19
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    array-length v1, v1

    if-lez v1, :cond_0

    .line 20
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    .line 21
    :cond_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    array-length v1, v1

    if-lez v1, :cond_1

    .line 22
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    .line 23
    :cond_1
    return-object v0

    .line 17
    :catch_0
    move-exception v0

    .line 18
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
    .line 116
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$Pose;->clone()Lcom/google/vr/sdk/proto/nano/Session$Pose;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 2

    .prologue
    .line 40
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 41
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    array-length v1, v1

    if-lez v1, :cond_0

    .line 42
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 43
    add-int/2addr v0, v1

    .line 44
    add-int/lit8 v0, v0, 0x1

    .line 46
    invoke-static {v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeRawVarint32Size(I)I

    move-result v1

    add-int/2addr v0, v1

    .line 47
    :cond_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    array-length v1, v1

    if-lez v1, :cond_1

    .line 48
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 49
    add-int/2addr v0, v1

    .line 50
    add-int/lit8 v0, v0, 0x1

    .line 52
    invoke-static {v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeRawVarint32Size(I)I

    move-result v1

    add-int/2addr v0, v1

    .line 53
    :cond_1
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
    .line 115
    invoke-virtual {p0, p1}, Lcom/google/vr/sdk/proto/nano/Session$Pose;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$Pose;

    move-result-object v0

    return-object v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$Pose;
    .locals 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 54
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 55
    sparse-switch v0, :sswitch_data_0

    .line 57
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 58
    :sswitch_0
    return-object p0

    .line 59
    :sswitch_1
    const/16 v0, 0xd

    .line 60
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 61
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    if-nez v0, :cond_2

    move v0, v1

    .line 62
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 63
    if-eqz v0, :cond_1

    .line 64
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 65
    :cond_1
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_3

    .line 66
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 67
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 68
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 61
    :cond_2
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    array-length v0, v0

    goto :goto_1

    .line 69
    :cond_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 70
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    goto :goto_0

    .line 72
    :sswitch_2
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 73
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 74
    div-int/lit8 v3, v0, 0x4

    .line 75
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    if-nez v0, :cond_5

    move v0, v1

    .line 76
    :goto_3
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 77
    if-eqz v0, :cond_4

    .line 78
    iget-object v4, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 79
    :cond_4
    :goto_4
    array-length v4, v3

    if-ge v0, v4, :cond_6

    .line 80
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 81
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 75
    :cond_5
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    array-length v0, v0

    goto :goto_3

    .line 82
    :cond_6
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    .line 83
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto :goto_0

    .line 85
    :sswitch_3
    const/16 v0, 0x15

    .line 86
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 87
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    if-nez v0, :cond_8

    move v0, v1

    .line 88
    :goto_5
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 89
    if-eqz v0, :cond_7

    .line 90
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 91
    :cond_7
    :goto_6
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_9

    .line 92
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 93
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 94
    add-int/lit8 v0, v0, 0x1

    goto :goto_6

    .line 87
    :cond_8
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    array-length v0, v0

    goto :goto_5

    .line 95
    :cond_9
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 96
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    goto/16 :goto_0

    .line 98
    :sswitch_4
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 99
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 100
    div-int/lit8 v3, v0, 0x4

    .line 101
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    if-nez v0, :cond_b

    move v0, v1

    .line 102
    :goto_7
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 103
    if-eqz v0, :cond_a

    .line 104
    iget-object v4, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 105
    :cond_a
    :goto_8
    array-length v4, v3

    if-ge v0, v4, :cond_c

    .line 106
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 107
    add-int/lit8 v0, v0, 0x1

    goto :goto_8

    .line 101
    :cond_b
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    array-length v0, v0

    goto :goto_7

    .line 108
    :cond_c
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    .line 109
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 55
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0xa -> :sswitch_2
        0xd -> :sswitch_1
        0x12 -> :sswitch_4
        0x15 -> :sswitch_3
    .end sparse-switch
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 3
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 24
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    array-length v0, v0

    if-lez v0, :cond_0

    .line 25
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    array-length v0, v0

    mul-int/lit8 v0, v0, 0x4

    .line 26
    const/16 v2, 0xa

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 27
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    move v0, v1

    .line 28
    :goto_0
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    array-length v2, v2

    if-ge v0, v2, :cond_0

    .line 29
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->q:[F

    aget v2, v2, v0

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloatNoTag(F)V

    .line 30
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 31
    :cond_0
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    if-eqz v0, :cond_1

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    array-length v0, v0

    if-lez v0, :cond_1

    .line 32
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    array-length v0, v0

    mul-int/lit8 v0, v0, 0x4

    .line 33
    const/16 v2, 0x12

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 34
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeRawVarint32(I)V

    .line 35
    :goto_1
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    array-length v0, v0

    if-ge v1, v0, :cond_1

    .line 36
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$Pose;->p:[F

    aget v0, v0, v1

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloatNoTag(F)V

    .line 37
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 38
    :cond_1
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 39
    return-void
.end method
