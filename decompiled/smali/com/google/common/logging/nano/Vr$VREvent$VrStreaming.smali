.class public final Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;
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
    name = "VrStreaming"
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;,
        Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# instance fields
.field public frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

.field public sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 2
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->clear()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    .line 3
    return-void
.end method


# virtual methods
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 4
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    .line 5
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    .line 6
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 7
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->cachedSize:I

    .line 8
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;
    .locals 4

    .prologue
    .line 9
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 13
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    if-eqz v1, :cond_0

    .line 14
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;->clone()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    .line 15
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    if-eqz v1, :cond_2

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    array-length v1, v1

    if-lez v1, :cond_2

    .line 16
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    .line 17
    const/4 v1, 0x0

    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    array-length v2, v2

    if-ge v1, v2, :cond_2

    .line 18
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    aget-object v2, v2, v1

    if-eqz v2, :cond_1

    .line 19
    iget-object v2, v0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    aget-object v3, v3, v1

    invoke-virtual {v3}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;->clone()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    move-result-object v3

    aput-object v3, v2, v1

    .line 20
    :cond_1
    add-int/lit8 v1, v1, 0x1

    goto :goto_0

    .line 11
    :catch_0
    move-exception v0

    .line 12
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1

    .line 21
    :cond_2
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
    .line 68
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->clone()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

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
    .line 69
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->clone()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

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
    .line 71
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->clone()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 5

    .prologue
    .line 32
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 33
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    if-eqz v1, :cond_0

    .line 34
    const/4 v1, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    .line 35
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 36
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    if-eqz v1, :cond_3

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    array-length v1, v1

    if-lez v1, :cond_3

    .line 37
    const/4 v1, 0x0

    move v4, v1

    move v1, v0

    move v0, v4

    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    array-length v2, v2

    if-ge v0, v2, :cond_2

    .line 38
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    aget-object v2, v2, v0

    .line 39
    if-eqz v2, :cond_1

    .line 40
    const/4 v3, 0x2

    .line 41
    invoke-static {v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v2

    add-int/2addr v1, v2

    .line 42
    :cond_1
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    :cond_2
    move v0, v1

    .line 43
    :cond_3
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 44
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 45
    sparse-switch v0, :sswitch_data_0

    .line 47
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 48
    :sswitch_0
    return-object p0

    .line 49
    :sswitch_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    if-nez v0, :cond_1

    .line 50
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    .line 51
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 53
    :sswitch_2
    const/16 v0, 0x12

    .line 54
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 55
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    if-nez v0, :cond_3

    move v0, v1

    .line 56
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    .line 57
    if-eqz v0, :cond_2

    .line 58
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 59
    :cond_2
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_4

    .line 60
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;-><init>()V

    aput-object v3, v2, v0

    .line 61
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 62
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 63
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 55
    :cond_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    array-length v0, v0

    goto :goto_1

    .line 64
    :cond_4
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;-><init>()V

    aput-object v3, v2, v0

    .line 65
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 66
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    goto :goto_0

    .line 45
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0xa -> :sswitch_1
        0x12 -> :sswitch_2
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
    .line 70
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    move-result-object v0

    return-object v0
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 3
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 22
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    if-eqz v0, :cond_0

    .line 23
    const/4 v0, 0x1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->sessionInfo:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$SessionInfo;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 24
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    if-eqz v0, :cond_2

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    array-length v0, v0

    if-lez v0, :cond_2

    .line 25
    const/4 v0, 0x0

    :goto_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    array-length v1, v1

    if-ge v0, v1, :cond_2

    .line 26
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->frame:[Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming$Frame;

    aget-object v1, v1, v0

    .line 27
    if-eqz v1, :cond_1

    .line 28
    const/4 v2, 0x2

    invoke-virtual {p1, v2, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 29
    :cond_1
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 30
    :cond_2
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 31
    return-void
.end method
