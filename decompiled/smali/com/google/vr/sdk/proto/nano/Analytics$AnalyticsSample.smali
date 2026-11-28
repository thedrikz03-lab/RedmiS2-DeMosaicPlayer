.class public final Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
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
    name = "AnalyticsSample"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# static fields
.field private static volatile _emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;


# instance fields
.field public appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

.field public asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

.field private bitField0_:I

.field private timestampNanoseconds_:J


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 15
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 16
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->clear()Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    .line 17
    return-void
.end method

.method public static emptyArray()[Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    .locals 2

    .prologue
    .line 1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    if-nez v0, :cond_1

    .line 2
    sget-object v1, Lcom/google/protobuf/nano/InternalNano;->LAZY_INIT_LOCK:Ljava/lang/Object;

    monitor-enter v1

    .line 3
    :try_start_0
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    if-nez v0, :cond_0

    .line 4
    const/4 v0, 0x0

    new-array v0, v0, [Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    sput-object v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    .line 5
    :cond_0
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 6
    :cond_1
    sget-object v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->_emptyArray:[Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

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

.method public static parseFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 70
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;-><init>()V

    invoke-virtual {v0, p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    move-result-object v0

    return-object v0
.end method

.method public static parseFrom([B)Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException;
        }
    .end annotation

    .prologue
    .line 69
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;-><init>()V

    invoke-static {v0, p0}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    return-object v0
.end method


# virtual methods
.method public final clear()Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 18
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

    .line 19
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->timestampNanoseconds_:J

    .line 20
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    .line 21
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    .line 22
    iput-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 23
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->cachedSize:I

    .line 24
    return-object p0
.end method

.method public final clearTimestampNanoseconds()Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    .locals 2

    .prologue
    .line 9
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->timestampNanoseconds_:J

    .line 10
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

    and-int/lit8 v0, v0, -0x2

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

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
    .line 71
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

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
    .line 72
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    move-result-object v0

    return-object v0
.end method

.method public final clone()Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    .locals 2

    .prologue
    .line 25
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 29
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    if-eqz v1, :cond_0

    .line 30
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    invoke-virtual {v1}, Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    move-result-object v1

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    .line 31
    :cond_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    if-eqz v1, :cond_1

    .line 32
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    invoke-virtual {v1}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    move-result-object v1

    iput-object v1, v0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    .line 33
    :cond_1
    return-object v0

    .line 27
    :catch_0
    move-exception v0

    .line 28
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
    .line 74
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->clone()Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 4

    .prologue
    .line 42
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 43
    iget v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

    and-int/lit8 v1, v1, 0x1

    if-eqz v1, :cond_0

    .line 44
    const/4 v1, 0x1

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->timestampNanoseconds_:J

    .line 45
    invoke-static {v1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt64Size(IJ)I

    move-result v1

    add-int/2addr v0, v1

    .line 46
    :cond_0
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    if-eqz v1, :cond_1

    .line 47
    const/4 v1, 0x2

    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    .line 48
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 49
    :cond_1
    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    if-eqz v1, :cond_2

    .line 50
    const/4 v1, 0x3

    iget-object v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    .line 51
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 52
    :cond_2
    return v0
.end method

.method public final getTimestampNanoseconds()J
    .locals 2

    .prologue
    .line 7
    iget-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->timestampNanoseconds_:J

    return-wide v0
.end method

.method public final hasTimestampNanoseconds()Z
    .locals 1

    .prologue
    .line 8
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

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
    .line 73
    invoke-virtual {p0, p1}, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;

    move-result-object v0

    return-object v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 53
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 54
    sparse-switch v0, :sswitch_data_0

    .line 56
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 57
    :sswitch_0
    return-object p0

    .line 58
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt64()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->timestampNanoseconds_:J

    .line 59
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

    goto :goto_0

    .line 61
    :sswitch_2
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    if-nez v0, :cond_1

    .line 62
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;-><init>()V

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    .line 63
    :cond_1
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 65
    :sswitch_3
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    if-nez v0, :cond_2

    .line 66
    new-instance v0, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    invoke-direct {v0}, Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;-><init>()V

    iput-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    .line 67
    :cond_2
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 54
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x12 -> :sswitch_2
        0x1a -> :sswitch_3
    .end sparse-switch
.end method

.method public final setTimestampNanoseconds(J)Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;
    .locals 1

    .prologue
    .line 12
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

    .line 13
    iput-wide p1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->timestampNanoseconds_:J

    .line 14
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
    .line 34
    iget v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->bitField0_:I

    and-int/lit8 v0, v0, 0x1

    if-eqz v0, :cond_0

    .line 35
    const/4 v0, 0x1

    iget-wide v2, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->timestampNanoseconds_:J

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt64(IJ)V

    .line 36
    :cond_0
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    if-eqz v0, :cond_1

    .line 37
    const/4 v0, 0x2

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->asyncReprojectionAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AsyncReprojectionAnalytics;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 38
    :cond_1
    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    if-eqz v0, :cond_2

    .line 39
    const/4 v0, 0x3

    iget-object v1, p0, Lcom/google/vr/sdk/proto/nano/Analytics$AnalyticsSample;->appAnalytics:Lcom/google/vr/sdk/proto/nano/Analytics$AppAnalytics;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 40
    :cond_2
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 41
    return-void
.end method
