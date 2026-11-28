.class public final Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;
.super Lcom/google/protobuf/nano/ExtendableMessageNano;
.source "SourceFile"

# interfaces
.implements Ljava/lang/Cloneable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/common/logging/nano/Vr$VREvent;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "PerformanceStats"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/protobuf/nano/ExtendableMessageNano",
        "<",
        "Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;",
        ">;",
        "Ljava/lang/Cloneable;"
    }
.end annotation


# instance fields
.field public appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public averageAppFps:Ljava/lang/Float;

.field public averageFps:Ljava/lang/Integer;

.field public batteryShutdownTemperature:[F

.field public batteryThrottlingTemperature:[F

.field public consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public cpuShutdownTemperature:[F

.field public cpuThrottlingTemperature:[F

.field public edsFps:Ljava/lang/Float;

.field public frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public gpuShutdownTemperature:[F

.field public gpuThrottlingTemperature:[F

.field public memoryConsumptionKilobytes:Ljava/lang/Integer;

.field public postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public shutdownSkinTemperatureCelsius:Ljava/lang/Float;

.field public thermalEventFlags:Ljava/lang/Integer;

.field public throttleSkinTemperatureCelsius:Ljava/lang/Float;

.field public timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

.field public totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

.field public vrMaxSkinTemperatureCelsius:Ljava/lang/Float;


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;-><init>()V

    .line 2
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->clear()Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    .line 3
    return-void
.end method


# virtual methods
.method public final clear()Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 4
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageFps:Ljava/lang/Integer;

    .line 5
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 6
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->memoryConsumptionKilobytes:Ljava/lang/Integer;

    .line 7
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->throttleSkinTemperatureCelsius:Ljava/lang/Float;

    .line 8
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->vrMaxSkinTemperatureCelsius:Ljava/lang/Float;

    .line 9
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->shutdownSkinTemperatureCelsius:Ljava/lang/Float;

    .line 10
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    .line 11
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 12
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 13
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 14
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 15
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 16
    invoke-static {}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->emptyArray()[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 17
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->thermalEventFlags:Ljava/lang/Integer;

    .line 18
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    .line 19
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    .line 20
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    .line 21
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    .line 22
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    .line 23
    sget-object v0, Lcom/google/protobuf/nano/WireFormatNano;->EMPTY_FLOAT_ARRAY:[F

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    .line 24
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageAppFps:Ljava/lang/Float;

    .line 25
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->edsFps:Ljava/lang/Float;

    .line 26
    iput-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->unknownFieldData:Lcom/google/protobuf/nano/FieldArray;

    .line 27
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cachedSize:I

    .line 28
    return-object p0
.end method

.method public final clone()Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;
    .locals 5

    .prologue
    const/4 v2, 0x0

    .line 29
    :try_start_0
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->clone()Lcom/google/protobuf/nano/ExtendableMessageNano;

    move-result-object v0

    check-cast v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;
    :try_end_0
    .catch Ljava/lang/CloneNotSupportedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 33
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_1

    .line 34
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 35
    :goto_0
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_1

    .line 36
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_0

    .line 37
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 38
    :cond_0
    add-int/lit8 v1, v1, 0x1

    goto :goto_0

    .line 31
    :catch_0
    move-exception v0

    .line 32
    new-instance v1, Ljava/lang/AssertionError;

    invoke-direct {v1, v0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw v1

    .line 39
    :cond_1
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    if-eqz v1, :cond_2

    .line 40
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    invoke-virtual {v1}, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;->clone()Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    move-result-object v1

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    .line 41
    :cond_2
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_4

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_4

    .line 42
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 43
    :goto_1
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_4

    .line 44
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_3

    .line 45
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 46
    :cond_3
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 47
    :cond_4
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_6

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_6

    .line 48
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 49
    :goto_2
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_6

    .line 50
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_5

    .line 51
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 52
    :cond_5
    add-int/lit8 v1, v1, 0x1

    goto :goto_2

    .line 53
    :cond_6
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_8

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_8

    .line 54
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 55
    :goto_3
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_8

    .line 56
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_7

    .line 57
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 58
    :cond_7
    add-int/lit8 v1, v1, 0x1

    goto :goto_3

    .line 59
    :cond_8
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_a

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_a

    .line 60
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 61
    :goto_4
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_a

    .line 62
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_9

    .line 63
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 64
    :cond_9
    add-int/lit8 v1, v1, 0x1

    goto :goto_4

    .line 65
    :cond_a
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_c

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_c

    .line 66
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move v1, v2

    .line 67
    :goto_5
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v1, v3, :cond_c

    .line 68
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v1

    if-eqz v3, :cond_b

    .line 69
    iget-object v3, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v4, v4, v1

    invoke-virtual {v4}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v4

    aput-object v4, v3, v1

    .line 70
    :cond_b
    add-int/lit8 v1, v1, 0x1

    goto :goto_5

    .line 71
    :cond_c
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v1, :cond_e

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-lez v1, :cond_e

    .line 72
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    new-array v1, v1, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 73
    :goto_6
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v1, v1

    if-ge v2, v1, :cond_e

    .line 74
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v1, v1, v2

    if-eqz v1, :cond_d

    .line 75
    iget-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v2

    invoke-virtual {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;->clone()Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    move-result-object v3

    aput-object v3, v1, v2

    .line 76
    :cond_d
    add-int/lit8 v2, v2, 0x1

    goto :goto_6

    .line 77
    :cond_e
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    if-eqz v1, :cond_f

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_f

    .line 78
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    .line 79
    :cond_f
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    if-eqz v1, :cond_10

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_10

    .line 80
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    .line 81
    :cond_10
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    if-eqz v1, :cond_11

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_11

    .line 82
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    .line 83
    :cond_11
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    if-eqz v1, :cond_12

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_12

    .line 84
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    .line 85
    :cond_12
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    if-eqz v1, :cond_13

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_13

    .line 86
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    .line 87
    :cond_13
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    if-eqz v1, :cond_14

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_14

    .line 88
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    invoke-virtual {v1}, [F->clone()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [F

    iput-object v1, v0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    .line 89
    :cond_14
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
    .line 564
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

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
    .line 565
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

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
    .line 567
    invoke-virtual {p0}, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->clone()Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

    move-result-object v0

    return-object v0
.end method

.method protected final computeSerializedSize()I
    .locals 5

    .prologue
    const/4 v1, 0x0

    .line 176
    invoke-super {p0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->computeSerializedSize()I

    move-result v0

    .line 177
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageFps:Ljava/lang/Integer;

    if-eqz v2, :cond_0

    .line 178
    const/4 v2, 0x1

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageFps:Ljava/lang/Integer;

    .line 179
    invoke-virtual {v3}, Ljava/lang/Integer;->intValue()I

    move-result v3

    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v2

    add-int/2addr v0, v2

    .line 180
    :cond_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_3

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_3

    move v2, v0

    move v0, v1

    .line 181
    :goto_0
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_2

    .line 182
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 183
    if-eqz v3, :cond_1

    .line 184
    const/4 v4, 0x2

    .line 185
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 186
    :cond_1
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    :cond_2
    move v0, v2

    .line 187
    :cond_3
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->memoryConsumptionKilobytes:Ljava/lang/Integer;

    if-eqz v2, :cond_4

    .line 188
    const/4 v2, 0x3

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->memoryConsumptionKilobytes:Ljava/lang/Integer;

    .line 189
    invoke-virtual {v3}, Ljava/lang/Integer;->intValue()I

    move-result v3

    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v2

    add-int/2addr v0, v2

    .line 190
    :cond_4
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->throttleSkinTemperatureCelsius:Ljava/lang/Float;

    if-eqz v2, :cond_5

    .line 191
    const/4 v2, 0x4

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->throttleSkinTemperatureCelsius:Ljava/lang/Float;

    .line 192
    invoke-virtual {v3}, Ljava/lang/Float;->floatValue()F

    move-result v3

    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeFloatSize(IF)I

    move-result v2

    add-int/2addr v0, v2

    .line 193
    :cond_5
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->vrMaxSkinTemperatureCelsius:Ljava/lang/Float;

    if-eqz v2, :cond_6

    .line 194
    const/4 v2, 0x5

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->vrMaxSkinTemperatureCelsius:Ljava/lang/Float;

    .line 195
    invoke-virtual {v3}, Ljava/lang/Float;->floatValue()F

    move-result v3

    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeFloatSize(IF)I

    move-result v2

    add-int/2addr v0, v2

    .line 196
    :cond_6
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->shutdownSkinTemperatureCelsius:Ljava/lang/Float;

    if-eqz v2, :cond_7

    .line 197
    const/4 v2, 0x6

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->shutdownSkinTemperatureCelsius:Ljava/lang/Float;

    .line 198
    invoke-virtual {v3}, Ljava/lang/Float;->floatValue()F

    move-result v3

    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeFloatSize(IF)I

    move-result v2

    add-int/2addr v0, v2

    .line 199
    :cond_7
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    if-eqz v2, :cond_8

    .line 200
    const/4 v2, 0x7

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    .line 201
    invoke-static {v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v2

    add-int/2addr v0, v2

    .line 202
    :cond_8
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_b

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_b

    move v2, v0

    move v0, v1

    .line 203
    :goto_1
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_a

    .line 204
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 205
    if-eqz v3, :cond_9

    .line 206
    const/16 v4, 0x8

    .line 207
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 208
    :cond_9
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    :cond_a
    move v0, v2

    .line 209
    :cond_b
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_e

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_e

    move v2, v0

    move v0, v1

    .line 210
    :goto_2
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_d

    .line 211
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 212
    if-eqz v3, :cond_c

    .line 213
    const/16 v4, 0x9

    .line 214
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 215
    :cond_c
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    :cond_d
    move v0, v2

    .line 216
    :cond_e
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_11

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_11

    move v2, v0

    move v0, v1

    .line 217
    :goto_3
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_10

    .line 218
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 219
    if-eqz v3, :cond_f

    .line 220
    const/16 v4, 0xa

    .line 221
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 222
    :cond_f
    add-int/lit8 v0, v0, 0x1

    goto :goto_3

    :cond_10
    move v0, v2

    .line 223
    :cond_11
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_14

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_14

    move v2, v0

    move v0, v1

    .line 224
    :goto_4
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_13

    .line 225
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 226
    if-eqz v3, :cond_12

    .line 227
    const/16 v4, 0xb

    .line 228
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 229
    :cond_12
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    :cond_13
    move v0, v2

    .line 230
    :cond_14
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_17

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_17

    move v2, v0

    move v0, v1

    .line 231
    :goto_5
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v3, v3

    if-ge v0, v3, :cond_16

    .line 232
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v3, v3, v0

    .line 233
    if-eqz v3, :cond_15

    .line 234
    const/16 v4, 0xc

    .line 235
    invoke-static {v4, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v3

    add-int/2addr v2, v3

    .line 236
    :cond_15
    add-int/lit8 v0, v0, 0x1

    goto :goto_5

    :cond_16
    move v0, v2

    .line 237
    :cond_17
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v2, :cond_19

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-lez v2, :cond_19

    .line 238
    :goto_6
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v1, v2, :cond_19

    .line 239
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v1

    .line 240
    if-eqz v2, :cond_18

    .line 241
    const/16 v3, 0xd

    .line 242
    invoke-static {v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeMessageSize(ILcom/google/protobuf/nano/MessageNano;)I

    move-result v2

    add-int/2addr v0, v2

    .line 243
    :cond_18
    add-int/lit8 v1, v1, 0x1

    goto :goto_6

    .line 244
    :cond_19
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->thermalEventFlags:Ljava/lang/Integer;

    if-eqz v1, :cond_1a

    .line 245
    const/16 v1, 0xe

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->thermalEventFlags:Ljava/lang/Integer;

    .line 246
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeInt32Size(II)I

    move-result v1

    add-int/2addr v0, v1

    .line 247
    :cond_1a
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    if-eqz v1, :cond_1b

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_1b

    .line 248
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 249
    add-int/2addr v0, v1

    .line 250
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x1

    add-int/2addr v0, v1

    .line 251
    :cond_1b
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    if-eqz v1, :cond_1c

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_1c

    .line 252
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 253
    add-int/2addr v0, v1

    .line 254
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x2

    add-int/2addr v0, v1

    .line 255
    :cond_1c
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    if-eqz v1, :cond_1d

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_1d

    .line 256
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 257
    add-int/2addr v0, v1

    .line 258
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x2

    add-int/2addr v0, v1

    .line 259
    :cond_1d
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    if-eqz v1, :cond_1e

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_1e

    .line 260
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 261
    add-int/2addr v0, v1

    .line 262
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x2

    add-int/2addr v0, v1

    .line 263
    :cond_1e
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    if-eqz v1, :cond_1f

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_1f

    .line 264
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 265
    add-int/2addr v0, v1

    .line 266
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x2

    add-int/2addr v0, v1

    .line 267
    :cond_1f
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    if-eqz v1, :cond_20

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    array-length v1, v1

    if-lez v1, :cond_20

    .line 268
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x4

    .line 269
    add-int/2addr v0, v1

    .line 270
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    array-length v1, v1

    mul-int/lit8 v1, v1, 0x2

    add-int/2addr v0, v1

    .line 271
    :cond_20
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageAppFps:Ljava/lang/Float;

    if-eqz v1, :cond_21

    .line 272
    const/16 v1, 0x15

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageAppFps:Ljava/lang/Float;

    .line 273
    invoke-virtual {v2}, Ljava/lang/Float;->floatValue()F

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeFloatSize(IF)I

    move-result v1

    add-int/2addr v0, v1

    .line 274
    :cond_21
    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->edsFps:Ljava/lang/Float;

    if-eqz v1, :cond_22

    .line 275
    const/16 v1, 0x16

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->edsFps:Ljava/lang/Float;

    .line 276
    invoke-virtual {v2}, Ljava/lang/Float;->floatValue()F

    move-result v2

    invoke-static {v1, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->computeFloatSize(IF)I

    move-result v1

    add-int/2addr v0, v1

    .line 277
    :cond_22
    return v0
.end method

.method public final mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;
    .locals 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v1, 0x0

    .line 278
    :cond_0
    :goto_0
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    move-result v0

    .line 279
    sparse-switch v0, :sswitch_data_0

    .line 281
    invoke-super {p0, p1, v0}, Lcom/google/protobuf/nano/ExtendableMessageNano;->storeUnknownField(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)Z

    move-result v0

    if-nez v0, :cond_0

    .line 282
    :sswitch_0
    return-object p0

    .line 283
    :sswitch_1
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageFps:Ljava/lang/Integer;

    goto :goto_0

    .line 285
    :sswitch_2
    const/16 v0, 0x12

    .line 286
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 287
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_2

    move v0, v1

    .line 288
    :goto_1
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 289
    if-eqz v0, :cond_1

    .line 290
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 291
    :cond_1
    :goto_2
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_3

    .line 292
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 293
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 294
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 295
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 287
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_1

    .line 296
    :cond_3
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 297
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 298
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto :goto_0

    .line 300
    :sswitch_3
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->memoryConsumptionKilobytes:Ljava/lang/Integer;

    goto :goto_0

    .line 302
    :sswitch_4
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v0

    invoke-static {v0}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->throttleSkinTemperatureCelsius:Ljava/lang/Float;

    goto :goto_0

    .line 304
    :sswitch_5
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v0

    invoke-static {v0}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->vrMaxSkinTemperatureCelsius:Ljava/lang/Float;

    goto :goto_0

    .line 306
    :sswitch_6
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v0

    invoke-static {v0}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->shutdownSkinTemperatureCelsius:Ljava/lang/Float;

    goto/16 :goto_0

    .line 308
    :sswitch_7
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    if-nez v0, :cond_4

    .line 309
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;-><init>()V

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    .line 310
    :cond_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    goto/16 :goto_0

    .line 312
    :sswitch_8
    const/16 v0, 0x42

    .line 313
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 314
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_6

    move v0, v1

    .line 315
    :goto_3
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 316
    if-eqz v0, :cond_5

    .line 317
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 318
    :cond_5
    :goto_4
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_7

    .line 319
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 320
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 321
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 322
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 314
    :cond_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_3

    .line 323
    :cond_7
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 324
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 325
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 327
    :sswitch_9
    const/16 v0, 0x4a

    .line 328
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 329
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_9

    move v0, v1

    .line 330
    :goto_5
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 331
    if-eqz v0, :cond_8

    .line 332
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 333
    :cond_8
    :goto_6
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_a

    .line 334
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 335
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 336
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 337
    add-int/lit8 v0, v0, 0x1

    goto :goto_6

    .line 329
    :cond_9
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_5

    .line 338
    :cond_a
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 339
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 340
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 342
    :sswitch_a
    const/16 v0, 0x52

    .line 343
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 344
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_c

    move v0, v1

    .line 345
    :goto_7
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 346
    if-eqz v0, :cond_b

    .line 347
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 348
    :cond_b
    :goto_8
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_d

    .line 349
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 350
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 351
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 352
    add-int/lit8 v0, v0, 0x1

    goto :goto_8

    .line 344
    :cond_c
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_7

    .line 353
    :cond_d
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 354
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 355
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 357
    :sswitch_b
    const/16 v0, 0x5a

    .line 358
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 359
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_f

    move v0, v1

    .line 360
    :goto_9
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 361
    if-eqz v0, :cond_e

    .line 362
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 363
    :cond_e
    :goto_a
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_10

    .line 364
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 365
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 366
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 367
    add-int/lit8 v0, v0, 0x1

    goto :goto_a

    .line 359
    :cond_f
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_9

    .line 368
    :cond_10
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 369
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 370
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 372
    :sswitch_c
    const/16 v0, 0x62

    .line 373
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 374
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_12

    move v0, v1

    .line 375
    :goto_b
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 376
    if-eqz v0, :cond_11

    .line 377
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 378
    :cond_11
    :goto_c
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_13

    .line 379
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 380
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 381
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 382
    add-int/lit8 v0, v0, 0x1

    goto :goto_c

    .line 374
    :cond_12
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_b

    .line 383
    :cond_13
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 384
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 385
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 387
    :sswitch_d
    const/16 v0, 0x6a

    .line 388
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 389
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-nez v0, :cond_15

    move v0, v1

    .line 390
    :goto_d
    add-int/2addr v2, v0

    new-array v2, v2, [Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    .line 391
    if-eqz v0, :cond_14

    .line 392
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 393
    :cond_14
    :goto_e
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_16

    .line 394
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 395
    aget-object v3, v2, v0

    invoke-virtual {p1, v3}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 396
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 397
    add-int/lit8 v0, v0, 0x1

    goto :goto_e

    .line 389
    :cond_15
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    goto :goto_d

    .line 398
    :cond_16
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;-><init>()V

    aput-object v3, v2, v0

    .line 399
    aget-object v0, v2, v0

    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readMessage(Lcom/google/protobuf/nano/MessageNano;)V

    .line 400
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    goto/16 :goto_0

    .line 402
    :sswitch_e
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readInt32()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->thermalEventFlags:Ljava/lang/Integer;

    goto/16 :goto_0

    .line 404
    :sswitch_f
    const/16 v0, 0x7d

    .line 405
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 406
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    if-nez v0, :cond_18

    move v0, v1

    .line 407
    :goto_f
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 408
    if-eqz v0, :cond_17

    .line 409
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 410
    :cond_17
    :goto_10
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_19

    .line 411
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 412
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 413
    add-int/lit8 v0, v0, 0x1

    goto :goto_10

    .line 406
    :cond_18
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    array-length v0, v0

    goto :goto_f

    .line 414
    :cond_19
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 415
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    goto/16 :goto_0

    .line 417
    :sswitch_10
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 418
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 419
    div-int/lit8 v3, v0, 0x4

    .line 420
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    if-nez v0, :cond_1b

    move v0, v1

    .line 421
    :goto_11
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 422
    if-eqz v0, :cond_1a

    .line 423
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 424
    :cond_1a
    :goto_12
    array-length v4, v3

    if-ge v0, v4, :cond_1c

    .line 425
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 426
    add-int/lit8 v0, v0, 0x1

    goto :goto_12

    .line 420
    :cond_1b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    array-length v0, v0

    goto :goto_11

    .line 427
    :cond_1c
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    .line 428
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 430
    :sswitch_11
    const/16 v0, 0x85

    .line 431
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 432
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    if-nez v0, :cond_1e

    move v0, v1

    .line 433
    :goto_13
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 434
    if-eqz v0, :cond_1d

    .line 435
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 436
    :cond_1d
    :goto_14
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_1f

    .line 437
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 438
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 439
    add-int/lit8 v0, v0, 0x1

    goto :goto_14

    .line 432
    :cond_1e
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    array-length v0, v0

    goto :goto_13

    .line 440
    :cond_1f
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 441
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    goto/16 :goto_0

    .line 443
    :sswitch_12
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 444
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 445
    div-int/lit8 v3, v0, 0x4

    .line 446
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    if-nez v0, :cond_21

    move v0, v1

    .line 447
    :goto_15
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 448
    if-eqz v0, :cond_20

    .line 449
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 450
    :cond_20
    :goto_16
    array-length v4, v3

    if-ge v0, v4, :cond_22

    .line 451
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 452
    add-int/lit8 v0, v0, 0x1

    goto :goto_16

    .line 446
    :cond_21
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    array-length v0, v0

    goto :goto_15

    .line 453
    :cond_22
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    .line 454
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 456
    :sswitch_13
    const/16 v0, 0x8d

    .line 457
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 458
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    if-nez v0, :cond_24

    move v0, v1

    .line 459
    :goto_17
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 460
    if-eqz v0, :cond_23

    .line 461
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 462
    :cond_23
    :goto_18
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_25

    .line 463
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 464
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 465
    add-int/lit8 v0, v0, 0x1

    goto :goto_18

    .line 458
    :cond_24
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    array-length v0, v0

    goto :goto_17

    .line 466
    :cond_25
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 467
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    goto/16 :goto_0

    .line 469
    :sswitch_14
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 470
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 471
    div-int/lit8 v3, v0, 0x4

    .line 472
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    if-nez v0, :cond_27

    move v0, v1

    .line 473
    :goto_19
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 474
    if-eqz v0, :cond_26

    .line 475
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 476
    :cond_26
    :goto_1a
    array-length v4, v3

    if-ge v0, v4, :cond_28

    .line 477
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 478
    add-int/lit8 v0, v0, 0x1

    goto :goto_1a

    .line 472
    :cond_27
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    array-length v0, v0

    goto :goto_19

    .line 479
    :cond_28
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    .line 480
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 482
    :sswitch_15
    const/16 v0, 0x95

    .line 483
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 484
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    if-nez v0, :cond_2a

    move v0, v1

    .line 485
    :goto_1b
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 486
    if-eqz v0, :cond_29

    .line 487
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 488
    :cond_29
    :goto_1c
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_2b

    .line 489
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 490
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 491
    add-int/lit8 v0, v0, 0x1

    goto :goto_1c

    .line 484
    :cond_2a
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    array-length v0, v0

    goto :goto_1b

    .line 492
    :cond_2b
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 493
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    goto/16 :goto_0

    .line 495
    :sswitch_16
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 496
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 497
    div-int/lit8 v3, v0, 0x4

    .line 498
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    if-nez v0, :cond_2d

    move v0, v1

    .line 499
    :goto_1d
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 500
    if-eqz v0, :cond_2c

    .line 501
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 502
    :cond_2c
    :goto_1e
    array-length v4, v3

    if-ge v0, v4, :cond_2e

    .line 503
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 504
    add-int/lit8 v0, v0, 0x1

    goto :goto_1e

    .line 498
    :cond_2d
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    array-length v0, v0

    goto :goto_1d

    .line 505
    :cond_2e
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    .line 506
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 508
    :sswitch_17
    const/16 v0, 0x9d

    .line 509
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 510
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    if-nez v0, :cond_30

    move v0, v1

    .line 511
    :goto_1f
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 512
    if-eqz v0, :cond_2f

    .line 513
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 514
    :cond_2f
    :goto_20
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_31

    .line 515
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 516
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 517
    add-int/lit8 v0, v0, 0x1

    goto :goto_20

    .line 510
    :cond_30
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    array-length v0, v0

    goto :goto_1f

    .line 518
    :cond_31
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 519
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    goto/16 :goto_0

    .line 521
    :sswitch_18
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 522
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 523
    div-int/lit8 v3, v0, 0x4

    .line 524
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    if-nez v0, :cond_33

    move v0, v1

    .line 525
    :goto_21
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 526
    if-eqz v0, :cond_32

    .line 527
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 528
    :cond_32
    :goto_22
    array-length v4, v3

    if-ge v0, v4, :cond_34

    .line 529
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 530
    add-int/lit8 v0, v0, 0x1

    goto :goto_22

    .line 524
    :cond_33
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    array-length v0, v0

    goto :goto_21

    .line 531
    :cond_34
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    .line 532
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 534
    :sswitch_19
    const/16 v0, 0xa5

    .line 535
    invoke-static {p1, v0}, Lcom/google/protobuf/nano/WireFormatNano;->getRepeatedFieldArrayLength(Lcom/google/protobuf/nano/CodedInputByteBufferNano;I)I

    move-result v2

    .line 536
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    if-nez v0, :cond_36

    move v0, v1

    .line 537
    :goto_23
    add-int/2addr v2, v0

    new-array v2, v2, [F

    .line 538
    if-eqz v0, :cond_35

    .line 539
    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    invoke-static {v3, v1, v2, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 540
    :cond_35
    :goto_24
    array-length v3, v2

    add-int/lit8 v3, v3, -0x1

    if-ge v0, v3, :cond_37

    .line 541
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 542
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readTag()I

    .line 543
    add-int/lit8 v0, v0, 0x1

    goto :goto_24

    .line 536
    :cond_36
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    array-length v0, v0

    goto :goto_23

    .line 544
    :cond_37
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v3

    aput v3, v2, v0

    .line 545
    iput-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    goto/16 :goto_0

    .line 547
    :sswitch_1a
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readRawVarint32()I

    move-result v0

    .line 548
    invoke-virtual {p1, v0}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->pushLimit(I)I

    move-result v2

    .line 549
    div-int/lit8 v3, v0, 0x4

    .line 550
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    if-nez v0, :cond_39

    move v0, v1

    .line 551
    :goto_25
    add-int/2addr v3, v0

    new-array v3, v3, [F

    .line 552
    if-eqz v0, :cond_38

    .line 553
    iget-object v4, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    invoke-static {v4, v1, v3, v1, v0}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    .line 554
    :cond_38
    :goto_26
    array-length v4, v3

    if-ge v0, v4, :cond_3a

    .line 555
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v4

    aput v4, v3, v0

    .line 556
    add-int/lit8 v0, v0, 0x1

    goto :goto_26

    .line 550
    :cond_39
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    array-length v0, v0

    goto :goto_25

    .line 557
    :cond_3a
    iput-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    .line 558
    invoke-virtual {p1, v2}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->popLimit(I)V

    goto/16 :goto_0

    .line 560
    :sswitch_1b
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v0

    invoke-static {v0}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageAppFps:Ljava/lang/Float;

    goto/16 :goto_0

    .line 562
    :sswitch_1c
    invoke-virtual {p1}, Lcom/google/protobuf/nano/CodedInputByteBufferNano;->readFloat()F

    move-result v0

    invoke-static {v0}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v0

    iput-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->edsFps:Ljava/lang/Float;

    goto/16 :goto_0

    .line 279
    :sswitch_data_0
    .sparse-switch
        0x0 -> :sswitch_0
        0x8 -> :sswitch_1
        0x12 -> :sswitch_2
        0x18 -> :sswitch_3
        0x25 -> :sswitch_4
        0x2d -> :sswitch_5
        0x35 -> :sswitch_6
        0x3a -> :sswitch_7
        0x42 -> :sswitch_8
        0x4a -> :sswitch_9
        0x52 -> :sswitch_a
        0x5a -> :sswitch_b
        0x62 -> :sswitch_c
        0x6a -> :sswitch_d
        0x70 -> :sswitch_e
        0x7a -> :sswitch_10
        0x7d -> :sswitch_f
        0x82 -> :sswitch_12
        0x85 -> :sswitch_11
        0x8a -> :sswitch_14
        0x8d -> :sswitch_13
        0x92 -> :sswitch_16
        0x95 -> :sswitch_15
        0x9a -> :sswitch_18
        0x9d -> :sswitch_17
        0xa2 -> :sswitch_1a
        0xa5 -> :sswitch_19
        0xad -> :sswitch_1b
        0xb5 -> :sswitch_1c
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
    .line 566
    invoke-virtual {p0, p1}, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->mergeFrom(Lcom/google/protobuf/nano/CodedInputByteBufferNano;)Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;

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
    const/4 v1, 0x0

    .line 90
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageFps:Ljava/lang/Integer;

    if-eqz v0, :cond_0

    .line 91
    const/4 v0, 0x1

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageFps:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 92
    :cond_0
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_2

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_2

    move v0, v1

    .line 93
    :goto_0
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_2

    .line 94
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->frameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 95
    if-eqz v2, :cond_1

    .line 96
    const/4 v3, 0x2

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 97
    :cond_1
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 98
    :cond_2
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->memoryConsumptionKilobytes:Ljava/lang/Integer;

    if-eqz v0, :cond_3

    .line 99
    const/4 v0, 0x3

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->memoryConsumptionKilobytes:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 100
    :cond_3
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->throttleSkinTemperatureCelsius:Ljava/lang/Float;

    if-eqz v0, :cond_4

    .line 101
    const/4 v0, 0x4

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->throttleSkinTemperatureCelsius:Ljava/lang/Float;

    invoke-virtual {v2}, Ljava/lang/Float;->floatValue()F

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 102
    :cond_4
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->vrMaxSkinTemperatureCelsius:Ljava/lang/Float;

    if-eqz v0, :cond_5

    .line 103
    const/4 v0, 0x5

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->vrMaxSkinTemperatureCelsius:Ljava/lang/Float;

    invoke-virtual {v2}, Ljava/lang/Float;->floatValue()F

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 104
    :cond_5
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->shutdownSkinTemperatureCelsius:Ljava/lang/Float;

    if-eqz v0, :cond_6

    .line 105
    const/4 v0, 0x6

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->shutdownSkinTemperatureCelsius:Ljava/lang/Float;

    invoke-virtual {v2}, Ljava/lang/Float;->floatValue()F

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 106
    :cond_6
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    if-eqz v0, :cond_7

    .line 107
    const/4 v0, 0x7

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->timeSeriesData:Lcom/google/common/logging/nano/Vr$VREvent$TimeSeriesData;

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 108
    :cond_7
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_9

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_9

    move v0, v1

    .line 109
    :goto_1
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_9

    .line 110
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->appRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 111
    if-eqz v2, :cond_8

    .line 112
    const/16 v3, 0x8

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 113
    :cond_8
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 114
    :cond_9
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_b

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_b

    move v0, v1

    .line 115
    :goto_2
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_b

    .line 116
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->presentTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 117
    if-eqz v2, :cond_a

    .line 118
    const/16 v3, 0x9

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 119
    :cond_a
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 120
    :cond_b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_d

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_d

    move v0, v1

    .line 121
    :goto_3
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_d

    .line 122
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->totalRenderTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 123
    if-eqz v2, :cond_c

    .line 124
    const/16 v3, 0xa

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 125
    :cond_c
    add-int/lit8 v0, v0, 0x1

    goto :goto_3

    .line 126
    :cond_d
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_f

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_f

    move v0, v1

    .line 127
    :goto_4
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_f

    .line 128
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->postFrameTime:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 129
    if-eqz v2, :cond_e

    .line 130
    const/16 v3, 0xb

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 131
    :cond_e
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 132
    :cond_f
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_11

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_11

    move v0, v1

    .line 133
    :goto_5
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_11

    .line 134
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->consecutiveDroppedFrames:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 135
    if-eqz v2, :cond_10

    .line 136
    const/16 v3, 0xc

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 137
    :cond_10
    add-int/lit8 v0, v0, 0x1

    goto :goto_5

    .line 138
    :cond_11
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    if-eqz v0, :cond_13

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v0, v0

    if-lez v0, :cond_13

    move v0, v1

    .line 139
    :goto_6
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    array-length v2, v2

    if-ge v0, v2, :cond_13

    .line 140
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->scanlineRacingVsyncOvershootUs:[Lcom/google/common/logging/nano/Vr$VREvent$HistogramBucket;

    aget-object v2, v2, v0

    .line 141
    if-eqz v2, :cond_12

    .line 142
    const/16 v3, 0xd

    invoke-virtual {p1, v3, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeMessage(ILcom/google/protobuf/nano/MessageNano;)V

    .line 143
    :cond_12
    add-int/lit8 v0, v0, 0x1

    goto :goto_6

    .line 144
    :cond_13
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->thermalEventFlags:Ljava/lang/Integer;

    if-eqz v0, :cond_14

    .line 145
    const/16 v0, 0xe

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->thermalEventFlags:Ljava/lang/Integer;

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeInt32(II)V

    .line 146
    :cond_14
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    if-eqz v0, :cond_15

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_15

    move v0, v1

    .line 147
    :goto_7
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    array-length v2, v2

    if-ge v0, v2, :cond_15

    .line 148
    const/16 v2, 0xf

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuThrottlingTemperature:[F

    aget v3, v3, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 149
    add-int/lit8 v0, v0, 0x1

    goto :goto_7

    .line 150
    :cond_15
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    if-eqz v0, :cond_16

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_16

    move v0, v1

    .line 151
    :goto_8
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    array-length v2, v2

    if-ge v0, v2, :cond_16

    .line 152
    const/16 v2, 0x10

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuThrottlingTemperature:[F

    aget v3, v3, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 153
    add-int/lit8 v0, v0, 0x1

    goto :goto_8

    .line 154
    :cond_16
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    if-eqz v0, :cond_17

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_17

    move v0, v1

    .line 155
    :goto_9
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    array-length v2, v2

    if-ge v0, v2, :cond_17

    .line 156
    const/16 v2, 0x11

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryThrottlingTemperature:[F

    aget v3, v3, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 157
    add-int/lit8 v0, v0, 0x1

    goto :goto_9

    .line 158
    :cond_17
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    if-eqz v0, :cond_18

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_18

    move v0, v1

    .line 159
    :goto_a
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    array-length v2, v2

    if-ge v0, v2, :cond_18

    .line 160
    const/16 v2, 0x12

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->cpuShutdownTemperature:[F

    aget v3, v3, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 161
    add-int/lit8 v0, v0, 0x1

    goto :goto_a

    .line 162
    :cond_18
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    if-eqz v0, :cond_19

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_19

    move v0, v1

    .line 163
    :goto_b
    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    array-length v2, v2

    if-ge v0, v2, :cond_19

    .line 164
    const/16 v2, 0x13

    iget-object v3, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->gpuShutdownTemperature:[F

    aget v3, v3, v0

    invoke-virtual {p1, v2, v3}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 165
    add-int/lit8 v0, v0, 0x1

    goto :goto_b

    .line 166
    :cond_19
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    if-eqz v0, :cond_1a

    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    array-length v0, v0

    if-lez v0, :cond_1a

    .line 167
    :goto_c
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    array-length v0, v0

    if-ge v1, v0, :cond_1a

    .line 168
    const/16 v0, 0x14

    iget-object v2, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->batteryShutdownTemperature:[F

    aget v2, v2, v1

    invoke-virtual {p1, v0, v2}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 169
    add-int/lit8 v1, v1, 0x1

    goto :goto_c

    .line 170
    :cond_1a
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageAppFps:Ljava/lang/Float;

    if-eqz v0, :cond_1b

    .line 171
    const/16 v0, 0x15

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->averageAppFps:Ljava/lang/Float;

    invoke-virtual {v1}, Ljava/lang/Float;->floatValue()F

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 172
    :cond_1b
    iget-object v0, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->edsFps:Ljava/lang/Float;

    if-eqz v0, :cond_1c

    .line 173
    const/16 v0, 0x16

    iget-object v1, p0, Lcom/google/common/logging/nano/Vr$VREvent$PerformanceStats;->edsFps:Ljava/lang/Float;

    invoke-virtual {v1}, Ljava/lang/Float;->floatValue()F

    move-result v1

    invoke-virtual {p1, v0, v1}, Lcom/google/protobuf/nano/CodedOutputByteBufferNano;->writeFloat(IF)V

    .line 174
    :cond_1c
    invoke-super {p0, p1}, Lcom/google/protobuf/nano/ExtendableMessageNano;->writeTo(Lcom/google/protobuf/nano/CodedOutputByteBufferNano;)V

    .line 175
    return-void
.end method
