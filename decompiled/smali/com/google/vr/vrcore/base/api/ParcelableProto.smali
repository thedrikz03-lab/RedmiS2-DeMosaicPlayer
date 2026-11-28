.class public Lcom/google/vr/vrcore/base/api/ParcelableProto;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Landroid/os/Parcelable;


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "<T:",
        "Lcom/google/protobuf/nano/MessageNano;",
        ">",
        "Ljava/lang/Object;",
        "Landroid/os/Parcelable;"
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String;


# instance fields
.field private data:[B


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 70
    const-class v0, Lcom/google/vr/vrcore/base/api/ParcelableProto;

    invoke-virtual {v0}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->TAG:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>()V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    .line 3
    return-void
.end method

.method protected constructor <init>(Landroid/os/Parcel;)V
    .locals 1

    .prologue
    .line 12
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 13
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    .line 14
    invoke-virtual {p0, p1}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->readFromParcel(Landroid/os/Parcel;)V

    .line 15
    return-void
.end method

.method public constructor <init>(Lcom/google/protobuf/nano/MessageNano;)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(TT;)V"
        }
    .end annotation

    .prologue
    .line 8
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 9
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    .line 10
    invoke-virtual {p0, p1}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->setFromProto(Lcom/google/protobuf/nano/MessageNano;)V

    .line 11
    return-void
.end method

.method public constructor <init>([B)V
    .locals 1

    .prologue
    .line 4
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 5
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    .line 6
    invoke-virtual {p0, p1}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->setData([B)V

    .line 7
    return-void
.end method


# virtual methods
.method public clear()V
    .locals 1

    .prologue
    .line 43
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    .line 44
    return-void
.end method

.method public copyFrom(Lcom/google/vr/vrcore/base/api/ParcelableProto;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/vr/vrcore/base/api/ParcelableProto",
            "<TT;>;)V"
        }
    .end annotation

    .prologue
    .line 65
    iget-object v0, p1, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    if-nez v0, :cond_0

    .line 66
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    .line 69
    :goto_0
    return-void

    .line 68
    :cond_0
    iget-object v0, p1, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    iget-object v1, p1, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    array-length v1, v1

    invoke-static {v0, v1}, Ljava/util/Arrays;->copyOf([BI)[B

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    goto :goto_0
.end method

.method public describeContents()I
    .locals 1

    .prologue
    .line 45
    const/4 v0, 0x0

    return v0
.end method

.method public equals(Ljava/lang/Object;)Z
    .locals 2

    .prologue
    .line 59
    if-ne p1, p0, :cond_0

    .line 60
    const/4 v0, 0x1

    .line 63
    :goto_0
    return v0

    .line 61
    :cond_0
    instance-of v0, p1, Lcom/google/vr/vrcore/base/api/ParcelableProto;

    if-eqz v0, :cond_1

    .line 62
    check-cast p1, Lcom/google/vr/vrcore/base/api/ParcelableProto;

    iget-object v0, p1, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    iget-object v1, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    invoke-static {v0, v1}, Ljava/util/Arrays;->equals([B[B)Z

    move-result v0

    goto :goto_0

    .line 63
    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getData()[B
    .locals 1

    .prologue
    .line 16
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    return-object v0
.end method

.method public getSizeBytes()I
    .locals 1

    .prologue
    .line 28
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    if-nez v0, :cond_0

    const/4 v0, 0x0

    :goto_0
    return v0

    :cond_0
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    array-length v0, v0

    goto :goto_0
.end method

.method public hashCode()I
    .locals 1

    .prologue
    .line 64
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    invoke-static {v0}, Ljava/util/Arrays;->hashCode([B)I

    move-result v0

    return v0
.end method

.method public isEmpty()Z
    .locals 1

    .prologue
    .line 29
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    array-length v0, v0

    if-nez v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public parseToProto(Ljava/lang/Class;)Lcom/google/protobuf/nano/MessageNano;
    .locals 5
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/Class",
            "<TT;>;)TT;"
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 17
    const/4 v0, 0x0

    :try_start_0
    new-array v0, v0, [Ljava/lang/Class;

    invoke-virtual {p1, v0}, Ljava/lang/Class;->getConstructor([Ljava/lang/Class;)Ljava/lang/reflect/Constructor;

    move-result-object v0

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/Object;

    invoke-virtual {v0, v2}, Ljava/lang/reflect/Constructor;->newInstance([Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/protobuf/nano/MessageNano;
    :try_end_0
    .catch Ljava/lang/IllegalAccessException; {:try_start_0 .. :try_end_0} :catch_2
    .catch Ljava/lang/reflect/InvocationTargetException; {:try_start_0 .. :try_end_0} :catch_4
    .catch Ljava/lang/NoSuchMethodException; {:try_start_0 .. :try_end_0} :catch_3
    .catch Ljava/lang/InstantiationException; {:try_start_0 .. :try_end_0} :catch_0

    .line 22
    invoke-virtual {p0}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->isEmpty()Z

    move-result v2

    if-eqz v2, :cond_0

    .line 27
    :goto_0
    return-object v0

    .line 19
    :catch_0
    move-exception v0

    .line 20
    :goto_1
    sget-object v2, Lcom/google/vr/vrcore/base/api/ParcelableProto;->TAG:Ljava/lang/String;

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/String;->length()I

    move-result v3

    add-int/lit8 v3, v3, 0x26

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4, v3}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v3, "Failed to invoke nullary constructor: "

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v2, v0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    move-object v0, v1

    .line 21
    goto :goto_0

    .line 24
    :cond_0
    :try_start_1
    iget-object v2, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    invoke-static {v0, v2}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;
    :try_end_1
    .catch Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException; {:try_start_1 .. :try_end_1} :catch_1

    move-result-object v0

    goto :goto_0

    .line 25
    :catch_1
    move-exception v0

    .line 26
    sget-object v2, Lcom/google/vr/vrcore/base/api/ParcelableProto;->TAG:Ljava/lang/String;

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/String;->length()I

    move-result v3

    add-int/lit8 v3, v3, 0x1d

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4, v3}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v3, "Failed to parse data buffer: "

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v2, v0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    move-object v0, v1

    .line 27
    goto :goto_0

    .line 19
    :catch_2
    move-exception v0

    goto :goto_1

    :catch_3
    move-exception v0

    goto :goto_1

    :catch_4
    move-exception v0

    goto :goto_1
.end method

.method public readFromParcel(Landroid/os/Parcel;)V
    .locals 1

    .prologue
    .line 54
    invoke-virtual {p0}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->shouldSerializeDataLength()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 55
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    .line 56
    :cond_0
    invoke-virtual {p1}, Landroid/os/Parcel;->createByteArray()[B

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    .line 57
    return-void
.end method

.method public setData([B)V
    .locals 0

    .prologue
    .line 30
    iput-object p1, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    .line 31
    return-void
.end method

.method public setFromProto(Lcom/google/protobuf/nano/MessageNano;)V
    .locals 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(TT;)V"
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 32
    .line 33
    if-eqz p1, :cond_2

    .line 34
    invoke-virtual {p1}, Lcom/google/protobuf/nano/MessageNano;->getSerializedSize()I

    move-result v0

    .line 35
    :goto_0
    if-nez v0, :cond_0

    .line 36
    invoke-virtual {p0}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->clear()V

    .line 42
    :goto_1
    return-void

    .line 38
    :cond_0
    iget-object v2, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    if-eqz v2, :cond_1

    iget-object v2, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    array-length v2, v2

    if-ne v0, v2, :cond_1

    .line 39
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    iget-object v2, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    array-length v2, v2

    invoke-static {p1, v0, v1, v2}, Lcom/google/protobuf/nano/MessageNano;->toByteArray(Lcom/google/protobuf/nano/MessageNano;[BII)V

    goto :goto_1

    .line 41
    :cond_1
    invoke-static {p1}, Lcom/google/protobuf/nano/MessageNano;->toByteArray(Lcom/google/protobuf/nano/MessageNano;)[B

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    goto :goto_1

    :cond_2
    move v0, v1

    goto :goto_0
.end method

.method protected shouldSerializeDataLength()Z
    .locals 1

    .prologue
    .line 46
    const/4 v0, 0x0

    return v0
.end method

.method protected shouldSerializeEmptyInsteadOfNullBuffer()Z
    .locals 1

    .prologue
    .line 47
    const/4 v0, 0x0

    return v0
.end method

.method public toString()Ljava/lang/String;
    .locals 3

    .prologue
    .line 58
    invoke-virtual {p0}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->getSizeBytes()I

    move-result v0

    const/16 v1, 0x22

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v1}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v1, "ParcelableProto["

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, " bytes]"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 48
    invoke-virtual {p0}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->shouldSerializeDataLength()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 49
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    if-nez v0, :cond_1

    move v0, v1

    :goto_0
    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 50
    :cond_0
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    if-nez v0, :cond_2

    invoke-virtual {p0}, Lcom/google/vr/vrcore/base/api/ParcelableProto;->shouldSerializeEmptyInsteadOfNullBuffer()Z

    move-result v0

    if-eqz v0, :cond_2

    .line 51
    new-array v0, v1, [B

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeByteArray([B)V

    .line 53
    :goto_1
    return-void

    .line 49
    :cond_1
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    array-length v0, v0

    goto :goto_0

    .line 52
    :cond_2
    iget-object v0, p0, Lcom/google/vr/vrcore/base/api/ParcelableProto;->data:[B

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeByteArray([B)V

    goto :goto_1
.end method
