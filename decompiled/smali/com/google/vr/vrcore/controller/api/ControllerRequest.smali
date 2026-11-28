.class public Lcom/google/vr/vrcore/controller/api/ControllerRequest;
.super Lcom/google/vr/vrcore/base/api/ParcelableProto;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/vr/vrcore/base/api/ParcelableProto",
        "<",
        "Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;",
        ">;"
    }
.end annotation


# static fields
.field public static final CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lcom/google/vr/vrcore/controller/api/ControllerRequest;",
            ">;"
        }
    .end annotation
.end field

.field private static final MAX_VIBRATION_DURATION_MS:I = 0x2710


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 30
    new-instance v0, Lcom/google/vr/vrcore/controller/api/ControllerRequest$1;

    invoke-direct {v0}, Lcom/google/vr/vrcore/controller/api/ControllerRequest$1;-><init>()V

    sput-object v0, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/vr/vrcore/base/api/ParcelableProto;-><init>()V

    .line 2
    return-void
.end method

.method public constructor <init>(Landroid/os/Parcel;)V
    .locals 0

    .prologue
    .line 5
    invoke-direct {p0, p1}, Lcom/google/vr/vrcore/base/api/ParcelableProto;-><init>(Landroid/os/Parcel;)V

    .line 6
    return-void
.end method

.method public constructor <init>([B)V
    .locals 0

    .prologue
    .line 3
    invoke-direct {p0, p1}, Lcom/google/vr/vrcore/base/api/ParcelableProto;-><init>([B)V

    .line 4
    return-void
.end method

.method private static varargs checkArgument(ZLjava/lang/String;[Ljava/lang/Object;)V
    .locals 2

    .prologue
    .line 25
    if-nez p0, :cond_1

    .line 26
    array-length v0, p2

    if-nez v0, :cond_0

    .line 27
    new-instance v0, Ljava/lang/IllegalArgumentException;

    invoke-direct {v0, p1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 28
    :cond_0
    new-instance v0, Ljava/lang/IllegalArgumentException;

    invoke-static {p1, p2}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 29
    :cond_1
    return-void
.end method


# virtual methods
.method public equals(Ljava/lang/Object;)Z
    .locals 2

    .prologue
    .line 7
    if-ne p1, p0, :cond_0

    .line 8
    const/4 v0, 0x1

    .line 11
    :goto_0
    return v0

    .line 9
    :cond_0
    instance-of v0, p1, Lcom/google/vr/vrcore/controller/api/ControllerRequest;

    if-eqz v0, :cond_1

    .line 10
    check-cast p1, Lcom/google/vr/vrcore/controller/api/ControllerRequest;

    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->getData()[B

    move-result-object v0

    invoke-virtual {p0}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->getData()[B

    move-result-object v1

    invoke-static {v0, v1}, Ljava/util/Arrays;->equals([B[B)Z

    move-result v0

    goto :goto_0

    .line 11
    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getValidatedRequest()Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;
    .locals 8

    .prologue
    const/16 v7, 0x2710

    const/4 v2, 0x1

    const/4 v3, 0x0

    .line 12
    const-class v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;

    invoke-virtual {p0, v0}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->parseToProto(Ljava/lang/Class;)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;

    .line 13
    if-eqz v0, :cond_1

    move v1, v2

    :goto_0
    const-string v4, "Failed to parse request proto data."

    new-array v5, v3, [Ljava/lang/Object;

    invoke-static {v1, v4, v5}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->checkArgument(ZLjava/lang/String;[Ljava/lang/Object;)V

    .line 14
    iget-object v1, v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;->vibration:Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    if-eqz v1, :cond_0

    .line 15
    iget-object v4, v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;->vibration:Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    .line 16
    invoke-virtual {v4}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->getDurationMs()I

    move-result v1

    if-ltz v1, :cond_2

    move v1, v2

    :goto_1
    const-string v5, "Vibration duration should be non-negative"

    new-array v6, v3, [Ljava/lang/Object;

    invoke-static {v1, v5, v6}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->checkArgument(ZLjava/lang/String;[Ljava/lang/Object;)V

    .line 18
    invoke-virtual {v4}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->getDurationMs()I

    move-result v1

    if-gt v1, v7, :cond_3

    move v1, v2

    :goto_2
    const-string v5, "Vibration duration can be at most %d"

    new-array v6, v2, [Ljava/lang/Object;

    .line 19
    invoke-static {v7}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v7

    aput-object v7, v6, v3

    .line 20
    invoke-static {v1, v5, v6}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->checkArgument(ZLjava/lang/String;[Ljava/lang/Object;)V

    .line 21
    invoke-virtual {v4}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->getVolumePercentage()I

    move-result v1

    if-ltz v1, :cond_4

    move v1, v2

    :goto_3
    const-string v5, "Volume should be positive"

    new-array v6, v3, [Ljava/lang/Object;

    invoke-static {v1, v5, v6}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->checkArgument(ZLjava/lang/String;[Ljava/lang/Object;)V

    .line 22
    invoke-virtual {v4}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->getVolumePercentage()I

    move-result v1

    const/16 v5, 0x64

    if-gt v1, v5, :cond_5

    move v1, v2

    :goto_4
    const-string v5, "Volume should be at most 100."

    new-array v6, v3, [Ljava/lang/Object;

    invoke-static {v1, v5, v6}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->checkArgument(ZLjava/lang/String;[Ljava/lang/Object;)V

    .line 23
    invoke-virtual {v4}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->getFrequencyHz()I

    move-result v1

    if-lez v1, :cond_6

    :goto_5
    const-string v1, "Vibration frequency be positive"

    new-array v3, v3, [Ljava/lang/Object;

    invoke-static {v2, v1, v3}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->checkArgument(ZLjava/lang/String;[Ljava/lang/Object;)V

    .line 24
    :cond_0
    return-object v0

    :cond_1
    move v1, v3

    .line 13
    goto :goto_0

    :cond_2
    move v1, v3

    .line 16
    goto :goto_1

    :cond_3
    move v1, v3

    .line 18
    goto :goto_2

    :cond_4
    move v1, v3

    .line 21
    goto :goto_3

    :cond_5
    move v1, v3

    .line 22
    goto :goto_4

    :cond_6
    move v2, v3

    .line 23
    goto :goto_5
.end method
