.class public Lcom/google/vr/cardboard/DisplaySynchronizer;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Landroid/view/Choreographer$FrameCallback;


# static fields
.field private static final DEBUG:Z = false

.field public static final DISPLAY_ROTATION_REFRESH_INTERVAL_NANOS:J

.field private static final INVALID_DISPLAY_ROTATION:I = -0x1

.field private static final MIN_VALID_DISPLAY_REFRESH_RATE:F = 30.0f

.field private static final TAG:Ljava/lang/String; = "DisplaySynchronizer"


# instance fields
.field private volatile display:Landroid/view/Display;

.field private displayMetrics:Landroid/util/DisplayMetrics;

.field private volatile displayRotationDegrees:I

.field private final frameMonitor:Lcom/google/vr/cardboard/FrameMonitor;

.field private lastDisplayRotationUpdateTimeNanos:J

.field private volatile nativeDisplaySynchronizer:J


# direct methods
.method static constructor <clinit>()V
    .locals 4

    .prologue
    .line 72
    sget-object v0, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v2, 0x1

    invoke-virtual {v0, v2, v3}, Ljava/util/concurrent/TimeUnit;->toNanos(J)J

    move-result-wide v0

    sput-wide v0, Lcom/google/vr/cardboard/DisplaySynchronizer;->DISPLAY_ROTATION_REFRESH_INTERVAL_NANOS:J

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;Landroid/view/Display;)V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    .line 3
    iput-wide v2, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->lastDisplayRotationUpdateTimeNanos:J

    .line 5
    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/Class;->getClassLoader()Ljava/lang/ClassLoader;

    move-result-object v0

    invoke-virtual {p1}, Landroid/content/Context;->getApplicationContext()Landroid/content/Context;

    move-result-object v1

    invoke-virtual {p0, v0, v1}, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeCreate(Ljava/lang/ClassLoader;Landroid/content/Context;)J

    move-result-wide v0

    iput-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    .line 6
    iget-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    cmp-long v0, v0, v2

    if-nez v0, :cond_0

    .line 7
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "Native DisplaySynchronizer creation failed, implementation unavailable."

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 8
    :cond_0
    invoke-virtual {p0, p2}, Lcom/google/vr/cardboard/DisplaySynchronizer;->setDisplay(Landroid/view/Display;)V

    .line 9
    new-instance v0, Lcom/google/vr/cardboard/FrameMonitor;

    invoke-direct {v0, p0}, Lcom/google/vr/cardboard/FrameMonitor;-><init>(Landroid/view/Choreographer$FrameCallback;)V

    iput-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->frameMonitor:Lcom/google/vr/cardboard/FrameMonitor;

    .line 10
    iget-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->frameMonitor:Lcom/google/vr/cardboard/FrameMonitor;

    invoke-virtual {v0}, Lcom/google/vr/cardboard/FrameMonitor;->init()V

    .line 11
    return-void
.end method

.method private checkNativeDisplaySynchronizer()V
    .locals 4

    .prologue
    .line 62
    iget-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-nez v0, :cond_0

    .line 63
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "DisplaySynchronizer has already been shut down."

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 64
    :cond_0
    return-void
.end method

.method private invalidateDisplayProperties()V
    .locals 4

    .prologue
    .line 65
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    .line 66
    iget-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->display:Landroid/view/Display;

    invoke-static {v0}, Lcom/google/vr/cardboard/DisplayUtils;->getDisplayMetricsLandscape(Landroid/view/Display;)Landroid/util/DisplayMetrics;

    move-result-object v0

    .line 67
    iget-object v1, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayMetrics:Landroid/util/DisplayMetrics;

    invoke-virtual {v0, v1}, Landroid/util/DisplayMetrics;->equals(Landroid/util/DisplayMetrics;)Z

    move-result v1

    if-nez v1, :cond_1

    .line 68
    iget-object v1, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayMetrics:Landroid/util/DisplayMetrics;

    if-eqz v1, :cond_0

    .line 69
    iget-wide v2, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    invoke-virtual {p0, v2, v3}, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeOnMetricsChanged(J)V

    .line 70
    :cond_0
    iput-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayMetrics:Landroid/util/DisplayMetrics;

    .line 71
    :cond_1
    return-void
.end method


# virtual methods
.method public doFrame(J)V
    .locals 7

    .prologue
    const/4 v4, 0x0

    .line 46
    invoke-direct {p0}, Lcom/google/vr/cardboard/DisplaySynchronizer;->checkNativeDisplaySynchronizer()V

    .line 47
    iget v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    const/4 v1, -0x1

    if-eq v0, v1, :cond_0

    iget-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->lastDisplayRotationUpdateTimeNanos:J

    sub-long v0, p1, v0

    sget-wide v2, Lcom/google/vr/cardboard/DisplaySynchronizer;->DISPLAY_ROTATION_REFRESH_INTERVAL_NANOS:J

    cmp-long v0, v0, v2

    if-lez v0, :cond_1

    .line 48
    :cond_0
    iget-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->display:Landroid/view/Display;

    invoke-virtual {v0}, Landroid/view/Display;->getRotation()I

    move-result v0

    packed-switch v0, :pswitch_data_0

    .line 57
    const-string v0, "DisplaySynchronizer"

    const-string v1, "Unknown display rotation, defaulting to 0"

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 58
    iput v4, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    .line 59
    :goto_0
    iput-wide p1, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->lastDisplayRotationUpdateTimeNanos:J

    .line 60
    :cond_1
    iget-wide v2, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    iget v6, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    move-object v1, p0

    move-wide v4, p1

    invoke-virtual/range {v1 .. v6}, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeUpdate(JJI)V

    .line 61
    return-void

    .line 49
    :pswitch_0
    iput v4, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    goto :goto_0

    .line 51
    :pswitch_1
    const/16 v0, 0x5a

    iput v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    goto :goto_0

    .line 53
    :pswitch_2
    const/16 v0, 0xb4

    iput v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    goto :goto_0

    .line 55
    :pswitch_3
    const/16 v0, 0x10e

    iput v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->displayRotationDegrees:I

    goto :goto_0

    .line 48
    nop

    :pswitch_data_0
    .packed-switch 0x0
        :pswitch_0
        :pswitch_1
        :pswitch_2
        :pswitch_3
    .end packed-switch
.end method

.method protected finalize()V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Throwable;
        }
    .end annotation

    .prologue
    .line 25
    :try_start_0
    iget-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 26
    const-string v0, "DisplaySynchronizer"

    const-string v1, "DisplaySynchronizer.shutdown() should be called to ensure resource cleanup"

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 27
    iget-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    invoke-virtual {p0, v0, v1}, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDestroy(J)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 28
    :cond_0
    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    .line 29
    return-void

    .line 30
    :catchall_0
    move-exception v0

    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    throw v0
.end method

.method public getDisplay()Landroid/view/Display;
    .locals 1

    .prologue
    .line 24
    iget-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->display:Landroid/view/Display;

    return-object v0
.end method

.method public getNativeDisplaySynchronizer()J
    .locals 2

    .prologue
    .line 44
    invoke-direct {p0}, Lcom/google/vr/cardboard/DisplaySynchronizer;->checkNativeDisplaySynchronizer()V

    .line 45
    iget-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    return-wide v0
.end method

.method protected native nativeCreate(Ljava/lang/ClassLoader;Landroid/content/Context;)J
.end method

.method protected native nativeDestroy(J)V
.end method

.method protected native nativeOnMetricsChanged(J)V
.end method

.method protected native nativeReset(JJJ)V
.end method

.method protected native nativeUpdate(JJI)V
.end method

.method public onConfigurationChanged()V
    .locals 0

    .prologue
    .line 36
    invoke-direct {p0}, Lcom/google/vr/cardboard/DisplaySynchronizer;->invalidateDisplayProperties()V

    .line 37
    return-void
.end method

.method public onPause()V
    .locals 1

    .prologue
    .line 31
    iget-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->frameMonitor:Lcom/google/vr/cardboard/FrameMonitor;

    invoke-virtual {v0}, Lcom/google/vr/cardboard/FrameMonitor;->onPause()V

    .line 32
    return-void
.end method

.method public onResume()V
    .locals 1

    .prologue
    .line 33
    invoke-direct {p0}, Lcom/google/vr/cardboard/DisplaySynchronizer;->invalidateDisplayProperties()V

    .line 34
    iget-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->frameMonitor:Lcom/google/vr/cardboard/FrameMonitor;

    invoke-virtual {v0}, Lcom/google/vr/cardboard/FrameMonitor;->onResume()V

    .line 35
    return-void
.end method

.method public setDisplay(Landroid/view/Display;)V
    .locals 8

    .prologue
    const-wide/16 v0, 0x0

    .line 12
    invoke-direct {p0}, Lcom/google/vr/cardboard/DisplaySynchronizer;->checkNativeDisplaySynchronizer()V

    .line 13
    iput-object p1, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->display:Landroid/view/Display;

    .line 14
    invoke-direct {p0}, Lcom/google/vr/cardboard/DisplaySynchronizer;->invalidateDisplayProperties()V

    .line 15
    invoke-virtual {p1}, Landroid/view/Display;->getRefreshRate()F

    move-result v2

    .line 16
    const/high16 v3, 0x41f00000    # 30.0f

    cmpl-float v3, v2, v3

    if-ltz v3, :cond_0

    .line 17
    sget-object v3, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v4, 0x1

    invoke-virtual {v3, v4, v5}, Ljava/util/concurrent/TimeUnit;->toNanos(J)J

    move-result-wide v4

    long-to-float v3, v4

    div-float v2, v3, v2

    float-to-long v4, v2

    .line 20
    :goto_0
    sget v2, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x15

    if-lt v2, v3, :cond_1

    .line 21
    invoke-virtual {p1}, Landroid/view/Display;->getAppVsyncOffsetNanos()J

    move-result-wide v6

    .line 22
    :goto_1
    iget-wide v2, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    move-object v1, p0

    invoke-virtual/range {v1 .. v7}, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeReset(JJJ)V

    .line 23
    return-void

    :cond_0
    move-wide v4, v0

    .line 18
    goto :goto_0

    :cond_1
    move-wide v6, v0

    goto :goto_1
.end method

.method public shutdown()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 38
    iget-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 39
    invoke-virtual {p0}, Lcom/google/vr/cardboard/DisplaySynchronizer;->onPause()V

    .line 40
    iget-object v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->frameMonitor:Lcom/google/vr/cardboard/FrameMonitor;

    invoke-virtual {v0}, Lcom/google/vr/cardboard/FrameMonitor;->shutdown()V

    .line 41
    iget-wide v0, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    invoke-virtual {p0, v0, v1}, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDestroy(J)V

    .line 42
    iput-wide v2, p0, Lcom/google/vr/cardboard/DisplaySynchronizer;->nativeDisplaySynchronizer:J

    .line 43
    :cond_0
    return-void
.end method
