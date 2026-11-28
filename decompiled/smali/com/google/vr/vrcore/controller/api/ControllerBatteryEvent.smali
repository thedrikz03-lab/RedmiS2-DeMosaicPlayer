.class public final Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;
.super Lcom/google/vr/vrcore/controller/api/ControllerEvent;
.source "SourceFile"


# static fields
.field public static final BATTERY_LEVEL_ALMOST_FULL:I = 0x4

.field public static final BATTERY_LEVEL_COUNT:I = 0x6

.field public static final BATTERY_LEVEL_CRITICAL_LOW:I = 0x1

.field public static final BATTERY_LEVEL_FULL:I = 0x5

.field public static final BATTERY_LEVEL_LOW:I = 0x2

.field public static final BATTERY_LEVEL_MEDIUM:I = 0x3

.field public static final BATTERY_LEVEL_UNKNOWN:I

.field public static final CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;",
            ">;"
        }
    .end annotation
.end field


# instance fields
.field public batteryLevelBucket:I

.field public charging:Z


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 39
    new-instance v0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent$1;

    invoke-direct {v0}, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent$1;-><init>()V

    sput-object v0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/vr/vrcore/controller/api/ControllerEvent;-><init>()V

    return-void
.end method

.method public constructor <init>(Landroid/os/Parcel;)V
    .locals 0

    .prologue
    .line 2
    invoke-direct {p0}, Lcom/google/vr/vrcore/controller/api/ControllerEvent;-><init>()V

    .line 3
    invoke-virtual {p0, p1}, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->readFromParcel(Landroid/os/Parcel;)V

    .line 4
    return-void
.end method

.method public static getBatteryLevelBucket(I)I
    .locals 1

    .prologue
    .line 22
    const/16 v0, 0x14

    if-ge p0, v0, :cond_0

    .line 23
    const/4 v0, 0x1

    .line 30
    :goto_0
    return v0

    .line 24
    :cond_0
    const/16 v0, 0x28

    if-ge p0, v0, :cond_1

    .line 25
    const/4 v0, 0x2

    goto :goto_0

    .line 26
    :cond_1
    const/16 v0, 0x3c

    if-ge p0, v0, :cond_2

    .line 27
    const/4 v0, 0x3

    goto :goto_0

    .line 28
    :cond_2
    const/16 v0, 0x50

    if-ge p0, v0, :cond_3

    .line 29
    const/4 v0, 0x4

    goto :goto_0

    .line 30
    :cond_3
    const/4 v0, 0x5

    goto :goto_0
.end method

.method public static toString(I)Ljava/lang/String;
    .locals 2

    .prologue
    .line 14
    packed-switch p0, :pswitch_data_0

    .line 21
    const/16 v0, 0x1c

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1, v0}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v0, "[Unknown level: "

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "]"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    :goto_0
    return-object v0

    .line 15
    :pswitch_0
    const-string v0, "BATTERY_LEVEL_UNKNOWN"

    goto :goto_0

    .line 16
    :pswitch_1
    const-string v0, "BATTERY_LEVEL_CRITICAL_LOW"

    goto :goto_0

    .line 17
    :pswitch_2
    const-string v0, "BATTERY_LEVEL_LOW"

    goto :goto_0

    .line 18
    :pswitch_3
    const-string v0, "BATTERY_LEVEL_MEDIUM"

    goto :goto_0

    .line 19
    :pswitch_4
    const-string v0, "BATTERY_LEVEL_ALMOST_FULL"

    goto :goto_0

    .line 20
    :pswitch_5
    const-string v0, "BATTERY_LEVEL_FULL"

    goto :goto_0

    .line 14
    nop

    :pswitch_data_0
    .packed-switch 0x0
        :pswitch_0
        :pswitch_1
        :pswitch_2
        :pswitch_3
        :pswitch_4
        :pswitch_5
    .end packed-switch
.end method


# virtual methods
.method public final copyFrom(Lcom/google/vr/vrcore/controller/api/ControllerEvent;)V
    .locals 2

    .prologue
    .line 32
    instance-of v0, p1, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;

    if-nez v0, :cond_0

    .line 33
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "Cannot copy ControllerBatteryEvent from non-ControllerBatteryEvent instance."

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 34
    :cond_0
    invoke-super {p0, p1}, Lcom/google/vr/vrcore/controller/api/ControllerEvent;->copyFrom(Lcom/google/vr/vrcore/controller/api/ControllerEvent;)V

    .line 35
    check-cast p1, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;

    .line 36
    iget v0, p1, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->batteryLevelBucket:I

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->batteryLevelBucket:I

    .line 37
    iget-boolean v0, p1, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->charging:Z

    iput-boolean v0, p0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->charging:Z

    .line 38
    return-void
.end method

.method public final describeContents()I
    .locals 1

    .prologue
    .line 5
    const/4 v0, 0x0

    return v0
.end method

.method public final getByteSize()I
    .locals 1

    .prologue
    .line 31
    invoke-super {p0}, Lcom/google/vr/vrcore/controller/api/ControllerEvent;->getByteSize()I

    move-result v0

    add-int/lit8 v0, v0, 0x8

    return v0
.end method

.method public final readFromParcel(Landroid/os/Parcel;)V
    .locals 1

    .prologue
    .line 10
    invoke-super {p0, p1}, Lcom/google/vr/vrcore/controller/api/ControllerEvent;->readFromParcel(Landroid/os/Parcel;)V

    .line 11
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v0

    iput v0, p0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->batteryLevelBucket:I

    .line 12
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    iput-boolean v0, p0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->charging:Z

    .line 13
    return-void

    .line 12
    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final writeToParcel(Landroid/os/Parcel;I)V
    .locals 1

    .prologue
    .line 6
    invoke-super {p0, p1, p2}, Lcom/google/vr/vrcore/controller/api/ControllerEvent;->writeToParcel(Landroid/os/Parcel;I)V

    .line 7
    iget v0, p0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->batteryLevelBucket:I

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 8
    iget-boolean v0, p0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->charging:Z

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 9
    return-void

    .line 8
    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method
