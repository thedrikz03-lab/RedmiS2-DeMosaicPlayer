.class public final Lcom/google/common/logging/nano/Vr$VREvent$Eva;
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
    name = "Eva"
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$VideoInfo;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$Resolution;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent$Eva;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# instance fields
.field public bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

.field public cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

.field public cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

.field public capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

.field public fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

.field public pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

.field public view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 2
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->clear()Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    .line 3
    return-void
.end method


# virtual methods
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent$Eva;
    .locals 1

    .prologue
    const/4 v0, 0x0

    .line 4
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    .line 5
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    .line 6
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    .line 7
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    .line 8
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    .line 9
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    .line 10
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    .line 11
    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 12
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cachedSize:I

    .line 13
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva;
    .locals 2

    .prologue
    .line 14
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 18
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    if-eqz v1, :cond_0

    .line 19
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    .line 20
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    if-eqz v1, :cond_1

    .line 21
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    .line 22
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    if-eqz v1, :cond_2

    .line 23
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    .line 24
    :cond_2
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    if-eqz v1, :cond_3

    .line 25
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    .line 26
    :cond_3
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    if-eqz v1, :cond_4

    .line 27
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    .line 28
    :cond_4
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    if-eqz v1, :cond_5

    .line 29
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    .line 30
    :cond_5
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    if-eqz v1, :cond_6

    .line 31
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    .line 32
    :cond_6
    return-object v0

    .line 16
    :catch_0
    move-exception v0

    .line 17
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
    .line 105
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva;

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
    .line 106
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva;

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
    .line 108
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 3

    .prologue
    .line 49
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 50
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    if-eqz v1, :cond_0

    .line 51
    const/4 v1, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    .line 52
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 53
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    if-eqz v1, :cond_1

    .line 54
    const/4 v1, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    .line 55
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 56
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    if-eqz v1, :cond_2

    .line 57
    const/4 v1, 0x3

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    .line 58
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 59
    :cond_2
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    if-eqz v1, :cond_3

    .line 60
    const/4 v1, 0x4

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    .line 61
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 62
    :cond_3
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    if-eqz v1, :cond_4

    .line 63
    const/4 v1, 0x5

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    .line 64
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 65
    :cond_4
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    if-eqz v1, :cond_5

    .line 66
    const/4 v1, 0x6

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    .line 67
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 68
    :cond_5
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    if-eqz v1, :cond_6

    .line 69
    const/4 v1, 0x7

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    .line 70
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 71
    :cond_6
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$Eva;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 72
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 73
    sparse-switch v0, :sswitch_data_0

    .line 75
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 76
    :sswitch_0
    return-object p0

    .line 77
    :sswitch_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    if-nez v0, :cond_1

    .line 78
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    .line 79
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 81
    :sswitch_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    if-nez v0, :cond_2

    .line 82
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    .line 83
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 85
    :sswitch_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    if-nez v0, :cond_3

    .line 86
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    .line 87
    :cond_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 89
    :sswitch_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    if-nez v0, :cond_4

    .line 90
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    .line 91
    :cond_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 93
    :sswitch_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    if-nez v0, :cond_5

    .line 94
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    .line 95
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 97
    :sswitch_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    if-nez v0, :cond_6

    .line 98
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    .line 99
    :cond_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 101
    :sswitch_7
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    if-nez v0, :cond_7

    .line 102
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    .line 103
    :cond_7
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 73
    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0xa -> :sswitch_1
        0x12 -> :sswitch_2
        0x1a -> :sswitch_3
        0x22 -> :sswitch_4
        0x2a -> :sswitch_5
        0x32 -> :sswitch_6
        0x3a -> :sswitch_7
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
    .line 107
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$Eva;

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
    .line 33
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    if-eqz v0, :cond_0

    .line 34
    const/4 v0, 0x1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraType:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraInfo;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 35
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    if-eqz v0, :cond_1

    .line 36
    const/4 v0, 0x2

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->capture:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Capture;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 37
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    if-eqz v0, :cond_2

    .line 38
    const/4 v0, 0x3

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->pairing:Lcom/google/common/logging/nano/Vr$VREvent$Eva$Pairing;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 39
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    if-eqz v0, :cond_3

    .line 40
    const/4 v0, 0x4

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->fileTransfer:Lcom/google/common/logging/nano/Vr$VREvent$Eva$FileTransfer;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 41
    :cond_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    if-eqz v0, :cond_4

    .line 42
    const/4 v0, 0x5

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->view:Lcom/google/common/logging/nano/Vr$VREvent$Eva$View;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 43
    :cond_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    if-eqz v0, :cond_5

    .line 44
    const/4 v0, 0x6

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->cameraStatus:Lcom/google/common/logging/nano/Vr$VREvent$Eva$CameraStatus;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 45
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    if-eqz v0, :cond_6

    .line 46
    const/4 v0, 0x7

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->bluetoothSession:Lcom/google/common/logging/nano/Vr$VREvent$Eva$BluetoothSession;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 47
    :cond_6
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 48
    return-void
.end method
