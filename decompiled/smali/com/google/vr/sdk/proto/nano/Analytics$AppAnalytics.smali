.class public final Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/sdk/proto/nano/Analytics;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "AppAnalytics"
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;


# instance fields
.field private bitField0_:I

.field private fps_:F

.field public submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 15
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 16
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->clear()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    .line 17
    return-void
.end method

.method public static emptyArray()[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    .locals 2

    .prologue
    .line 1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    if-nez v0, :cond_1

    .line 2
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 3
    :try_start_0
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    if-nez v0, :cond_0

    .line 4
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    sput-object v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    .line 5
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 6
    :cond_1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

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

.method public static parseFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 81
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;-><init>()V

    invoke-virtual {v0, p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    move-result-object v0

    return-object v0
.end method

.method public static parseFrom([B)Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException;
        }
    .end annotation

    .prologue
    .line 80
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;-><init>()V

    invoke-static {v0, p0}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    return-object v0
.end method


# virtual methods
.method public final clear()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    .locals 1

    .prologue
    .line 18
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    .line 19
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->fps_:F

    .line 20
    invoke-static {}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;->emptyArray()[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    .line 21
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 22
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->cachedSize:I

    .line 23
    return-object p0
.end method

.method public final clearFps()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    .locals 1

    .prologue
    .line 9
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->fps_:F

    .line 10
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    and-int/lit8 v0, v0, -0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    .line 11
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
    .line 82
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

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
    .line 83
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    move-result-object v0

    return-object v0
.end method

.method public final clone()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    .locals 4

    .prologue
    .line 24
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 28
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    array-length v1, v1

    if-lez v1, :cond_1

    .line 29
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    .line 30
    const/4 v1, 0x0

    :goto_0
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    array-length v2, v2

    if-ge v1, v2, :cond_1

    .line 31
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    aget-object v2, v2, v1

    if-eqz v2, :cond_0

    .line 32
    iget-object v2, v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    aget-object v3, v3, v1

    invoke-virtual {v3}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    move-result-object v3

    aput-object v3, v2, v1

    .line 33
    :cond_0
    add-int/lit8 v1, v1, 0x1

    goto :goto_0

    .line 26
    :catch_0
    move-exception v0

    .line 27
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1

    .line 34
    :cond_1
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
    .line 85
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 5

    .prologue
    .line 45
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 46
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    and-int/lit8 v1, v1, 0x1

    if-eqz v1, :cond_0

    .line 47
    const/4 v1, 0x1

    iget v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->fps_:F

    .line 48
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeFloatSize(IF)I

    move-result v1

    add-int/2addr v0, v1

    .line 49
    :cond_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    if-eqz v1, :cond_3

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    array-length v1, v1

    if-lez v1, :cond_3

    .line 50
    const/4 v1, 0x0

    move v4, v1

    move v1, v0

    move v0, v4

    :goto_0
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    array-length v2, v2

    if-ge v0, v2, :cond_2

    .line 51
    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    aget-object v2, v2, v0

    .line 52
    if-eqz v2, :cond_1

    .line 53
    const/4 v3, 0x2

    .line 54
    invoke-static {v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v2

    add-int/2addr v1, v2

    .line 55
    :cond_1
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    :cond_2
    move v0, v1

    .line 56
    :cond_3
    return v0
.end method

.method public final getFps()F
    .locals 1

    .prologue
    .line 7
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->fps_:F

    return v0
.end method

.method public final hasFps()Z
    .locals 1

    .prologue
    .line 8
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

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
    .line 84
    invoke-virtual {p0, p1}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    move-result-object v0

    return-object v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 57
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 58
    sparse-switch v0, :sswitch_data_0

    .line 60
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 61
    :sswitch_0
    return-object p0

    .line 62
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->fps_:F

    .line 63
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    goto :goto_0

    .line 65
    :sswitch_2
    const/16 v0, 0x12

    .line 66
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 67
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    if-nez v0, :cond_2

    move v0, v1

    .line 68
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    .line 69
    if-eqz v0, :cond_1

    .line 70
    iget-object v3, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 71
    :cond_1
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_3

    .line 72
    new-instance v3, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    invoke-direct {v3}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;-><init>()V

    aput-object v3, v2, v0

    .line 73
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 74
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 75
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 67
    :cond_2
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    array-length v0, v0

    goto :goto_1

    .line 76
    :cond_3
    new-instance v3, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    invoke-direct {v3}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;-><init>()V

    aput-object v3, v2, v0

    .line 77
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 78
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    goto :goto_0

    .line 58
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0xd -> :sswitch_1
        0x12 -> :sswitch_2
    .end sparse-switch
.end method

.method public final setFps(F)Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;
    .locals 1

    .prologue
    .line 12
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    .line 13
    iput p1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->fps_:F

    .line 14
    return-object p0
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 3
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 35
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    .line 36
    const/4 v0, 0x1

    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->fps_:F

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 37
    :cond_0
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    if-eqz v0, :cond_2

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    array-length v0, v0

    if-lez v0, :cond_2

    .line 38
    const/4 v0, 0x0

    :goto_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    array-length v1, v1

    if-ge v0, v1, :cond_2

    .line 39
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->submitStatus:[Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics$SubmitStatus;

    aget-object v1, v1, v0

    .line 40
    if-eqz v1, :cond_1

    .line 41
    const/4 v2, 0x2

    invoke-virtual {p1, v2, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 42
    :cond_1
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 43
    :cond_2
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 44
    return-void
.end method
