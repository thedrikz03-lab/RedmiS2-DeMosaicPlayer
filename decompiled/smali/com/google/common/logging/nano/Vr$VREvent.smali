.class public final Lcom/google/common/logging/nano/Vr$VREvent;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/common/logging/nano/Vr;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "VREvent"
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;,
        Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;,
        Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;,
        Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;,
        Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;,
        Lcom/google/common/logging/nano/Vr$VREvent$Vector2;,
        Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;,
        Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;,
        Lcom/google/common/logging/nano/Vr$VREvent$StreetView;,
        Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;,
        Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;,
        Lcom/google/common/logging/nano/Vr$VREvent$Launcher;,
        Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;,
        Lcom/google/common/logging/nano/Vr$VREvent$VrCore;,
        Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;,
        Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;,
        Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;,
        Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;,
        Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;,
        Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;,
        Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;,
        Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;,
        Lcom/google/common/logging/nano/Vr$VREvent$VrHome;,
        Lcom/google/common/logging/nano/Vr$VREvent$Eva;,
        Lcom/google/common/logging/nano/Vr$VREvent$Photos;,
        Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;,
        Lcom/google/common/logging/nano/Vr$VREvent$DoublePrecisionTransform;,
        Lcom/google/common/logging/nano/Vr$VREvent$Transform;,
        Lcom/google/common/logging/nano/Vr$VREvent$Renderer;,
        Lcom/google/common/logging/nano/Vr$VREvent$Application;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# instance fields
.field public application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

.field public audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

.field public cohort:Ljava/lang/String;

.field public cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

.field public durationMs:Ljava/lang/Long;

.field public earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

.field public embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

.field public eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

.field public eventSource:Ljava/lang/Integer;
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/common/logging/nano/Vr$VREvent$EventSource;
    .end annotation
.end field

.field public expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

.field public gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

.field public headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

.field public headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

.field public installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

.field public jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

.field public keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

.field public launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

.field public lifetimeCountBucket:Ljava/lang/Integer;
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/common/logging/nano/Vr$VREvent$Bucket;
    .end annotation
.end field

.field public lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

.field public performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

.field public phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

.field public photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

.field public qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

.field public renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

.field public sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

.field public sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

.field public standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

.field public streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

.field public vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

.field public vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

.field public vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 7
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 8
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent;->clear()Lcom/google/common/logging/nano/Vr$VREvent;

    .line 9
    return-void
.end method

.method public static checkBucketOrThrow(I)I
    .locals 3
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/common/logging/nano/Vr$VREvent$Bucket;
    .end annotation

    .prologue
    .line 4
    sparse-switch p0, :sswitch_data_0

    .line 6
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const/16 v1, 0x26

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v1}, Ljava/lang/StringBuilder;-><init>(I)V

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, " is not a valid enum Bucket"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 5
    :sswitch_0
    return p0

    .line 4
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x1 -> :sswitch_0
        0x2 -> :sswitch_0
        0x3 -> :sswitch_0
        0x4 -> :sswitch_0
        0x5 -> :sswitch_0
        0x6 -> :sswitch_0
        0xb -> :sswitch_0
        0x15 -> :sswitch_0
    .end sparse-switch
.end method

.method public static checkEventSourceOrThrow(I)I
    .locals 3
    .annotation build Lcom/google/protobuf/nano/NanoEnumValue;
        legacy = false
        value = Lcom/google/common/logging/nano/Vr$VREvent$EventSource;
    .end annotation

    .prologue
    .line 1
    packed-switch p0, :pswitch_data_0

    .line 3
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const/16 v1, 0x2b

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v1}, Ljava/lang/StringBuilder;-><init>(I)V

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, " is not a valid enum EventSource"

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
    .end packed-switch
.end method

.method public static parseFrom([B)Lcom/google/common/logging/nano/Vr$VREvent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/protobuf/nano/InvalidProtocolBufferNanoException;
        }
    .end annotation

    .prologue
    .line 416
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent;-><init>()V

    invoke-static {v0, p0}, Lcom/google/protobuf/nano/MessageNano;->mergeFrom(Lcom/google/protobuf/nano/MessageNano;[B)Lcom/google/protobuf/nano/MessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent;

    return-object v0
.end method


# virtual methods
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent;
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 10
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eventSource:Ljava/lang/Integer;

    .line 11
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    .line 12
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    .line 13
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->durationMs:Ljava/lang/Long;

    .line 14
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$Application;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    .line 15
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    .line 16
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    .line 17
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cohort:Ljava/lang/String;

    .line 18
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lifetimeCountBucket:Ljava/lang/Integer;

    .line 19
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    .line 20
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    .line 21
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    .line 22
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    .line 23
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    .line 24
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    .line 25
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    .line 26
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    .line 27
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    .line 28
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    .line 29
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    .line 30
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    .line 31
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    .line 32
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    .line 33
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    .line 34
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    .line 35
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    .line 36
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    .line 37
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    .line 38
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    .line 39
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    .line 40
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    .line 41
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 42
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cachedSize:I

    .line 43
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent;
    .locals 4

    .prologue
    .line 44
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 48
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    if-eqz v1, :cond_0

    .line 49
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;->clone()Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    .line 50
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    if-eqz v1, :cond_1

    .line 51
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Application;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Application;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    .line 52
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    if-eqz v1, :cond_3

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    array-length v1, v1

    if-lez v1, :cond_3

    .line 53
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$Application;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    .line 54
    const/4 v1, 0x0

    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    array-length v2, v2

    if-ge v1, v2, :cond_3

    .line 55
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    aget-object v2, v2, v1

    if-eqz v2, :cond_2

    .line 56
    iget-object v2, v0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    aget-object v3, v3, v1

    invoke-virtual {v3}, Lcom/google/common/logging/nano/Vr$VREvent$Application;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Application;

    move-result-object v3

    aput-object v3, v2, v1

    .line 57
    :cond_2
    add-int/lit8 v1, v1, 0x1

    goto :goto_0

    .line 46
    :catch_0
    move-exception v0

    .line 47
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1

    .line 58
    :cond_3
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    if-eqz v1, :cond_4

    .line 59
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    .line 60
    :cond_4
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    if-eqz v1, :cond_5

    .line 61
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;->clone()Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    .line 62
    :cond_5
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    if-eqz v1, :cond_6

    .line 63
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    .line 64
    :cond_6
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    if-eqz v1, :cond_7

    .line 65
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    .line 66
    :cond_7
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    if-eqz v1, :cond_8

    .line 67
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    .line 68
    :cond_8
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    if-eqz v1, :cond_9

    .line 69
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;->clone()Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    .line 70
    :cond_9
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    if-eqz v1, :cond_a

    .line 71
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$VrCore;->clone()Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    .line 72
    :cond_a
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    if-eqz v1, :cond_b

    .line 73
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;->clone()Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    .line 74
    :cond_b
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    if-eqz v1, :cond_c

    .line 75
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Launcher;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    .line 76
    :cond_c
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    if-eqz v1, :cond_d

    .line 77
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    .line 78
    :cond_d
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    if-eqz v1, :cond_e

    .line 79
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Renderer;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    .line 80
    :cond_e
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    if-eqz v1, :cond_f

    .line 81
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    .line 82
    :cond_f
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    if-eqz v1, :cond_10

    .line 83
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$StreetView;->clone()Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    .line 84
    :cond_10
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    if-eqz v1, :cond_11

    .line 85
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Photos;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    .line 86
    :cond_11
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    if-eqz v1, :cond_12

    .line 87
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$VrHome;->clone()Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    .line 88
    :cond_12
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    if-eqz v1, :cond_13

    .line 89
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;->clone()Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    .line 90
    :cond_13
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    if-eqz v1, :cond_14

    .line 91
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;->clone()Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    .line 92
    :cond_14
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    if-eqz v1, :cond_15

    .line 93
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;->clone()Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    .line 94
    :cond_15
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    if-eqz v1, :cond_16

    .line 95
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->clone()Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    .line 96
    :cond_16
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    if-eqz v1, :cond_17

    .line 97
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;->clone()Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    .line 98
    :cond_17
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    if-eqz v1, :cond_18

    .line 99
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    .line 100
    :cond_18
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    if-eqz v1, :cond_19

    .line 101
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    .line 102
    :cond_19
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    if-eqz v1, :cond_1a

    .line 103
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;->clone()Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    .line 104
    :cond_1a
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    if-eqz v1, :cond_1b

    .line 105
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$Eva;->clone()Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    .line 106
    :cond_1b
    return-object v0
.end method

.method public final bridge synthetic clone()Lcom/google/protobuf/nano/ExtendableMessageNano;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/CloneNotSupportedException;
        }
    .end annotation

    .prologue
    .line 417
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent;->clone()Lcom/google/common/logging/nano/Vr$VREvent;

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
    .line 418
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent;->clone()Lcom/google/common/logging/nano/Vr$VREvent;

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
    .line 420
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent;->clone()Lcom/google/common/logging/nano/Vr$VREvent;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 5

    .prologue
    .line 175
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 176
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    if-eqz v1, :cond_0

    .line 177
    const/4 v1, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    .line 178
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 179
    :cond_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    if-eqz v1, :cond_1

    .line 180
    const/4 v1, 0x2

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    .line 181
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 182
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->durationMs:Ljava/lang/Long;

    if-eqz v1, :cond_2

    .line 183
    const/4 v1, 0x3

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->durationMs:Ljava/lang/Long;

    .line 184
    invoke-virtual {v2}, Ljava/lang/Long;->longValue()J

    move-result-wide v2

    invoke-static {v1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt64Size(IJ)I

    move-result v1

    add-int/2addr v0, v1

    .line 185
    :cond_2
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    if-eqz v1, :cond_5

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    array-length v1, v1

    if-lez v1, :cond_5

    .line 186
    const/4 v1, 0x0

    move v4, v1

    move v1, v0

    move v0, v4

    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    array-length v2, v2

    if-ge v0, v2, :cond_4

    .line 187
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    aget-object v2, v2, v0

    .line 188
    if-eqz v2, :cond_3

    .line 189
    const/4 v3, 0x4

    .line 190
    invoke-static {v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v2

    add-int/2addr v1, v2

    .line 191
    :cond_3
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    :cond_4
    move v0, v1

    .line 192
    :cond_5
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    if-eqz v1, :cond_6

    .line 193
    const/4 v1, 0x5

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    .line 194
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 195
    :cond_6
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    if-eqz v1, :cond_7

    .line 196
    const/4 v1, 0x6

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    .line 197
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 198
    :cond_7
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cohort:Ljava/lang/String;

    if-eqz v1, :cond_8

    .line 199
    const/4 v1, 0x7

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cohort:Ljava/lang/String;

    .line 200
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeStringSize(ILjava/lang/String;)I

    move-result v1

    add-int/2addr v0, v1

    .line 201
    :cond_8
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lifetimeCountBucket:Ljava/lang/Integer;

    if-eqz v1, :cond_9

    .line 202
    const/16 v1, 0x8

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lifetimeCountBucket:Ljava/lang/Integer;

    .line 203
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 204
    :cond_9
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    if-eqz v1, :cond_a

    .line 205
    const/16 v1, 0x9

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    .line 206
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 207
    :cond_a
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    if-eqz v1, :cond_b

    .line 208
    const/16 v1, 0xa

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    .line 209
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 210
    :cond_b
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    if-eqz v1, :cond_c

    .line 211
    const/16 v1, 0xb

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    .line 212
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 213
    :cond_c
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    if-eqz v1, :cond_d

    .line 214
    const/16 v1, 0xc

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    .line 215
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 216
    :cond_d
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    if-eqz v1, :cond_e

    .line 217
    const/16 v1, 0xd

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    .line 218
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 219
    :cond_e
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    if-eqz v1, :cond_f

    .line 220
    const/16 v1, 0xe

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    .line 221
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 222
    :cond_f
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    if-eqz v1, :cond_10

    .line 223
    const/16 v1, 0xf

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    .line 224
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 225
    :cond_10
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    if-eqz v1, :cond_11

    .line 226
    const/16 v1, 0x10

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    .line 227
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 228
    :cond_11
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    if-eqz v1, :cond_12

    .line 229
    const/16 v1, 0x11

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    .line 230
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 231
    :cond_12
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    if-eqz v1, :cond_13

    .line 232
    const/16 v1, 0x12

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    .line 233
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 234
    :cond_13
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    if-eqz v1, :cond_14

    .line 235
    const/16 v1, 0x13

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    .line 236
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 237
    :cond_14
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    if-eqz v1, :cond_15

    .line 238
    const/16 v1, 0x14

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    .line 239
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 240
    :cond_15
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    if-eqz v1, :cond_16

    .line 241
    const/16 v1, 0x15

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    .line 242
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 243
    :cond_16
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    if-eqz v1, :cond_17

    .line 244
    const/16 v1, 0x16

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    .line 245
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 246
    :cond_17
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    if-eqz v1, :cond_18

    .line 247
    const/16 v1, 0x17

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    .line 248
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 249
    :cond_18
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    if-eqz v1, :cond_19

    .line 250
    const/16 v1, 0x18

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    .line 251
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 252
    :cond_19
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    if-eqz v1, :cond_1a

    .line 253
    const/16 v1, 0x19

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    .line 254
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 255
    :cond_1a
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    if-eqz v1, :cond_1b

    .line 256
    const/16 v1, 0x1a

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    .line 257
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 258
    :cond_1b
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    if-eqz v1, :cond_1c

    .line 259
    const/16 v1, 0x1b

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    .line 260
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 261
    :cond_1c
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    if-eqz v1, :cond_1d

    .line 262
    const/16 v1, 0x1c

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    .line 263
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 264
    :cond_1d
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    if-eqz v1, :cond_1e

    .line 265
    const/16 v1, 0x1d

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    .line 266
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 267
    :cond_1e
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eventSource:Ljava/lang/Integer;

    if-eqz v1, :cond_1f

    .line 268
    const/16 v1, 0x1e

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eventSource:Ljava/lang/Integer;

    .line 269
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 270
    :cond_1f
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    if-eqz v1, :cond_20

    .line 271
    const/16 v1, 0x1f

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    .line 272
    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v1

    add-int/2addr v0, v1

    .line 273
    :cond_20
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent;
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 274
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 275
    sparse-switch v0, :sswitch_data_0

    .line 277
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 278
    :sswitch_0
    return-object p0

    .line 279
    :sswitch_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    if-nez v0, :cond_1

    .line 280
    new-instance v0, Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    invoke-direct {v0}, Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    .line 281
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 283
    :sswitch_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    if-nez v0, :cond_2

    .line 284
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Application;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Application;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    .line 285
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto :goto_0

    .line 287
    :sswitch_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt64()J

    move-result-wide v2

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->durationMs:Ljava/lang/Long;

    goto :goto_0

    .line 289
    :sswitch_4
    const/16 v0, 0x22

    .line 290
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 291
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    if-nez v0, :cond_4

    move v0, v1

    .line 292
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$Application;

    .line 293
    if-eqz v0, :cond_3

    .line 294
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 295
    :cond_3
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_5

    .line 296
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$Application;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$Application;-><init>()V

    aput-object v3, v2, v0

    .line 297
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 298
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 299
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 291
    :cond_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    array-length v0, v0

    goto :goto_1

    .line 300
    :cond_5
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$Application;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$Application;-><init>()V

    aput-object v3, v2, v0

    .line 301
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 302
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    goto :goto_0

    .line 304
    :sswitch_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    if-nez v0, :cond_6

    .line 305
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    .line 306
    :cond_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 308
    :sswitch_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    if-nez v0, :cond_7

    .line 309
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    .line 310
    :cond_7
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 312
    :sswitch_7
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cohort:Ljava/lang/String;

    goto/16 :goto_0

    .line 314
    :sswitch_8
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->getPosition()I

    move-result v2

    .line 315
    :try_start_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v3

    invoke-static {v3}, Lcom/google/common/logging/nano/Vr$VREvent;->checkBucketOrThrow(I)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lifetimeCountBucket:Ljava/lang/Integer;
    :try_end_0
    .catch Ljava/lang/IllegalArgumentException; {:try_start_0 .. :try_end_0} :catch_0

    goto/16 :goto_0

    .line 318
    :catch_0
    move-exception v3

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->rewindToPosition(I)V

    .line 319
    invoke-virtual {p0, p1, v0}, Lcom/google/common/logging/nano/Vr$VREvent;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    goto/16 :goto_0

    .line 321
    :sswitch_9
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    if-nez v0, :cond_8

    .line 322
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    .line 323
    :cond_8
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 325
    :sswitch_a
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    if-nez v0, :cond_9

    .line 326
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    .line 327
    :cond_9
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 329
    :sswitch_b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    if-nez v0, :cond_a

    .line 330
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    .line 331
    :cond_a
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 333
    :sswitch_c
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    if-nez v0, :cond_b

    .line 334
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    .line 335
    :cond_b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 337
    :sswitch_d
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    if-nez v0, :cond_c

    .line 338
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$VrCore;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    .line 339
    :cond_c
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 341
    :sswitch_e
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    if-nez v0, :cond_d

    .line 342
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    .line 343
    :cond_d
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 345
    :sswitch_f
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    if-nez v0, :cond_e

    .line 346
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Launcher;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    .line 347
    :cond_e
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 349
    :sswitch_10
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    if-nez v0, :cond_f

    .line 350
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    .line 351
    :cond_f
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 353
    :sswitch_11
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    if-nez v0, :cond_10

    .line 354
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Renderer;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    .line 355
    :cond_10
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 357
    :sswitch_12
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    if-nez v0, :cond_11

    .line 358
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    .line 359
    :cond_11
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 361
    :sswitch_13
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    if-nez v0, :cond_12

    .line 362
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$StreetView;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    .line 363
    :cond_12
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 365
    :sswitch_14
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    if-nez v0, :cond_13

    .line 366
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Photos;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    .line 367
    :cond_13
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 369
    :sswitch_15
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    if-nez v0, :cond_14

    .line 370
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$VrHome;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    .line 371
    :cond_14
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 373
    :sswitch_16
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    if-nez v0, :cond_15

    .line 374
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    .line 375
    :cond_15
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 377
    :sswitch_17
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    if-nez v0, :cond_16

    .line 378
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    .line 379
    :cond_16
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 381
    :sswitch_18
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    if-nez v0, :cond_17

    .line 382
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    .line 383
    :cond_17
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 385
    :sswitch_19
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    if-nez v0, :cond_18

    .line 386
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    .line 387
    :cond_18
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 389
    :sswitch_1a
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    if-nez v0, :cond_19

    .line 390
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    .line 391
    :cond_19
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 393
    :sswitch_1b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    if-nez v0, :cond_1a

    .line 394
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    .line 395
    :cond_1a
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 397
    :sswitch_1c
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    if-nez v0, :cond_1b

    .line 398
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    .line 399
    :cond_1b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 401
    :sswitch_1d
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    if-nez v0, :cond_1c

    .line 402
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    .line 403
    :cond_1c
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 405
    :sswitch_1e
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->getPosition()I

    move-result v2

    .line 406
    :try_start_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v3

    invoke-static {v3}, Lcom/google/common/logging/nano/Vr$VREvent;->checkEventSourceOrThrow(I)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eventSource:Ljava/lang/Integer;
    :try_end_1
    .catch Ljava/lang/IllegalArgumentException; {:try_start_1 .. :try_end_1} :catch_1

    goto/16 :goto_0

    .line 409
    :catch_1
    move-exception v3

    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->rewindToPosition(I)V

    .line 410
    invoke-virtual {p0, p1, v0}, Lcom/google/common/logging/nano/Vr$VREvent;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    goto/16 :goto_0

    .line 412
    :sswitch_1f
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    if-nez v0, :cond_1d

    .line 413
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$Eva;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    .line 414
    :cond_1d
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 275
    nop

    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0xa -> :sswitch_1
        0x12 -> :sswitch_2
        0x18 -> :sswitch_3
        0x22 -> :sswitch_4
        0x2a -> :sswitch_5
        0x32 -> :sswitch_6
        0x3a -> :sswitch_7
        0x40 -> :sswitch_8
        0x4a -> :sswitch_9
        0x52 -> :sswitch_a
        0x5a -> :sswitch_b
        0x62 -> :sswitch_c
        0x6a -> :sswitch_d
        0x72 -> :sswitch_e
        0x7a -> :sswitch_f
        0x82 -> :sswitch_10
        0x8a -> :sswitch_11
        0x92 -> :sswitch_12
        0x9a -> :sswitch_13
        0xa2 -> :sswitch_14
        0xaa -> :sswitch_15
        0xb2 -> :sswitch_16
        0xba -> :sswitch_17
        0xc2 -> :sswitch_18
        0xca -> :sswitch_19
        0xd2 -> :sswitch_1a
        0xda -> :sswitch_1b
        0xe2 -> :sswitch_1c
        0xea -> :sswitch_1d
        0xf0 -> :sswitch_1e
        0xfa -> :sswitch_1f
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
    .line 419
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent;

    move-result-object v0

    return-object v0
.end method

.method public final writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 107
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    if-eqz v0, :cond_0

    .line 108
    const/4 v0, 0x1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headMount:Lcom/google/common/logging/nano/VrBaseOuterClass$VrBase$HeadMount;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 109
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    if-eqz v0, :cond_1

    .line 110
    const/4 v0, 0x2

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->application:Lcom/google/common/logging/nano/Vr$VREvent$Application;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 111
    :cond_1
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->durationMs:Ljava/lang/Long;

    if-eqz v0, :cond_2

    .line 112
    const/4 v0, 0x3

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->durationMs:Ljava/lang/Long;

    invoke-virtual {v1}, Ljava/lang/Long;->longValue()J

    move-result-wide v2

    invoke-virtual {p1, v0, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt64(IJ)V

    .line 113
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    if-eqz v0, :cond_4

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    array-length v0, v0

    if-lez v0, :cond_4

    .line 114
    const/4 v0, 0x0

    :goto_0
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    array-length v1, v1

    if-ge v0, v1, :cond_4

    .line 115
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->installedVrApplications:[Lcom/google/common/logging/nano/Vr$VREvent$Application;

    aget-object v1, v1, v0

    .line 116
    if-eqz v1, :cond_3

    .line 117
    const/4 v2, 0x4

    invoke-virtual {p1, v2, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 118
    :cond_3
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 119
    :cond_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    if-eqz v0, :cond_5

    .line 120
    const/4 v0, 0x5

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cyclops:Lcom/google/common/logging/nano/Vr$VREvent$Cyclops;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 121
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    if-eqz v0, :cond_6

    .line 122
    const/4 v0, 0x6

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->qrCodeScan:Lcom/google/common/logging/nano/Vr$VREvent$QrCodeScan;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 123
    :cond_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cohort:Ljava/lang/String;

    if-eqz v0, :cond_7

    .line 124
    const/4 v0, 0x7

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->cohort:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeString(ILjava/lang/String;)V

    .line 125
    :cond_7
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lifetimeCountBucket:Ljava/lang/Integer;

    if-eqz v0, :cond_8

    .line 126
    const/16 v0, 0x8

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lifetimeCountBucket:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 127
    :cond_8
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    if-eqz v0, :cond_9

    .line 128
    const/16 v0, 0x9

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->performanceStats:Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 129
    :cond_9
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    if-eqz v0, :cond_a

    .line 130
    const/16 v0, 0xa

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sensorStats:Lcom/google/common/logging/nano/Vr$VREvent$SensorStats;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 131
    :cond_a
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    if-eqz v0, :cond_b

    .line 132
    const/16 v0, 0xb

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->audioStats:Lcom/google/common/logging/nano/Vr$VREvent$AudioStats;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 133
    :cond_b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    if-eqz v0, :cond_c

    .line 134
    const/16 v0, 0xc

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->embedVrWidget:Lcom/google/common/logging/nano/Vr$VREvent$EmbedVrWidget;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 135
    :cond_c
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    if-eqz v0, :cond_d

    .line 136
    const/16 v0, 0xd

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrCore:Lcom/google/common/logging/nano/Vr$VREvent$VrCore;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 137
    :cond_d
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    if-eqz v0, :cond_e

    .line 138
    const/16 v0, 0xe

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->earthVr:Lcom/google/common/logging/nano/Vr$VREvent$EarthVr;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 139
    :cond_e
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    if-eqz v0, :cond_f

    .line 140
    const/16 v0, 0xf

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->launcher:Lcom/google/common/logging/nano/Vr$VREvent$Launcher;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 141
    :cond_f
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    if-eqz v0, :cond_10

    .line 142
    const/16 v0, 0x10

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->keyboard:Lcom/google/common/logging/nano/Vr$VREvent$Keyboard;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 143
    :cond_10
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    if-eqz v0, :cond_11

    .line 144
    const/16 v0, 0x11

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->renderer:Lcom/google/common/logging/nano/Vr$VREvent$Renderer;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 145
    :cond_11
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    if-eqz v0, :cond_12

    .line 146
    const/16 v0, 0x12

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->lullaby:Lcom/google/common/logging/nano/Vr$VREvent$Lullaby;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 147
    :cond_12
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    if-eqz v0, :cond_13

    .line 148
    const/16 v0, 0x13

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->streetView:Lcom/google/common/logging/nano/Vr$VREvent$StreetView;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 149
    :cond_13
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    if-eqz v0, :cond_14

    .line 150
    const/16 v0, 0x14

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->photos:Lcom/google/common/logging/nano/Vr$VREvent$Photos;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 151
    :cond_14
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    if-eqz v0, :cond_15

    .line 152
    const/16 v0, 0x15

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrHome:Lcom/google/common/logging/nano/Vr$VREvent$VrHome;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 153
    :cond_15
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    if-eqz v0, :cond_16

    .line 154
    const/16 v0, 0x16

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->sdkConfiguration:Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 155
    :cond_16
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    if-eqz v0, :cond_17

    .line 156
    const/16 v0, 0x17

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->gConfigUpdate:Lcom/google/common/logging/nano/Vr$VREvent$GConfigUpdate;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 157
    :cond_17
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    if-eqz v0, :cond_18

    .line 158
    const/16 v0, 0x18

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->jumpInspector:Lcom/google/common/logging/nano/Vr$VREvent$JumpInspector;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 159
    :cond_18
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    if-eqz v0, :cond_19

    .line 160
    const/16 v0, 0x19

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 161
    :cond_19
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    if-eqz v0, :cond_1a

    .line 162
    const/16 v0, 0x1a

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->vrStreaming:Lcom/google/common/logging/nano/Vr$VREvent$VrStreaming;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 163
    :cond_1a
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    if-eqz v0, :cond_1b

    .line 164
    const/16 v0, 0x1b

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->expeditions:Lcom/google/common/logging/nano/Vr$VREvent$Expeditions;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 165
    :cond_1b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    if-eqz v0, :cond_1c

    .line 166
    const/16 v0, 0x1c

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->headTracking:Lcom/google/common/logging/nano/Vr$VREvent$HeadTracking;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 167
    :cond_1c
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    if-eqz v0, :cond_1d

    .line 168
    const/16 v0, 0x1d

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->standaloneHeadset:Lcom/google/common/logging/nano/Vr$VREvent$StandaloneHeadset;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 169
    :cond_1d
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eventSource:Ljava/lang/Integer;

    if-eqz v0, :cond_1e

    .line 170
    const/16 v0, 0x1e

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eventSource:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 171
    :cond_1e
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    if-eqz v0, :cond_1f

    .line 172
    const/16 v0, 0x1f

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent;->eva:Lcom/google/common/logging/nano/Vr$VREvent$Eva;

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 173
    :cond_1f
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 174
    return-void
.end method
