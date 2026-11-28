.class public Lcom/twobigears/audio360/TBQuat;
.super Ljava/lang/Object;
.source "TBQuat.java"


# instance fields
.field protected transient swigCMemOwn:Z

.field private transient swigCPtr:J


# direct methods
.method public constructor <init>()V
    .locals 3

    .prologue
    .line 71
    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->new_TBQuat__SWIG_0()J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {p0, v0, v1, v2}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    .line 72
    return-void
.end method

.method public constructor <init>(FFFF)V
    .locals 3
    .param p1, "xValue"    # F
    .param p2, "yValue"    # F
    .param p3, "zValue"    # F
    .param p4, "wValue"    # F

    .prologue
    .line 75
    invoke-static {p1, p2, p3, p4}, Lcom/twobigears/audio360/Audio360JNI;->new_TBQuat__SWIG_1(FFFF)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {p0, v0, v1, v2}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    .line 76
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
    iput-boolean p3, p0, Lcom/twobigears/audio360/TBQuat;->swigCMemOwn:Z

    .line 17
    iput-wide p1, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    .line 18
    return-void
.end method

.method public constructor <init>(Lcom/twobigears/audio360/TBQuat;)V
    .locals 3
    .param p1, "quat"    # Lcom/twobigears/audio360/TBQuat;

    .prologue
    .line 79
    invoke-static {p1}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v0

    invoke-static {v0, v1, p1}, Lcom/twobigears/audio360/Audio360JNI;->new_TBQuat__SWIG_2(JLcom/twobigears/audio360/TBQuat;)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {p0, v0, v1, v2}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    .line 80
    return-void
.end method

.method public static antiRotateVectorByQuat(Lcom/twobigears/audio360/TBQuat;Lcom/twobigears/audio360/TBVector;)Lcom/twobigears/audio360/TBVector;
    .locals 7
    .param p0, "rotQuat"    # Lcom/twobigears/audio360/TBQuat;
    .param p1, "vector"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 99
    new-instance v6, Lcom/twobigears/audio360/TBVector;

    invoke-static {p0}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_antiRotateVectorByQuat(JLcom/twobigears/audio360/TBQuat;JLcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {v6, v0, v1, v2}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v6
.end method

.method protected static getCPtr(Lcom/twobigears/audio360/TBQuat;)J
    .locals 2
    .param p0, "obj"    # Lcom/twobigears/audio360/TBQuat;

    .prologue
    .line 21
    if-nez p0, :cond_0

    const-wide/16 v0, 0x0

    :goto_0
    return-wide v0

    :cond_0
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    goto :goto_0
.end method

.method public static getEulerAnglesFromQuat(Lcom/twobigears/audio360/TBQuat;)Lcom/twobigears/audio360/TBVector;
    .locals 4
    .param p0, "q"    # Lcom/twobigears/audio360/TBQuat;

    .prologue
    .line 87
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    invoke-static {p0}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v2

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_getEulerAnglesFromQuat(JLcom/twobigears/audio360/TBQuat;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public static getForwardFromQuat(Lcom/twobigears/audio360/TBQuat;)Lcom/twobigears/audio360/TBVector;
    .locals 4
    .param p0, "quat"    # Lcom/twobigears/audio360/TBQuat;

    .prologue
    .line 107
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    invoke-static {p0}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v2

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_getForwardFromQuat(JLcom/twobigears/audio360/TBQuat;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public static getFromToQuatRotation(Lcom/twobigears/audio360/TBVector;Lcom/twobigears/audio360/TBVector;)Lcom/twobigears/audio360/TBQuat;
    .locals 7
    .param p0, "fromVec"    # Lcom/twobigears/audio360/TBVector;
    .param p1, "toVec"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 103
    new-instance v6, Lcom/twobigears/audio360/TBQuat;

    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_getFromToQuatRotation(JLcom/twobigears/audio360/TBVector;JLcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {v6, v0, v1, v2}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    return-object v6
.end method

.method public static getQuatFromEulerAngles(FFF)Lcom/twobigears/audio360/TBQuat;
    .locals 4
    .param p0, "xRotation"    # F
    .param p1, "yRotation"    # F
    .param p2, "zRotation"    # F

    .prologue
    .line 83
    new-instance v0, Lcom/twobigears/audio360/TBQuat;

    invoke-static {p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_getQuatFromEulerAngles(FFF)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    return-object v0
.end method

.method public static getQuatFromForwardAndUpVectors(Lcom/twobigears/audio360/TBVector;Lcom/twobigears/audio360/TBVector;)Lcom/twobigears/audio360/TBQuat;
    .locals 7
    .param p0, "forwardVector"    # Lcom/twobigears/audio360/TBVector;
    .param p1, "upVector"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 115
    new-instance v6, Lcom/twobigears/audio360/TBQuat;

    invoke-static {p0}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_getQuatFromForwardAndUpVectors(JLcom/twobigears/audio360/TBVector;JLcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {v6, v0, v1, v2}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    return-object v6
.end method

.method public static getUpFromQuat(Lcom/twobigears/audio360/TBQuat;)Lcom/twobigears/audio360/TBVector;
    .locals 4
    .param p0, "quat"    # Lcom/twobigears/audio360/TBQuat;

    .prologue
    .line 111
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    invoke-static {p0}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v2

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_getUpFromQuat(JLcom/twobigears/audio360/TBQuat;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public static identity()Lcom/twobigears/audio360/TBQuat;
    .locals 4

    .prologue
    .line 119
    new-instance v0, Lcom/twobigears/audio360/TBQuat;

    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_identity()J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    return-object v0
.end method

.method public static quatProductUnNormalised(Lcom/twobigears/audio360/TBQuat;Lcom/twobigears/audio360/TBQuat;)Lcom/twobigears/audio360/TBQuat;
    .locals 7
    .param p0, "a"    # Lcom/twobigears/audio360/TBQuat;
    .param p1, "b"    # Lcom/twobigears/audio360/TBQuat;

    .prologue
    .line 91
    new-instance v6, Lcom/twobigears/audio360/TBQuat;

    invoke-static {p0}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_quatProductUnNormalised(JLcom/twobigears/audio360/TBQuat;JLcom/twobigears/audio360/TBQuat;)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {v6, v0, v1, v2}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    return-object v6
.end method

.method public static rotateVectorByQuat(Lcom/twobigears/audio360/TBQuat;Lcom/twobigears/audio360/TBVector;)Lcom/twobigears/audio360/TBVector;
    .locals 7
    .param p0, "quat"    # Lcom/twobigears/audio360/TBQuat;
    .param p1, "vector"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 95
    new-instance v6, Lcom/twobigears/audio360/TBVector;

    invoke-static {p0}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v0

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_rotateVectorByQuat(JLcom/twobigears/audio360/TBQuat;JLcom/twobigears/audio360/TBVector;)J

    move-result-wide v0

    const/4 v2, 0x1

    invoke-direct {v6, v0, v1, v2}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v6
.end method


# virtual methods
.method public declared-synchronized delete()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 29
    monitor-enter p0

    :try_start_0
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_1

    .line 30
    iget-boolean v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCMemOwn:Z

    if-eqz v0, :cond_0

    .line 31
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCMemOwn:Z

    .line 32
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1}, Lcom/twobigears/audio360/Audio360JNI;->delete_TBQuat(J)V

    .line 34
    :cond_0
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J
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
    invoke-virtual {p0}, Lcom/twobigears/audio360/TBQuat;->delete()V

    .line 26
    return-void
.end method

.method public getW()F
    .locals 2

    .prologue
    .line 67
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_w_get(JLcom/twobigears/audio360/TBQuat;)F

    move-result v0

    return v0
.end method

.method public getX()F
    .locals 2

    .prologue
    .line 43
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_x_get(JLcom/twobigears/audio360/TBQuat;)F

    move-result v0

    return v0
.end method

.method public getY()F
    .locals 2

    .prologue
    .line 51
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_y_get(JLcom/twobigears/audio360/TBQuat;)F

    move-result v0

    return v0
.end method

.method public getZ()F
    .locals 2

    .prologue
    .line 59
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_z_get(JLcom/twobigears/audio360/TBQuat;)F

    move-result v0

    return v0
.end method

.method public setW(F)V
    .locals 2
    .param p1, "value"    # F

    .prologue
    .line 63
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_w_set(JLcom/twobigears/audio360/TBQuat;F)V

    .line 64
    return-void
.end method

.method public setX(F)V
    .locals 2
    .param p1, "value"    # F

    .prologue
    .line 39
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_x_set(JLcom/twobigears/audio360/TBQuat;F)V

    .line 40
    return-void
.end method

.method public setY(F)V
    .locals 2
    .param p1, "value"    # F

    .prologue
    .line 47
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_y_set(JLcom/twobigears/audio360/TBQuat;F)V

    .line 48
    return-void
.end method

.method public setZ(F)V
    .locals 2
    .param p1, "value"    # F

    .prologue
    .line 55
    iget-wide v0, p0, Lcom/twobigears/audio360/TBQuat;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->TBQuat_z_set(JLcom/twobigears/audio360/TBQuat;F)V

    .line 56
    return-void
.end method
