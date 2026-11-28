.class public Lcom/google/vrtoolkit/cardboard/SensorReadingStats;
.super Ljava/lang/Object;
.source "SourceFile"


# static fields
.field private static final TAG:Ljava/lang/String;


# instance fields
.field private numAxes:I

.field private sampleBuf:[[F

.field private sampleBufSize:I

.field private samplesAdded:I

.field private writePos:I


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 44
    const-class v0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;

    invoke-virtual {v0}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->TAG:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>(II)V
    .locals 2

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    iput p1, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBufSize:I

    .line 3
    iput p2, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->numAxes:I

    .line 4
    if-gtz p1, :cond_0

    .line 5
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "sampleBufSize is invalid."

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 6
    :cond_0
    if-gtz p2, :cond_1

    .line 7
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "numAxes is invalid."

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 8
    :cond_1
    filled-new-array {p1, p2}, [I

    move-result-object v0

    sget-object v1, Ljava/lang/Float;->TYPE:Ljava/lang/Class;

    invoke-static {v1, v0}, Ljava/lang/reflect/Array;->newInstance(Ljava/lang/Class;[I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [[F

    iput-object v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBuf:[[F

    .line 9
    return-void
.end method


# virtual methods
.method public addSample([F)V
    .locals 3

    .prologue
    .line 10
    array-length v0, p1

    iget v1, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->numAxes:I

    if-ge v0, v1, :cond_0

    .line 11
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "values.length is less than # of axes."

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 12
    :cond_0
    iget v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->writePos:I

    add-int/lit8 v0, v0, 0x1

    iget v1, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBufSize:I

    rem-int/2addr v0, v1

    iput v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->writePos:I

    .line 13
    const/4 v0, 0x0

    :goto_0
    iget v1, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->numAxes:I

    if-ge v0, v1, :cond_1

    .line 14
    iget-object v1, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBuf:[[F

    iget v2, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->writePos:I

    aget-object v1, v1, v2

    aget v2, p1, v0

    aput v2, v1, v0

    .line 15
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 16
    :cond_1
    iget v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->samplesAdded:I

    add-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->samplesAdded:I

    .line 17
    return-void
.end method

.method public getAverage(I)F
    .locals 4

    .prologue
    .line 22
    invoke-virtual {p0}, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->statsAvailable()Z

    move-result v0

    if-nez v0, :cond_0

    .line 23
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "Average not available. Not enough samples."

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 24
    :cond_0
    if-ltz p1, :cond_1

    iget v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->numAxes:I

    if-lt p1, v0, :cond_2

    .line 25
    :cond_1
    new-instance v0, Ljava/lang/IllegalStateException;

    iget v1, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->numAxes:I

    add-int/lit8 v1, v1, -0x1

    const/16 v2, 0x26

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v2, "axis must be between 0 and "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 26
    :cond_2
    const/4 v1, 0x0

    .line 27
    const/4 v0, 0x0

    :goto_0
    iget v2, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBufSize:I

    if-ge v0, v2, :cond_3

    .line 28
    iget-object v2, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBuf:[[F

    aget-object v2, v2, v0

    aget v2, v2, p1

    add-float/2addr v1, v2

    .line 29
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 30
    :cond_3
    iget v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBufSize:I

    int-to-float v0, v0

    div-float v0, v1, v0

    return v0
.end method

.method public getMaxAbsoluteDeviation()F
    .locals 3

    .prologue
    .line 39
    const/4 v1, 0x0

    .line 40
    const/4 v0, 0x0

    :goto_0
    iget v2, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->numAxes:I

    if-ge v0, v2, :cond_0

    .line 41
    invoke-virtual {p0, v0}, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->getMaxAbsoluteDeviation(I)F

    move-result v2

    invoke-static {v1, v2}, Ljava/lang/Math;->max(FF)F

    move-result v1

    .line 42
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 43
    :cond_0
    return v1
.end method

.method public getMaxAbsoluteDeviation(I)F
    .locals 4

    .prologue
    .line 31
    if-ltz p1, :cond_0

    iget v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->numAxes:I

    if-lt p1, v0, :cond_1

    .line 32
    :cond_0
    new-instance v0, Ljava/lang/IllegalStateException;

    iget v1, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->numAxes:I

    add-int/lit8 v1, v1, -0x1

    const/16 v2, 0x26

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v2, "axis must be between 0 and "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 33
    :cond_1
    invoke-virtual {p0, p1}, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->getAverage(I)F

    move-result v2

    .line 34
    const/4 v1, 0x0

    .line 35
    const/4 v0, 0x0

    :goto_0
    iget v3, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBufSize:I

    if-ge v0, v3, :cond_2

    .line 36
    iget-object v3, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBuf:[[F

    aget-object v3, v3, v0

    aget v3, v3, p1

    sub-float/2addr v3, v2

    invoke-static {v3}, Ljava/lang/Math;->abs(F)F

    move-result v3

    invoke-static {v3, v1}, Ljava/lang/Math;->max(FF)F

    move-result v1

    .line 37
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 38
    :cond_2
    return v1
.end method

.method public reset()V
    .locals 1

    .prologue
    const/4 v0, 0x0

    .line 18
    iput v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->samplesAdded:I

    .line 19
    iput v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->writePos:I

    .line 20
    return-void
.end method

.method public statsAvailable()Z
    .locals 2

    .prologue
    .line 21
    iget v0, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->samplesAdded:I

    iget v1, p0, Lcom/google/vrtoolkit/cardboard/SensorReadingStats;->sampleBufSize:I

    if-lt v0, v1, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method
