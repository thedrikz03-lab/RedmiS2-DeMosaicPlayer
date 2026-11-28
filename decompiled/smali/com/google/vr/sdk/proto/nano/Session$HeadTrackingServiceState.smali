.class public final Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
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
    name = "HeadTrackingServiceState"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;


# instance fields
.field private applyDisplayFromSensorRotation_:Z

.field private bitField0_:I

.field private defaultFloorHeight_:F

.field public recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

.field public safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 23
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 24
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->clear()Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    .line 25
    return-void
.end method

.method public static emptyArray()[Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 2

    .prologue
    .line 1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    if-nez v0, :cond_1

    .line 2
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 3
    :try_start_0
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    if-nez v0, :cond_0

    .line 4
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    sput-object v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    .line 5
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 6
    :cond_1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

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

.method public static parseFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 87
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;-><init>()V

    invoke-virtual {v0, p0}, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    move-result-object v0

    return-object v0
.end method

.method public static parseFrom([B)Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException;
        }
    .end annotation

    .prologue
    .line 86
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;-><init>()V

    invoke-static {v0, p0}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    return-object v0
.end method


# virtual methods
.method public final clear()Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 26
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    .line 27
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->applyDisplayFromSensorRotation_:Z

    .line 28
    iput-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    .line 29
    iput-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    .line 30
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->defaultFloorHeight_:F

    .line 31
    iput-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 32
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->cachedSize:I

    .line 33
    return-object p0
.end method

.method public final clearApplyDisplayFromSensorRotation()Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 1

    .prologue
    .line 9
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->applyDisplayFromSensorRotation_:Z

    .line 10
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    and-int/lit8 v0, v0, -0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    .line 11
    return-object p0
.end method

.method public final clearDefaultFloorHeight()Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 1

    .prologue
    .line 17
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->defaultFloorHeight_:F

    .line 18
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    and-int/lit8 v0, v0, -0x3

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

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
    .line 88
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->clone()Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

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
    .line 89
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->clone()Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    move-result-object v0

    return-object v0
.end method

.method public final clone()Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 2

    .prologue
    .line 34
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 38
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    if-eqz v1, :cond_0

    .line 39
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    invoke-virtual {v1}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->clone()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    move-result-object v1

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    .line 40
    :cond_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    if-eqz v1, :cond_1

    .line 41
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    invoke-virtual {v1}, Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;->clone()Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    move-result-object v1

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    .line 42
    :cond_1
    return-object v0

    .line 36
    :catch_0
    move-exception v0

    .line 37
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
    .line 91
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->clone()Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 3

    .prologue
    .line 53
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 54
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    and-int/lit8 v1, v1, 0x1

    if-eqz v1, :cond_0

    .line 55
    const/4 v1, 0x1

    iget-boolean v2, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->applyDisplayFromSensorRotation_:Z

    .line 56
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeBoolSize(IZ)I

    move-result v1

    add-int/2addr v0, v1

    .line 57
    :cond_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    if-eqz v1, :cond_1

    .line 58
    const/4 v1, 0x2

    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    .line 59
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 60
    :cond_1
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    if-eqz v1, :cond_2

    .line 61
    const/4 v1, 0x3

    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    .line 62
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 63
    :cond_2
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    and-int/lit8 v1, v1, 0x2

    if-eqz v1, :cond_3

    .line 64
    const/4 v1, 0x4

    iget v2, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->defaultFloorHeight_:F

    .line 65
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeFloatSize(IF)I

    move-result v1

    add-int/2addr v0, v1

    .line 66
    :cond_3
    return v0
.end method

.method public final getApplyDisplayFromSensorRotation()Z
    .locals 1

    .prologue
    .line 7
    iget-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->applyDisplayFromSensorRotation_:Z

    return v0
.end method

.method public final getDefaultFloorHeight()F
    .locals 1

    .prologue
    .line 15
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->defaultFloorHeight_:F

    return v0
.end method

.method public final hasApplyDisplayFromSensorRotation()Z
    .locals 1

    .prologue
    .line 8
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasDefaultFloorHeight()Z
    .locals 1

    .prologue
    .line 16
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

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
    .line 90
    invoke-virtual {p0, p1}, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;

    move-result-object v0

    return-object v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 67
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 68
    sparse-switch v0, :sswitch_data_0

    .line 70
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 71
    :sswitch_0
    return-object p0

    .line 72
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readBool()Z

    move-result v0

    iput-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->applyDisplayFromSensorRotation_:Z

    .line 73
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    goto :goto_0

    .line 75
    :sswitch_2
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    if-nez v0, :cond_1

    .line 76
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;-><init>()V

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    .line 77
    :cond_1
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 79
    :sswitch_3
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    if-nez v0, :cond_2

    .line 80
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;-><init>()V

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    .line 81
    :cond_2
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 83
    :sswitch_4
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->defaultFloorHeight_:F

    .line 84
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    goto :goto_0

    .line 68
    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x12 -> :sswitch_2
        0x1a -> :sswitch_3
        0x25 -> :sswitch_4
    .end sparse-switch
.end method

.method public final setApplyDisplayFromSensorRotation(Z)Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 1

    .prologue
    .line 12
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    .line 13
    iput-boolean p1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->applyDisplayFromSensorRotation_:Z

    .line 14
    return-object p0
.end method

.method public final setDefaultFloorHeight(F)Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;
    .locals 1

    .prologue
    .line 20
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    .line 21
    iput p1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->defaultFloorHeight_:F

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
    .line 43
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    .line 44
    const/4 v0, 0x1

    iget-boolean v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->applyDisplayFromSensorRotation_:Z

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeBool(IZ)V

    .line 45
    :cond_0
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    if-eqz v0, :cond_1

    .line 46
    const/4 v0, 0x2

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->recenteredState:Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 47
    :cond_1
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    if-eqz v0, :cond_2

    .line 48
    const/4 v0, 0x3

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->safeRegionState:Lcom/google/vr/sdk/proto/nano/Session$SafeRegionState;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 49
    :cond_2
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->bitField0_:I

    and-int/lit8 v0, v0, 0x2

    if-eqz v0, :cond_3

    .line 50
    const/4 v0, 0x4

    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;->defaultFloorHeight_:F

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 51
    :cond_3
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 52
    return-void
.end method
