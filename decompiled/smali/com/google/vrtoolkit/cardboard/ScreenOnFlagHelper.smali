.class public Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Landroid/hardware/SensorEventListener;


# static fields
.field private static final DEBUG:Z = false

.field private static final IDLE_TIMEOUT_MS:J = 0x7530L

.field private static final NUM_SAMPLES:I = 0x78

.field private static final SAMPLE_INTERVAL_MS:J = 0xfaL

.field private static final SENSOR_THRESHOLD:F = 0.2f

.field private static final TAG:Ljava/lang/String; = "ScreenOnFlagHelper"


# instance fields
.field private activity:Landroid/app/Activity;

.field private isFlagSet:Z

.field private lastSampleTimestamp:J

.field private screenAlwaysOn:Z

.field private sensor:Landroid/hardware/Sensor;

.field private sensorManager:Landroid/hardware/SensorManager;

.field private sensorStats:Lcom/google/vrtoolkit/cardboard/SensorReadingStats;


# direct methods
.method public constructor <init>(Landroid/app/Activity;)V
    .locals 4

    .prologue
    const/4 v3, 0x0

    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    iput-boolean v3, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->screenAlwaysOn:Z

    .line 3
    new-instance v0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;

    const/16 v1, 0x78

    const/4 v2, 0x3

    invoke-direct {v0, v1, v2}, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;-><init>(II)V

    iput-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorStats:Lcom/google/vrtoolkit/cardboard/SensorReadingStats;

    .line 4
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->lastSampleTimestamp:J

    .line 5
    iput-boolean v3, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->isFlagSet:Z

    .line 6
    iput-object p1, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->activity:Landroid/app/Activity;

    .line 7
    return-void
.end method

.method private setKeepScreenOnFlag(Z)V
    .locals 2

    .prologue
    const/16 v1, 0x80

    .line 40
    iget-boolean v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->isFlagSet:Z

    if-ne p1, v0, :cond_0

    .line 46
    :goto_0
    return-void

    .line 42
    :cond_0
    if-eqz p1, :cond_1

    .line 43
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->activity:Landroid/app/Activity;

    invoke-virtual {v0}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object v0

    invoke-virtual {v0, v1}, Landroid/view/Window;->addFlags(I)V

    .line 45
    :goto_1
    iput-boolean p1, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->isFlagSet:Z

    goto :goto_0

    .line 44
    :cond_1
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->activity:Landroid/app/Activity;

    invoke-virtual {v0}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object v0

    invoke-virtual {v0, v1}, Landroid/view/Window;->clearFlags(I)V

    goto :goto_1
.end method

.method private updateFlag()V
    .locals 3

    .prologue
    const/4 v0, 0x1

    .line 34
    iget-boolean v1, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->screenAlwaysOn:Z

    if-nez v1, :cond_0

    iget-object v1, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorStats:Lcom/google/vrtoolkit/cardboard/SensorReadingStats;

    invoke-virtual {v1}, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->statsAvailable()Z

    move-result v1

    if-nez v1, :cond_1

    .line 35
    :cond_0
    invoke-direct {p0, v0}, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->setKeepScreenOnFlag(Z)V

    .line 39
    :goto_0
    return-void

    .line 37
    :cond_1
    iget-object v1, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorStats:Lcom/google/vrtoolkit/cardboard/SensorReadingStats;

    invoke-virtual {v1}, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->getMaxAbsoluteDeviation()F

    move-result v1

    .line 38
    const v2, 0x3e4ccccd    # 0.2f

    cmpl-float v1, v1, v2

    if-lez v1, :cond_2

    :goto_1
    invoke-direct {p0, v0}, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->setKeepScreenOnFlag(Z)V

    goto :goto_0

    :cond_2
    const/4 v0, 0x0

    goto :goto_1
.end method


# virtual methods
.method public onAccuracyChanged(Landroid/hardware/Sensor;I)V
    .locals 0

    .prologue
    .line 26
    return-void
.end method

.method public onSensorChanged(Landroid/hardware/SensorEvent;)V
    .locals 4

    .prologue
    .line 27
    iget-wide v0, p1, Landroid/hardware/SensorEvent;->timestamp:J

    iget-wide v2, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->lastSampleTimestamp:J

    sub-long/2addr v0, v2

    const-wide/32 v2, 0xf4240

    div-long/2addr v0, v2

    .line 28
    const-wide/16 v2, 0xfa

    cmp-long v0, v0, v2

    if-gez v0, :cond_0

    .line 33
    :goto_0
    return-void

    .line 30
    :cond_0
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorStats:Lcom/google/vrtoolkit/cardboard/SensorReadingStats;

    iget-object v1, p1, Landroid/hardware/SensorEvent;->values:[F

    invoke-virtual {v0, v1}, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->addSample([F)V

    .line 31
    iget-wide v0, p1, Landroid/hardware/SensorEvent;->timestamp:J

    iput-wide v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->lastSampleTimestamp:J

    .line 32
    invoke-direct {p0}, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->updateFlag()V

    goto :goto_0
.end method

.method public setScreenAlwaysOn(Z)V
    .locals 0

    .prologue
    .line 10
    iput-boolean p1, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->screenAlwaysOn:Z

    .line 11
    invoke-direct {p0}, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->updateFlag()V

    .line 12
    return-void
.end method

.method public setSensorManager(Landroid/hardware/SensorManager;)V
    .locals 0

    .prologue
    .line 8
    iput-object p1, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorManager:Landroid/hardware/SensorManager;

    .line 9
    return-void
.end method

.method public start()V
    .locals 3

    .prologue
    const/4 v2, 0x1

    .line 13
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorManager:Landroid/hardware/SensorManager;

    if-nez v0, :cond_0

    .line 14
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->activity:Landroid/app/Activity;

    const-string v1, "sensor"

    invoke-virtual {v0, v1}, Landroid/app/Activity;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/hardware/SensorManager;

    iput-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorManager:Landroid/hardware/SensorManager;

    .line 15
    :cond_0
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensor:Landroid/hardware/Sensor;

    if-nez v0, :cond_1

    .line 16
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorManager:Landroid/hardware/SensorManager;

    invoke-virtual {v0, v2}, Landroid/hardware/SensorManager;->getDefaultSensor(I)Landroid/hardware/Sensor;

    move-result-object v0

    iput-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensor:Landroid/hardware/Sensor;

    .line 17
    :cond_1
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->isFlagSet:Z

    .line 18
    invoke-direct {p0, v2}, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->setKeepScreenOnFlag(Z)V

    .line 19
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorStats:Lcom/google/vrtoolkit/cardboard/SensorReadingStats;

    invoke-virtual {v0}, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->reset()V

    .line 20
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorManager:Landroid/hardware/SensorManager;

    iget-object v1, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensor:Landroid/hardware/Sensor;

    const v2, 0x3d090

    invoke-virtual {v0, p0, v1, v2}, Landroid/hardware/SensorManager;->registerListener(Landroid/hardware/SensorEventListener;Landroid/hardware/Sensor;I)Z

    .line 21
    return-void
.end method

.method public stop()V
    .locals 1

    .prologue
    .line 22
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorManager:Landroid/hardware/SensorManager;

    if-eqz v0, :cond_0

    .line 23
    iget-object v0, p0, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->sensorManager:Landroid/hardware/SensorManager;

    invoke-virtual {v0, p0}, Landroid/hardware/SensorManager;->unregisterListener(Landroid/hardware/SensorEventListener;)V

    .line 24
    :cond_0
    const/4 v0, 0x0

    invoke-direct {p0, v0}, Lcom/google/vrtoolkit/cardboard/ScreenOnFlagHelper;->setKeepScreenOnFlag(Z)V

    .line 25
    return-void
.end method
