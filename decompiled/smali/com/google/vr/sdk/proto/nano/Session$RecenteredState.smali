.class public final Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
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
    name = "RecenteredState"
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/sdk/proto/nano/Session$RecenteredState$Type;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;


# instance fields
.field private applyDisplayFromSensorRotation_:Z

.field private bitField0_:I

.field public headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

.field private timestampNs_:J

.field private type_:I


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 38
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 39
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->clear()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    .line 40
    return-void
.end method

.method public static checkTypeOrThrow(I)I
    .locals 3
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/vr/sdk/proto/nano/Session$RecenteredState$Type;
    .end annotation

    .prologue
    .line 1
    packed-switch p0, :pswitch_data_0

    .line 3
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const/16 v1, 0x24

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v1}, Ljava/lang/StringBuilder;-><init>(I)V

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, " is not a valid enum Type"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 2
    :pswitch_0
    return p0

    .line 1
    nop

    :pswitch_data_0
    .packed-switch 0x0
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_0
    .end packed-switch
.end method

.method public static checkTypeOrThrow([I)[I
    .locals 3
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/vr/sdk/proto/nano/Session$RecenteredState$Type;
    .end annotation

    .prologue
    .line 4
    array-length v1, p0

    const/4 v0, 0x0

    :goto_0
    if-ge v0, v1, :cond_0

    aget v2, p0, v0

    .line 5
    invoke-static {v2}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->checkTypeOrThrow(I)I

    .line 6
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 7
    :cond_0
    return-object p0
.end method

.method public static emptyArray()[Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 2

    .prologue
    .line 8
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    if-nez v0, :cond_1

    .line 9
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 10
    :try_start_0
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    if-nez v0, :cond_0

    .line 11
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    sput-object v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    .line 12
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 13
    :cond_1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    return-object v0

    .line 12
    :catchall_0
    move-exception v0

    :try_start_1
    monitor-exit v1
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v0
.end method

.method public static parseFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 105
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;-><init>()V

    invoke-virtual {v0, p0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    move-result-object v0

    return-object v0
.end method

.method public static parseFrom([B)Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException;
        }
    .end annotation

    .prologue
    .line 104
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;-><init>()V

    invoke-static {v0, p0}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    return-object v0
.end method


# virtual methods
.method public final clear()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 4

    .prologue
    const/4 v3, 0x0

    const/4 v2, 0x0

    .line 41
    iput v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    .line 42
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->timestampNs_:J

    .line 43
    iput v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->type_:I

    .line 44
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    .line 45
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->applyDisplayFromSensorRotation_:Z

    .line 46
    iput-object v3, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 47
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->cachedSize:I

    .line 48
    return-object p0
.end method

.method public final clearApplyDisplayFromSensorRotation()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 1

    .prologue
    .line 32
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->applyDisplayFromSensorRotation_:Z

    .line 33
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v0, v0, -0x5

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    .line 34
    return-object p0
.end method

.method public final clearTimestampNs()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 2

    .prologue
    .line 16
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->timestampNs_:J

    .line 17
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v0, v0, -0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    .line 18
    return-object p0
.end method

.method public final clearType()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 1

    .prologue
    .line 27
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v0, v0, -0x3

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    .line 28
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->type_:I

    .line 29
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
    .line 106
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->clone()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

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
    .line 107
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->clone()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    move-result-object v0

    return-object v0
.end method

.method public final clone()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 2

    .prologue
    .line 49
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 53
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    if-eqz v1, :cond_0

    .line 54
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    invoke-virtual {v1}, Lcom/google/vr/sdk/proto/nano/Session$Pose;->clone()Lcom/google/vr/sdk/proto/nano/Session$Pose;

    move-result-object v1

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    .line 55
    :cond_0
    return-object v0

    .line 51
    :catch_0
    move-exception v0

    .line 52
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
    .line 109
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->clone()Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 4

    .prologue
    .line 66
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 67
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v1, v1, 0x1

    if-eqz v1, :cond_0

    .line 68
    const/4 v1, 0x1

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->timestampNs_:J

    .line 69
    invoke-static {v1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt64Size(IJ)I

    move-result v1

    add-int/2addr v0, v1

    .line 70
    :cond_0
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v1, v1, 0x2

    if-eqz v1, :cond_1

    .line 71
    const/4 v1, 0x2

    iget v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->type_:I

    .line 72
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 73
    :cond_1
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    if-eqz v1, :cond_2

    .line 74
    const/4 v1, 0x3

    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    .line 75
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 76
    :cond_2
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v1, v1, 0x4

    if-eqz v1, :cond_3

    .line 77
    const/4 v1, 0x4

    iget-boolean v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->applyDisplayFromSensorRotation_:Z

    .line 78
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeBoolSize(IZ)I

    move-result v1

    add-int/2addr v0, v1

    .line 79
    :cond_3
    return v0
.end method

.method public final getApplyDisplayFromSensorRotation()Z
    .locals 1

    .prologue
    .line 30
    iget-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->applyDisplayFromSensorRotation_:Z

    return v0
.end method

.method public final getTimestampNs()J
    .locals 2

    .prologue
    .line 14
    iget-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->timestampNs_:J

    return-wide v0
.end method

.method public final getType()I
    .locals 1
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/vr/sdk/proto/nano/Session$RecenteredState$Type;
    .end annotation

    .prologue
    .line 22
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->type_:I

    return v0
.end method

.method public final hasApplyDisplayFromSensorRotation()Z
    .locals 1

    .prologue
    .line 31
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v0, v0, 0x4

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasTimestampNs()Z
    .locals 1

    .prologue
    .line 15
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final hasType()Z
    .locals 1

    .prologue
    .line 26
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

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
    .line 108
    invoke-virtual {p0, p1}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;

    move-result-object v0

    return-object v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 3
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 80
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 81
    sparse-switch v0, :sswitch_data_0

    .line 83
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 84
    :sswitch_0
    return-object p0

    .line 85
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt64()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->timestampNs_:J

    .line 86
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    goto :goto_0

    .line 88
    :sswitch_2
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    or-int/lit8 v1, v1, 0x2

    iput v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    .line 89
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->getPosition()I

    move-result v1

    .line 90
    :try_start_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v2

    invoke-static {v2}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->checkTypeOrThrow(I)I

    move-result v2

    iput v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->type_:I

    .line 91
    iget v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    or-int/lit8 v2, v2, 0x2

    iput v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I
    :try_end_0
    .catch Ljava/lang/IllegalArgumentException; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_0

    .line 94
    :catch_0
    move-exception v2

    invoke-virtual {p1, v1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->rewindToPosition(I)V

    .line 95
    invoke-virtual {p0, p1, v0}, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    goto :goto_0

    .line 97
    :sswitch_3
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    if-nez v0, :cond_1

    .line 98
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Session$Pose;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Session$Pose;-><init>()V

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    .line 99
    :cond_1
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 101
    :sswitch_4
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readBool()Z

    move-result v0

    iput-boolean v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->applyDisplayFromSensorRotation_:Z

    .line 102
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    or-int/lit8 v0, v0, 0x4

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    goto :goto_0

    .line 81
    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x10 -> :sswitch_2
        0x1a -> :sswitch_3
        0x20 -> :sswitch_4
    .end sparse-switch
.end method

.method public final setApplyDisplayFromSensorRotation(Z)Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 1

    .prologue
    .line 35
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    or-int/lit8 v0, v0, 0x4

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    .line 36
    iput-boolean p1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->applyDisplayFromSensorRotation_:Z

    .line 37
    return-object p0
.end method

.method public final setTimestampNs(J)Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 1

    .prologue
    .line 19
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    .line 20
    iput-wide p1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->timestampNs_:J

    .line 21
    return-object p0
.end method

.method public final setType(I)Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;
    .locals 1
    .param p1    # I
        .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
            legacy = false
            value = Lcom/google/vr/sdk/proto/nano/Session$RecenteredState$Type;
        .end annotation
    .end param

    .prologue
    .line 23
    iput p1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->type_:I

    .line 24
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    .line 25
    return-object p0
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 56
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    .line 57
    const/4 v0, 0x1

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->timestampNs_:J

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt64(IJ)V

    .line 58
    :cond_0
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v0, v0, 0x2

    if-eqz v0, :cond_1

    .line 59
    const/4 v0, 0x2

    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->type_:I

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 60
    :cond_1
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    if-eqz v0, :cond_2

    .line 61
    const/4 v0, 0x3

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->headRecenterPoseInTrackingSpace:Lcom/google/vr/sdk/proto/nano/Session$Pose;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 62
    :cond_2
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->bitField0_:I

    and-int/lit8 v0, v0, 0x4

    if-eqz v0, :cond_3

    .line 63
    const/4 v0, 0x4

    iget-boolean v1, p0, Lcom/google/vr/sdk/proto/nano/Session$RecenteredState;->applyDisplayFromSensorRotation_:Z

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeBool(IZ)V

    .line 64
    :cond_3
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 65
    return-void
.end method
