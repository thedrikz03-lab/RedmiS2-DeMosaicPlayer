.class public Lcom/twobigears/audio360/TBVector;
.super Ljava/lang/Object;
.source "TBVector.java"


# instance fields
.field protected transient swigCMemOwn:Z

.field private transient swigCPtr:J


# direct methods
.method public constructor <init>()V
    .locals 3

    .prologue
    .line 63
    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->new_TBVector__SWIG_0()J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {p0, v0, v1, v2}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    .line 64
    return-void
.end method

.method public constructor <init>(F)V
    .locals 3
    .param p1, "value"    # F

    .prologue
    .line 71
    invoke-static {p1}, Lcom/twobigears/audio360/Audio360JNI;->new_TBVector__SWIG_2(F)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {p0, v0, v1, v2}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    .line 72
    return-void
.end method

.method public constructor <init>(FFF)V
    .locals 3
    .param p1, "xValue"    # F
    .param p2, "yValue"    # F
    .param p3, "zValue"    # F

    .prologue
    .line 67
    invoke-static {p1, p2, p3}, Lcom/twobigears/audio360/Audio360JNI;->new_TBVector__SWIG_1(FFF)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {p0, v0, v1, v2}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    .line 68
    return-void
.end method

.method protected constructor <init>(JZ)V
    .locals 1
    .param p1, "cPtr"    # J
    .param p3, "cMemoryOwn"    # Z

    .prologue
    .line 15
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 16
    iput-boolean p3, p0, Lcom/twobigears/audio360/TBVector;->swigCMemOwn:Z

    .line 17
    iput-wide p1, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    .line 18
    return-void
.end method

.method public static Angle(Lcom/twobigears/audio360/TBVector;Lcom/twobigears/audio360/TBVector;)F
    .locals 6
    .param p0, "vectorA"    # Lcom/twobigears/audio360/TBVector;
    .param p1, "vectorB"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 95
    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_Angle(JLcom/twobigears/audio360/TBVector;JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public static CrossProduct(Lcom/twobigears/audio360/TBVector;Lcom/twobigears/audio360/TBVector;)Lcom/twobigears/audio360/TBVector;
    .locals 7
    .param p0, "vectorA"    # Lcom/twobigears/audio360/TBVector;
    .param p1, "vectorB"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 75
    new-instance v6, Lcom/twobigears/audio360/TBVector;

    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_CrossProduct(JLcom/twobigears/audio360/TBVector;JLcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {v6, v0, v1, v2}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v6
.end method

.method public static DotProduct(Lcom/twobigears/audio360/TBVector;Lcom/twobigears/audio360/TBVector;)F
    .locals 6
    .param p0, "vectorA"    # Lcom/twobigears/audio360/TBVector;
    .param p1, "vectorB"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 91
    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_DotProduct(JLcom/twobigears/audio360/TBVector;JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public static clampMagnitude(Lcom/twobigears/audio360/TBVector;F)V
    .locals 2
    .param p0, "vector"    # Lcom/twobigears/audio360/TBVector;
    .param p1, "maxValue"    # F

    .prologue
    .line 103
    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_clampMagnitude(JLcom/twobigears/audio360/TBVector;F)V

    .line 104
    return-void
.end method

.method public static forward()Lcom/twobigears/audio360/TBVector;
    .locals 4

    .prologue
    .line 83
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_forward()J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method protected static getCPtr(Lcom/twobigears/audio360/TBVector;)J
    .locals 2
    .param p0, "obj"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 21
    if-nez p0, :cond_0

    const-wide/16 v0, 0x0

    :goto_0
    return-wide v0

    :cond_0
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    goto :goto_0
.end method

.method public static getVectorFromAziEle(FF)Lcom/twobigears/audio360/TBVector;
    .locals 4
    .param p0, "azimuth"    # F
    .param p1, "elevation"    # F

    .prologue
    .line 135
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    invoke-static {p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_getVectorFromAziEle(FF)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public static getVectorFromEuler(Lcom/twobigears/audio360/TBVector;)Lcom/twobigears/audio360/TBVector;
    .locals 4
    .param p0, "eulerAngles"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 139
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v2

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_getVectorFromEuler(JLcom/twobigears/audio360/TBVector;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public static magSquared(Lcom/twobigears/audio360/TBVector;)F
    .locals 2
    .param p0, "vector"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 107
    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_magSquared(JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public static magnitude(Lcom/twobigears/audio360/TBVector;)F
    .locals 2
    .param p0, "vector"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 99
    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_magnitude(JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public static normalise(Lcom/twobigears/audio360/TBVector;)V
    .locals 2
    .param p0, "vector"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 111
    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_normalise(JLcom/twobigears/audio360/TBVector;)V

    .line 112
    return-void
.end method

.method public static rotateByVectors(Lcom/twobigears/audio360/TBVector;Lcom/twobigears/audio360/TBVector;Lcom/twobigears/audio360/TBVector;)V
    .locals 9
    .param p0, "forwardVector"    # Lcom/twobigears/audio360/TBVector;
    .param p1, "upVector"    # Lcom/twobigears/audio360/TBVector;
    .param p2, "rotatedVectorOut"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 123
    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    invoke-static {p2}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v6

    move-object v2, p0

    move-object v5, p1

    move-object v8, p2

    invoke-static/range {v0 .. v8}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_rotateByVectors(JLcom/twobigears/audio360/TBVector;JLcom/twobigears/audio360/TBVector;JLcom/twobigears/audio360/TBVector;)V

    .line 124
    return-void
.end method

.method public static up()Lcom/twobigears/audio360/TBVector;
    .locals 4

    .prologue
    .line 87
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_up()J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public static zero()Lcom/twobigears/audio360/TBVector;
    .locals 4

    .prologue
    .line 79
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_zero()J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method


# virtual methods
.method public abs()V
    .locals 2

    .prologue
    .line 119
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_abs__SWIG_0(JLcom/twobigears/audio360/TBVector;)V

    .line 120
    return-void
.end method

.method public declared-synchronized delete()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 29
    monitor-enter p0

    :try_start_0
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_1

    .line 30
    iget-boolean v0, p0, Lcom/twobigears/audio360/TBVector;->swigCMemOwn:Z

    if-eqz v0, :cond_0

    .line 31
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360/TBVector;->swigCMemOwn:Z

    .line 32
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1}, Lcom/twobigears/audio360/Audio360JNI;->delete_TBVector(J)V

    .line 34
    :cond_0
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 36
    :cond_1
    monitor-exit p0

    return-void

    .line 29
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method protected finalize()V
    .locals 0

    .prologue
    .line 25
    invoke-virtual {p0}, Lcom/twobigears/audio360/TBVector;->delete()V

    .line 26
    return-void
.end method

.method public getX()F
    .locals 2

    .prologue
    .line 43
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_x_get(JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public getY()F
    .locals 2

    .prologue
    .line 51
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_y_get(JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public getZ()F
    .locals 2

    .prologue
    .line 59
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_z_get(JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public max_val()F
    .locals 2

    .prologue
    .line 131
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_max_val(JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public min_val()F
    .locals 2

    .prologue
    .line 127
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_min_val(JLcom/twobigears/audio360/TBVector;)F

    move-result v0

    return v0
.end method

.method public set(FFF)V
    .locals 6
    .param p1, "xValue"    # F
    .param p2, "yValue"    # F
    .param p3, "zValue"    # F

    .prologue
    .line 115
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    move-object v2, p0

    move v3, p1

    move v4, p2

    move v5, p3

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_set(JLcom/twobigears/audio360/TBVector;FFF)V

    .line 116
    return-void
.end method

.method public setX(F)V
    .locals 2
    .param p1, "value"    # F

    .prologue
    .line 39
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_x_set(JLcom/twobigears/audio360/TBVector;F)V

    .line 40
    return-void
.end method

.method public setY(F)V
    .locals 2
    .param p1, "value"    # F

    .prologue
    .line 47
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_y_set(JLcom/twobigears/audio360/TBVector;F)V

    .line 48
    return-void
.end method

.method public setZ(F)V
    .locals 2
    .param p1, "value"    # F

    .prologue
    .line 55
    iget-wide v0, p0, Lcom/twobigears/audio360/TBVector;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBVector_z_set(JLcom/twobigears/audio360/TBVector;F)V

    .line 56
    return-void
.end method
