.class public Lcom/twobigears/audio360/SpatDecoderInterface;
.super Ljava/lang/Object;
.source "SpatDecoderInterface.java"


# instance fields
.field protected transient swigCMemOwn:Z

.field private transient swigCPtr:J


# direct methods
.method protected constructor <init>(JZ)V
    .locals 1
    .param p1, "cPtr"    # J
    .param p3, "cMemoryOwn"    # Z

    .prologue
    .line 15
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 16
    iput-boolean p3, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCMemOwn:Z

    .line 17
    iput-wide p1, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    .line 18
    return-void
.end method

.method protected static getCPtr(Lcom/twobigears/audio360/SpatDecoderInterface;)J
    .locals 2
    .param p0, "obj"    # Lcom/twobigears/audio360/SpatDecoderInterface;

    .prologue
    .line 21
    if-nez p0, :cond_0

    const-wide/16 v0, 0x0

    :goto_0
    return-wide v0

    :cond_0
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    goto :goto_0
.end method


# virtual methods
.method public declared-synchronized delete()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 25
    monitor-enter p0

    :try_start_0
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_1

    .line 26
    iget-boolean v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCMemOwn:Z

    if-eqz v0, :cond_0

    .line 27
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCMemOwn:Z

    .line 28
    new-instance v0, Ljava/lang/UnsupportedOperationException;

    const-string v1, "C++ destructor does not have public access"

    invoke-direct {v0, v1}, Ljava/lang/UnsupportedOperationException;-><init>(Ljava/lang/String;)V

    throw v0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 25
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0

    .line 30
    :cond_0
    const-wide/16 v0, 0x0

    :try_start_1
    iput-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 32
    :cond_1
    monitor-exit p0

    return-void
.end method

.method public enableFocus(ZZ)V
    .locals 2
    .param p1, "enableFocus"    # Z
    .param p2, "followListener"    # Z

    .prologue
    .line 35
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_enableFocus(JLcom/twobigears/audio360/SpatDecoderInterface;ZZ)V

    .line 36
    return-void
.end method

.method public getPlayState()Lcom/twobigears/audio360/PlayState;
    .locals 2

    .prologue
    .line 103
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_getPlayState(JLcom/twobigears/audio360/SpatDecoderInterface;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/PlayState;->swigToEnum(I)Lcom/twobigears/audio360/PlayState;

    move-result-object v0

    return-object v0
.end method

.method public getVolume()F
    .locals 2

    .prologue
    .line 71
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_getVolume(JLcom/twobigears/audio360/SpatDecoderInterface;)F

    move-result v0

    return v0
.end method

.method public getVolumeDecibels()F
    .locals 2

    .prologue
    .line 75
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_getVolumeDecibels(JLcom/twobigears/audio360/SpatDecoderInterface;)F

    move-result v0

    return v0
.end method

.method public pause()Lcom/twobigears/audio360/EngineError;
    .locals 2

    .prologue
    .line 91
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_pause(JLcom/twobigears/audio360/SpatDecoderInterface;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public pauseScheduled(F)Lcom/twobigears/audio360/EngineError;
    .locals 2
    .param p1, "millisecondsFromNow"    # F

    .prologue
    .line 95
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_pauseScheduled(JLcom/twobigears/audio360/SpatDecoderInterface;F)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public pauseWithFade(F)Lcom/twobigears/audio360/EngineError;
    .locals 2
    .param p1, "fadeDurationInMs"    # F

    .prologue
    .line 99
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_pauseWithFade(JLcom/twobigears/audio360/SpatDecoderInterface;F)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public play()Lcom/twobigears/audio360/EngineError;
    .locals 2

    .prologue
    .line 79
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_play(JLcom/twobigears/audio360/SpatDecoderInterface;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public playScheduled(F)Lcom/twobigears/audio360/EngineError;
    .locals 2
    .param p1, "millisecondsFromNow"    # F

    .prologue
    .line 83
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_playScheduled(JLcom/twobigears/audio360/SpatDecoderInterface;F)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public playWithFade(F)Lcom/twobigears/audio360/EngineError;
    .locals 2
    .param p1, "fadeDurationInMs"    # F

    .prologue
    .line 87
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_playWithFade(JLcom/twobigears/audio360/SpatDecoderInterface;F)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public setFocusOrientationQuat(Lcom/twobigears/audio360/TBQuat;)V
    .locals 6
    .param p1, "focusQuat"    # Lcom/twobigears/audio360/TBQuat;

    .prologue
    .line 51
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_setFocusOrientationQuat(JLcom/twobigears/audio360/SpatDecoderInterface;JLcom/twobigears/audio360/TBQuat;)V

    .line 52
    return-void
.end method

.method public setFocusProperties(FF)V
    .locals 2
    .param p1, "offFocusLevel"    # F
    .param p2, "focusWidth"    # F

    .prologue
    .line 39
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_setFocusProperties(JLcom/twobigears/audio360/SpatDecoderInterface;FF)V

    .line 40
    return-void
.end method

.method public setFocusWidthDegrees(F)V
    .locals 2
    .param p1, "focusWidthDegrees"    # F

    .prologue
    .line 47
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_setFocusWidthDegrees(JLcom/twobigears/audio360/SpatDecoderInterface;F)V

    .line 48
    return-void
.end method

.method public setOffFocusLeveldB(F)V
    .locals 2
    .param p1, "offFocusLevelDB"    # F

    .prologue
    .line 43
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_setOffFocusLeveldB(JLcom/twobigears/audio360/SpatDecoderInterface;F)V

    .line 44
    return-void
.end method

.method public setVolume(FF)V
    .locals 2
    .param p1, "linearGain"    # F
    .param p2, "rampTimeMs"    # F

    .prologue
    .line 59
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_setVolume__SWIG_1(JLcom/twobigears/audio360/SpatDecoderInterface;FF)V

    .line 60
    return-void
.end method

.method public setVolume(FFZ)V
    .locals 6
    .param p1, "linearGain"    # F
    .param p2, "rampTimeMs"    # F
    .param p3, "forcePreviousRamp"    # Z

    .prologue
    .line 55
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    move-object v2, p0

    move v3, p1

    move v4, p2

    move v5, p3

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_setVolume__SWIG_0(JLcom/twobigears/audio360/SpatDecoderInterface;FFZ)V

    .line 56
    return-void
.end method

.method public setVolumeDecibels(FF)V
    .locals 2
    .param p1, "dB"    # F
    .param p2, "rampTimeMs"    # F

    .prologue
    .line 67
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_setVolumeDecibels__SWIG_1(JLcom/twobigears/audio360/SpatDecoderInterface;FF)V

    .line 68
    return-void
.end method

.method public setVolumeDecibels(FFZ)V
    .locals 6
    .param p1, "dB"    # F
    .param p2, "rampTimeMs"    # F
    .param p3, "forcePreviousRamp"    # Z

    .prologue
    .line 63
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderInterface;->swigCPtr:J

    move-object v2, p0

    move v3, p1

    move v4, p2

    move v5, p3

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderInterface_setVolumeDecibels__SWIG_0(JLcom/twobigears/audio360/SpatDecoderInterface;FFZ)V

    .line 64
    return-void
.end method
