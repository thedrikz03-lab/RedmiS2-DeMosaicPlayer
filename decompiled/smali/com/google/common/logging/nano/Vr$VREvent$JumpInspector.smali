.class public final Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;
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
    name = "JumpInspector"
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$ImagePlaybackDetails;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$VideoPlaybackDetails;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$SphericalMetadata;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$Resolution;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$AudioDetails;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$ImageDetails;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$VideoDetails;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# instance fields
.field public mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

.field public pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

.field public playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 2
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->clear()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    .line 3
    return-void
.end method


# virtual methods
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;
    .locals 1

    .prologue
    const/4 v0, 0x0

    .line 4
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    .line 5
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    .line 6
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    .line 7
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 8
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->cachedSize:I

    .line 9
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;
    .locals 2

    .prologue
    .line 10
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 14
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    if-eqz v1, :cond_0

    .line 15
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;->clone()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    .line 16
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    if-eqz v1, :cond_1

    .line 17
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;->clone()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    .line 18
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    if-eqz v1, :cond_2

    .line 19
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;->clone()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    .line 20
    :cond_2
    return-object v0

    .line 12
    :catch_0
    move-exception v0

    .line 13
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
    .line 57
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->clone()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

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
    .line 58
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->clone()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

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
    .line 60
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->clone()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 3

    .prologue
    .line 29
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 30
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    if-eqz v1, :cond_0

    .line 31
    const/4 v1, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    .line 32
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 33
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    if-eqz v1, :cond_1

    .line 34
    const/4 v1, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    .line 35
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 36
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    if-eqz v1, :cond_2

    .line 37
    const/4 v1, 0x3

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    .line 38
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 39
    :cond_2
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 40
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 41
    sparse-switch v0, :sswitch_data_0

    .line 43
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 44
    :sswitch_0
    return-object p0

    .line 45
    :sswitch_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    if-nez v0, :cond_1

    .line 46
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    .line 47
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 49
    :sswitch_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    if-nez v0, :cond_2

    .line 50
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    .line 51
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 53
    :sswitch_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    if-nez v0, :cond_3

    .line 54
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    .line 55
    :cond_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 41
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0xa -> :sswitch_1
        0x12 -> :sswitch_2
        0x1a -> :sswitch_3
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
    .line 59
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    move-result-object v0

    return-object v0
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 21
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    if-eqz v0, :cond_0

    .line 22
    const/4 v0, 0x1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->mediaDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$MediaDetails;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 23
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    if-eqz v0, :cond_1

    .line 24
    const/4 v0, 0x2

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->playbackDetails:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PlaybackDetails;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 25
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    if-eqz v0, :cond_2

    .line 26
    const/4 v0, 0x3

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->pickerEvent:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector$PickerDetails;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 27
    :cond_2
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 28
    return-void
.end method
