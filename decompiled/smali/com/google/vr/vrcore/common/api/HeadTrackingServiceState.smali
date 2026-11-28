.class public Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;
.super Lcom/google/vr/vrcore/base/api/ParcelableProto;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/vr/vrcore/base/api/ParcelableProto",
        "<",
        "Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;",
        ">;"
    }
.end annotation


# static fields
.field public static final CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 16
    new-instance v0, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState$1;

    invoke-direct {v0}, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState$1;-><init>()V

    sput-object v0, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;->CREATOR:Landroid/os/Parcelable$Creator;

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

.method private constructor <init>(Landroid/os/Parcel;)V
    .locals 0

    .prologue
    .line 7
    invoke-direct {p0, p1}, Lcom/google/vr/vrcore/base/api/ParcelableProto;-><init>(Landroid/os/Parcel;)V

    .line 8
    return-void
.end method

.method synthetic constructor <init>(Landroid/os/Parcel;Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState$1;)V
    .locals 0

    .prologue
    .line 15
    invoke-direct {p0, p1}, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;-><init>(Landroid/os/Parcel;)V

    return-void
.end method

.method public constructor <init>(Lcom/google/vr/sdk/proto/nano/Session$HeadTrackingServiceState;)V
    .locals 0

    .prologue
    .line 5
    invoke-direct {p0, p1}, Lcom/google/vr/vrcore/base/api/ParcelableProto;-><init>(Lcom/google/protobuf/nano/MessageNano;)V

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


# virtual methods
.method public equals(Ljava/lang/Object;)Z
    .locals 2

    .prologue
    .line 10
    if-ne p1, p0, :cond_0

    .line 11
    const/4 v0, 0x1

    .line 14
    :goto_0
    return v0

    .line 12
    :cond_0
    instance-of v0, p1, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;

    if-eqz v0, :cond_1

    .line 13
    check-cast p1, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;

    invoke-virtual {p1}, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;->getData()[B

    move-result-object v0

    invoke-virtual {p0}, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;->getData()[B

    move-result-object v1

    invoke-static {v0, v1}, Ljava/util/Arrays;->equals([B[B)Z

    move-result v0

    goto :goto_0

    .line 14
    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public toString()Ljava/lang/String;
    .locals 3

    .prologue
    .line 9
    invoke-virtual {p0}, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;->getSizeBytes()I

    move-result v0

    const/16 v1, 0x2b

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v1}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v1, "HeadTrackingServiceState["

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
