.class public final Lcom/google/vr/internal/controller/NativeCallbacks;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;


# annotations
.annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
.end annotation


# instance fields
.field private closed:Z

.field private final userData:J


# direct methods
.method public constructor <init>(J)V
    .locals 1
    .annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
    .end annotation

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    iput-wide p1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    .line 3
    return-void
.end method

.method private final native handleAccelEvent(JIJFFF)V
.end method

.method private final native handleBatteryEvent(JIJZI)V
.end method

.method private final native handleButtonEvent(JIJIZ)V
.end method

.method private final native handleControllerRecentered(JIJFFFF)V
.end method

.method private final handleEventsCompatibilityLocked(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;)V
    .locals 12

    .prologue
    const/4 v10, 0x0

    .line 24
    move v9, v10

    :goto_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getAccelEventCount()I

    move-result v0

    if-ge v9, v0, :cond_0

    .line 25
    invoke-virtual {p1, v9}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getAccelEvent(I)Lcom/google/vr/vrcore/controller/api/ControllerAccelEvent;

    move-result-object v0

    .line 26
    iget-wide v1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    iget v3, v0, Lcom/google/vr/vrcore/controller/api/ControllerAccelEvent;->controllerId:I

    iget-wide v4, v0, Lcom/google/vr/vrcore/controller/api/ControllerAccelEvent;->timestampNanos:J

    iget v6, v0, Lcom/google/vr/vrcore/controller/api/ControllerAccelEvent;->x:F

    iget v7, v0, Lcom/google/vr/vrcore/controller/api/ControllerAccelEvent;->y:F

    iget v8, v0, Lcom/google/vr/vrcore/controller/api/ControllerAccelEvent;->z:F

    move-object v0, p0

    invoke-direct/range {v0 .. v8}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleAccelEvent(JIJFFF)V

    .line 27
    add-int/lit8 v0, v9, 0x1

    move v9, v0

    goto :goto_0

    :cond_0
    move v8, v10

    .line 28
    :goto_1
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_1

    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getButtonEventCount()I

    move-result v0

    if-ge v8, v0, :cond_1

    .line 29
    invoke-virtual {p1, v8}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getButtonEvent(I)Lcom/google/vr/vrcore/controller/api/ControllerButtonEvent;

    move-result-object v0

    .line 30
    iget-wide v1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    iget v3, v0, Lcom/google/vr/vrcore/controller/api/ControllerButtonEvent;->controllerId:I

    iget-wide v4, v0, Lcom/google/vr/vrcore/controller/api/ControllerButtonEvent;->timestampNanos:J

    iget v6, v0, Lcom/google/vr/vrcore/controller/api/ControllerButtonEvent;->button:I

    iget-boolean v7, v0, Lcom/google/vr/vrcore/controller/api/ControllerButtonEvent;->down:Z

    move-object v0, p0

    invoke-direct/range {v0 .. v7}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleButtonEvent(JIJIZ)V

    .line 31
    add-int/lit8 v0, v8, 0x1

    move v8, v0

    goto :goto_1

    :cond_1
    move v9, v10

    .line 32
    :goto_2
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_2

    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getGyroEventCount()I

    move-result v0

    if-ge v9, v0, :cond_2

    .line 33
    invoke-virtual {p1, v9}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getGyroEvent(I)Lcom/google/vr/vrcore/controller/api/ControllerGyroEvent;

    move-result-object v0

    .line 34
    iget-wide v1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    iget v3, v0, Lcom/google/vr/vrcore/controller/api/ControllerGyroEvent;->controllerId:I

    iget-wide v4, v0, Lcom/google/vr/vrcore/controller/api/ControllerGyroEvent;->timestampNanos:J

    iget v6, v0, Lcom/google/vr/vrcore/controller/api/ControllerGyroEvent;->x:F

    iget v7, v0, Lcom/google/vr/vrcore/controller/api/ControllerGyroEvent;->y:F

    iget v8, v0, Lcom/google/vr/vrcore/controller/api/ControllerGyroEvent;->z:F

    move-object v0, p0

    invoke-direct/range {v0 .. v8}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleGyroEvent(JIJFFF)V

    .line 35
    add-int/lit8 v0, v9, 0x1

    move v9, v0

    goto :goto_2

    :cond_2
    move v11, v10

    .line 36
    :goto_3
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_3

    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getOrientationEventCount()I

    move-result v0

    if-ge v11, v0, :cond_3

    .line 37
    invoke-virtual {p1, v11}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getOrientationEvent(I)Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;

    move-result-object v0

    .line 38
    iget-wide v1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    iget v3, v0, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->controllerId:I

    iget-wide v4, v0, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->timestampNanos:J

    iget v6, v0, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->qx:F

    iget v7, v0, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->qy:F

    iget v8, v0, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->qz:F

    iget v9, v0, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->qw:F

    move-object v0, p0

    invoke-direct/range {v0 .. v9}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleOrientationEvent(JIJFFFF)V

    .line 39
    add-int/lit8 v0, v11, 0x1

    move v11, v0

    goto :goto_3

    .line 40
    :cond_3
    :goto_4
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_4

    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getTouchEventCount()I

    move-result v0

    if-ge v10, v0, :cond_4

    .line 41
    invoke-virtual {p1, v10}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->getTouchEvent(I)Lcom/google/vr/vrcore/controller/api/ControllerTouchEvent;

    move-result-object v0

    .line 42
    iget-wide v1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    iget v3, v0, Lcom/google/vr/vrcore/controller/api/ControllerTouchEvent;->controllerId:I

    iget-wide v4, v0, Lcom/google/vr/vrcore/controller/api/ControllerTouchEvent;->timestampNanos:J

    iget v6, v0, Lcom/google/vr/vrcore/controller/api/ControllerTouchEvent;->action:I

    iget v7, v0, Lcom/google/vr/vrcore/controller/api/ControllerTouchEvent;->x:F

    iget v8, v0, Lcom/google/vr/vrcore/controller/api/ControllerTouchEvent;->y:F

    move-object v0, p0

    invoke-direct/range {v0 .. v8}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleTouchEvent(JIJIFF)V

    .line 43
    add-int/lit8 v10, v10, 0x1

    goto :goto_4

    .line 44
    :cond_4
    return-void
.end method

.method private final native handleGyroEvent(JIJFFF)V
.end method

.method private final native handleOrientationEvent(JIJFFFF)V
.end method

.method private final native handlePositionEvent(JIJFFF)V
.end method

.method private final native handleServiceConnected(JI)V
.end method

.method private final native handleServiceDisconnected(J)V
.end method

.method private final native handleServiceFailed(J)V
.end method

.method private final native handleServiceInitFailed(JI)V
.end method

.method private final native handleServiceUnavailable(J)V
.end method

.method private final native handleStateChanged(JII)V
.end method

.method private final native handleTouchEvent(JIJIFF)V
.end method


# virtual methods
.method public final declared-synchronized close()V
    .locals 1
    .annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
    .end annotation

    .prologue
    .line 4
    monitor-enter p0

    const/4 v0, 0x1

    :try_start_0
    iput-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 5
    monitor-exit p0

    return-void

    .line 4
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onControllerEventPacket(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;)V
    .locals 1

    .prologue
    .line 9
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    if-eqz v0, :cond_0

    .line 12
    :goto_0
    monitor-exit p0

    return-void

    .line 11
    :cond_0
    :try_start_1
    invoke-direct {p0, p1}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleEventsCompatibilityLocked(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;)V
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto :goto_0

    .line 9
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onControllerEventPacket2(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;)V
    .locals 10

    .prologue
    .line 13
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    if-eqz v0, :cond_1

    .line 23
    :cond_0
    :goto_0
    monitor-exit p0

    return-void

    .line 15
    :cond_1
    :try_start_1
    invoke-direct {p0, p1}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleEventsCompatibilityLocked(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;)V

    .line 16
    const/4 v0, 0x0

    move v9, v0

    :goto_1
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_2

    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->getPositionEventCount()I

    move-result v0

    if-ge v9, v0, :cond_2

    .line 17
    invoke-virtual {p1, v9}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->getPositionEvent(I)Lcom/google/vr/vrcore/controller/api/ControllerPositionEvent;

    move-result-object v0

    .line 18
    iget-wide v1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    iget v3, v0, Lcom/google/vr/vrcore/controller/api/ControllerPositionEvent;->controllerId:I

    iget-wide v4, v0, Lcom/google/vr/vrcore/controller/api/ControllerPositionEvent;->timestampNanos:J

    iget v6, v0, Lcom/google/vr/vrcore/controller/api/ControllerPositionEvent;->x:F

    iget v7, v0, Lcom/google/vr/vrcore/controller/api/ControllerPositionEvent;->y:F

    iget v8, v0, Lcom/google/vr/vrcore/controller/api/ControllerPositionEvent;->z:F

    move-object v0, p0

    invoke-direct/range {v0 .. v8}, Lcom/google/vr/internal/controller/NativeCallbacks;->handlePositionEvent(JIJFFF)V

    .line 19
    add-int/lit8 v0, v9, 0x1

    move v9, v0

    goto :goto_1

    .line 20
    :cond_2
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->hasBatteryEvent()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 21
    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->getBatteryEvent()Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;

    move-result-object v0

    .line 22
    iget-wide v1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    iget v3, v0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->controllerId:I

    iget-wide v4, v0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->timestampNanos:J

    iget-boolean v6, v0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->charging:Z

    iget v7, v0, Lcom/google/vr/vrcore/controller/api/ControllerBatteryEvent;->batteryLevelBucket:I

    move-object v0, p0

    invoke-direct/range {v0 .. v7}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleBatteryEvent(JIJZI)V
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto :goto_0

    .line 13
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onControllerRecentered(Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;)V
    .locals 10

    .prologue
    .line 45
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    .line 46
    iget-wide v1, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    iget v3, p1, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->controllerId:I

    iget-wide v4, p1, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->timestampNanos:J

    iget v6, p1, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->qx:F

    iget v7, p1, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->qy:F

    iget v8, p1, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->qz:F

    iget v9, p1, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->qw:F

    move-object v0, p0

    invoke-direct/range {v0 .. v9}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleControllerRecentered(JIJFFFF)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 47
    :cond_0
    monitor-exit p0

    return-void

    .line 45
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onControllerStateChanged(II)V
    .locals 2

    .prologue
    .line 6
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    .line 7
    iget-wide v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    invoke-direct {p0, v0, v1, p1, p2}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleStateChanged(JII)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 8
    :cond_0
    monitor-exit p0

    return-void

    .line 6
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onServiceConnected(I)V
    .locals 2

    .prologue
    .line 48
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    .line 49
    iget-wide v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    invoke-direct {p0, v0, v1, p1}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleServiceConnected(JI)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 50
    :cond_0
    monitor-exit p0

    return-void

    .line 48
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onServiceDisconnected()V
    .locals 2

    .prologue
    .line 51
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    .line 52
    iget-wide v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    invoke-direct {p0, v0, v1}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleServiceDisconnected(J)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 53
    :cond_0
    monitor-exit p0

    return-void

    .line 51
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onServiceFailed()V
    .locals 2

    .prologue
    .line 54
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    .line 55
    iget-wide v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    invoke-direct {p0, v0, v1}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleServiceFailed(J)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 56
    :cond_0
    monitor-exit p0

    return-void

    .line 54
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onServiceInitFailed(I)V
    .locals 2

    .prologue
    .line 60
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    .line 61
    iget-wide v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    invoke-direct {p0, v0, v1, p1}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleServiceInitFailed(JI)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 62
    :cond_0
    monitor-exit p0

    return-void

    .line 60
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public final declared-synchronized onServiceUnavailable()V
    .locals 2

    .prologue
    .line 57
    monitor-enter p0

    :try_start_0
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->closed:Z

    if-nez v0, :cond_0

    .line 58
    iget-wide v0, p0, Lcom/google/vr/internal/controller/NativeCallbacks;->userData:J

    invoke-direct {p0, v0, v1}, Lcom/google/vr/internal/controller/NativeCallbacks;->handleServiceUnavailable(J)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 59
    :cond_0
    monitor-exit p0

    return-void

    .line 57
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method
