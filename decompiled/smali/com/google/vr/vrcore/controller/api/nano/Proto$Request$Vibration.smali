.class public final Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "Vibration"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;


# instance fields
.field private bitField0_:I

.field private durationMs_:I

.field private frequencyHz_:I

.field private volumePercentage_:I


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 31
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 32
    invoke-virtual {p0}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->clear()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    .line 33
    return-void
.end method

.method public static emptyArray()[Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 2

    .prologue
    .line 1
    sget-object v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->_emptyArray:[Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    if-nez v0, :cond_1

    .line 2
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 3
    :try_start_0
    sget-object v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->_emptyArray:[Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    if-nez v0, :cond_0

    .line 4
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    sput-object v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->_emptyArray:[Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    .line 5
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 6
    :cond_1
    sget-object v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->_emptyArray:[Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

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

.method public static parseFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 80
    new-instance v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    invoke-direct {v0}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;-><init>()V

    invoke-virtual {v0, p0}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    move-result-object v0

    return-object v0
.end method

.method public static parseFrom([B)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException;
        }
    .end annotation

    .prologue
    .line 79
    new-instance v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    invoke-direct {v0}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;-><init>()V

    invoke-static {v0, p0}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    return-object v0
.end method


# virtual methods
.method public final clear()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1

    .prologue
    const/4 v0, 0x0

    .line 34
    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    .line 35
    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->frequencyHz_:I

    .line 36
    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->volumePercentage_:I

    .line 37
    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->durationMs_:I

    .line 38
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 39
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->cachedSize:I

    .line 40
    return-object p0
.end method

.method public final clearDurationMs()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1

    .prologue
    .line 25
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->durationMs_:I

    .line 26
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, -0x5

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    .line 27
    return-object p0
.end method

.method public final clearFrequencyHz()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1

    .prologue
    .line 9
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->frequencyHz_:I

    .line 10
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, -0x2

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    .line 11
    return-object p0
.end method

.method public final clearVolumePercentage()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1

    .prologue
    .line 17
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->volumePercentage_:I

    .line 18
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, -0x3

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    .line 19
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
    .line 81
    invoke-virtual {p0}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->clone()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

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
    .line 82
    invoke-virtual {p0}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->clone()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    move-result-object v0

    return-object v0
.end method

.method public final clone()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 2

    .prologue
    .line 41
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 45
    return-object v0

    .line 43
    :catch_0
    move-exception v0

    .line 44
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
    .line 84
    invoke-virtual {p0}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->clone()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 3

    .prologue
    .line 54
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 55
    iget v1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v1, v1, 0x1

    if-eqz v1, :cond_0

    .line 56
    const/4 v1, 0x1

    iget v2, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->frequencyHz_:I

    .line 57
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 58
    :cond_0
    iget v1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v1, v1, 0x2

    if-eqz v1, :cond_1

    .line 59
    const/4 v1, 0x2

    iget v2, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->volumePercentage_:I

    .line 60
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 61
    :cond_1
    iget v1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v1, v1, 0x4

    if-eqz v1, :cond_2

    .line 62
    const/4 v1, 0x3

    iget v2, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->durationMs_:I

    .line 63
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 64
    :cond_2
    return v0
.end method

.method public final getDurationMs()I
    .locals 1

    .prologue
    .line 23
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->durationMs_:I

    return v0
.end method

.method public final getFrequencyHz()I
    .locals 1

    .prologue
    .line 7
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->frequencyHz_:I

    return v0
.end method

.method public final getVolumePercentage()I
    .locals 1

    .prologue
    .line 15
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->volumePercentage_:I

    return v0
.end method

.method public final hasDurationMs()Z
    .locals 1

    .prologue
    .line 24
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, 0x4

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasFrequencyHz()Z
    .locals 1

    .prologue
    .line 8
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasVolumePercentage()Z
    .locals 1

    .prologue
    .line 16
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, 0x2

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
    .line 83
    invoke-virtual {p0, p1}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    move-result-object v0

    return-object v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 65
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 66
    sparse-switch v0, :sswitch_data_0

    .line 68
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 69
    :sswitch_0
    return-object p0

    .line 70
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->frequencyHz_:I

    .line 71
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    goto :goto_0

    .line 73
    :sswitch_2
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->volumePercentage_:I

    .line 74
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    goto :goto_0

    .line 76
    :sswitch_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->durationMs_:I

    .line 77
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    or-int/lit8 v0, v0, 0x4

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    goto :goto_0

    .line 66
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x10 -> :sswitch_2
        0x18 -> :sswitch_3
    .end sparse-switch
.end method

.method public final setDurationMs(I)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1

    .prologue
    .line 28
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    or-int/lit8 v0, v0, 0x4

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    .line 29
    iput p1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->durationMs_:I

    .line 30
    return-object p0
.end method

.method public final setFrequencyHz(I)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1

    .prologue
    .line 12
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    .line 13
    iput p1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->frequencyHz_:I

    .line 14
    return-object p0
.end method

.method public final setVolumePercentage(I)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;
    .locals 1

    .prologue
    .line 20
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    .line 21
    iput p1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->volumePercentage_:I

    .line 22
    return-object p0
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 46
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    .line 47
    const/4 v0, 0x1

    iget v1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->frequencyHz_:I

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 48
    :cond_0
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, 0x2

    if-eqz v0, :cond_1

    .line 49
    const/4 v0, 0x2

    iget v1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->volumePercentage_:I

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 50
    :cond_1
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->bitField0_:I

    and-int/lit8 v0, v0, 0x4

    if-eqz v0, :cond_2

    .line 51
    const/4 v0, 0x3

    iget v1, p0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->durationMs_:I

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 52
    :cond_2
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 53
    return-void
.end method
