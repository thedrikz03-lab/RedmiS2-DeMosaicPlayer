.class Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState$1;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Landroid/os/Parcelable$Creator;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Landroid/os/Parcelable$Creator",
        "<",
        "Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;",
        ">;"
    }
.end annotation


# direct methods
.method constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public createFromParcel(Landroid/os/Parcel;)Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;
    .locals 2

    .prologue
    .line 2
    new-instance v0, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;

    const/4 v1, 0x0

    invoke-direct {v0, p1, v1}, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;-><init>(Landroid/os/Parcel;Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState$1;)V

    return-object v0
.end method

.method public bridge synthetic createFromParcel(Landroid/os/Parcel;)Ljava/lang/Object;
    .locals 1

    .prologue
    .line 5
    invoke-virtual {p0, p1}, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState$1;->createFromParcel(Landroid/os/Parcel;)Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;

    move-result-object v0

    return-object v0
.end method

.method public newArray(I)[Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;
    .locals 1

    .prologue
    .line 3
    new-array v0, p1, [Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;

    return-object v0
.end method

.method public bridge synthetic newArray(I)[Ljava/lang/Object;
    .locals 1

    .prologue
    .line 4
    invoke-virtual {p0, p1}, Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState$1;->newArray(I)[Lcom/google/vr/vrcore/common/api/HeadTrackingServiceState;

    move-result-object v0

    return-object v0
.end method
