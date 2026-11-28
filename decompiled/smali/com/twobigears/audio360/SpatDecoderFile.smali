.class public Lcom/twobigears/audio360/SpatDecoderFile;
.super Lcom/twobigears/audio360/SpatDecoderInterface;
.source "SpatDecoderFile.java"


# instance fields
.field private eventListener_:Lcom/twobigears/audio360/EventListener;

.field private transient swigCPtr:J


# direct methods
.method protected constructor <init>(JZ)V
    .locals 3
    .param p1, "cPtr"    # J
    .param p3, "cMemoryOwn"    # Z

    .prologue
    .line 15
    invoke-static {p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_SWIGUpcast(J)J

    move-result-wide v0

    invoke-direct {p0, v0, v1, p3}, Lcom/twobigears/audio360/SpatDecoderInterface;-><init>(JZ)V

    .line 16
    iput-wide p1, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    .line 17
    return-void
.end method

.method protected static getCPtr(Lcom/twobigears/audio360/SpatDecoderFile;)J
    .locals 2
    .param p0, "obj"    # Lcom/twobigears/audio360/SpatDecoderFile;

    .prologue
    .line 20
    if-nez p0, :cond_0

    const-wide/16 v0, 0x0

    :goto_0
    return-wide v0

    :cond_0
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    goto :goto_0
.end method

.method private setEventListenerInternal(Lcom/twobigears/audio360/EventListener;)V
    .locals 6
    .param p1, "listener"    # Lcom/twobigears/audio360/EventListener;

    .prologue
    .line 135
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/EventListener;->getCPtr(Lcom/twobigears/audio360/EventListener;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_setEventListenerInternal(JLcom/twobigears/audio360/SpatDecoderFile;JLcom/twobigears/audio360/EventListener;)V

    .line 136
    return-void
.end method


# virtual methods
.method public close()V
    .locals 2

    .prologue
    .line 75
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_close(JLcom/twobigears/audio360/SpatDecoderFile;)V

    .line 76
    return-void
.end method

.method public declared-synchronized delete()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 24
    monitor-enter p0

    :try_start_0
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_1

    .line 25
    iget-boolean v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCMemOwn:Z

    if-eqz v0, :cond_0

    .line 26
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCMemOwn:Z

    .line 27
    new-instance v0, Ljava/lang/UnsupportedOperationException;

    const-string v1, "C++ destructor does not have public access"

    invoke-direct {v0, v1}, Ljava/lang/UnsupportedOperationException;-><init>(Ljava/lang/String;)V

    throw v0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 24
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0

    .line 29
    :cond_0
    const-wide/16 v0, 0x0

    :try_start_1
    iput-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    .line 31
    :cond_1
    invoke-super {p0}, Lcom/twobigears/audio360/SpatDecoderInterface;->delete()V
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 32
    monitor-exit p0

    return-void
.end method

.method public getAssetDurationInMs()F
    .locals 2

    .prologue
    .line 103
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_getAssetDurationInMs(JLcom/twobigears/audio360/SpatDecoderFile;)F

    move-result v0

    return v0
.end method

.method public getAssetDurationInSamples()J
    .locals 2

    .prologue
    .line 99
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_getAssetDurationInSamples(JLcom/twobigears/audio360/SpatDecoderFile;)J

    move-result-wide v0

    return-wide v0
.end method

.method public getElapsedTimeInMs()D
    .locals 2

    .prologue
    .line 95
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_getElapsedTimeInMs(JLcom/twobigears/audio360/SpatDecoderFile;)D

    move-result-wide v0

    return-wide v0
.end method

.method public getElapsedTimeInSamples()J
    .locals 2

    .prologue
    .line 91
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_getElapsedTimeInSamples(JLcom/twobigears/audio360/SpatDecoderFile;)J

    move-result-wide v0

    return-wide v0
.end method

.method public getFreewheelTimeInMs()D
    .locals 2

    .prologue
    .line 123
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_getFreewheelTimeInMs(JLcom/twobigears/audio360/SpatDecoderFile;)D

    move-result-wide v0

    return-wide v0
.end method

.method public getResyncThresholdMs()D
    .locals 2

    .prologue
    .line 131
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_getResyncThresholdMs(JLcom/twobigears/audio360/SpatDecoderFile;)D

    move-result-wide v0

    return-wide v0
.end method

.method public getSyncMode()Lcom/twobigears/audio360/SyncMode;
    .locals 2

    .prologue
    .line 111
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_getSyncMode(JLcom/twobigears/audio360/SpatDecoderFile;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/SyncMode;->swigToEnum(I)Lcom/twobigears/audio360/SyncMode;

    move-result-object v0

    return-object v0
.end method

.method public isOpen()Z
    .locals 2

    .prologue
    .line 79
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_isOpen(JLcom/twobigears/audio360/SpatDecoderFile;)Z

    move-result v0

    return v0
.end method

.method public open(Ljava/lang/String;)Lcom/twobigears/audio360/EngineError;
    .locals 2
    .param p1, "nameAndPath"    # Ljava/lang/String;

    .prologue
    .line 63
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_open__SWIG_1(JLcom/twobigears/audio360/SpatDecoderFile;Ljava/lang/String;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public open(Ljava/lang/String;Lcom/twobigears/audio360/AssetDescriptor;)Lcom/twobigears/audio360/EngineError;
    .locals 7
    .param p1, "nameAndPath"    # Ljava/lang/String;
    .param p2, "ad"    # Lcom/twobigears/audio360/AssetDescriptor;

    .prologue
    .line 71
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {p2}, Lcom/twobigears/audio360/AssetDescriptor;->getCPtr(Lcom/twobigears/audio360/AssetDescriptor;)J

    move-result-wide v4

    move-object v2, p0

    move-object v3, p1

    move-object v6, p2

    invoke-static/range {v0 .. v6}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_open__SWIG_3(JLcom/twobigears/audio360/SpatDecoderFile;Ljava/lang/String;JLcom/twobigears/audio360/AssetDescriptor;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public open(Ljava/lang/String;Lcom/twobigears/audio360/AssetDescriptor;Lcom/twobigears/audio360/ChannelMap;)Lcom/twobigears/audio360/EngineError;
    .locals 8
    .param p1, "nameAndPath"    # Ljava/lang/String;
    .param p2, "ad"    # Lcom/twobigears/audio360/AssetDescriptor;
    .param p3, "map"    # Lcom/twobigears/audio360/ChannelMap;

    .prologue
    .line 67
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {p2}, Lcom/twobigears/audio360/AssetDescriptor;->getCPtr(Lcom/twobigears/audio360/AssetDescriptor;)J

    move-result-wide v4

    invoke-virtual {p3}, Lcom/twobigears/audio360/ChannelMap;->swigValue()I

    move-result v7

    move-object v2, p0

    move-object v3, p1

    move-object v6, p2

    invoke-static/range {v0 .. v7}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_open__SWIG_2(JLcom/twobigears/audio360/SpatDecoderFile;Ljava/lang/String;JLcom/twobigears/audio360/AssetDescriptor;I)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public open(Ljava/lang/String;Lcom/twobigears/audio360/ChannelMap;)Lcom/twobigears/audio360/EngineError;
    .locals 3
    .param p1, "nameAndPath"    # Ljava/lang/String;
    .param p2, "map"    # Lcom/twobigears/audio360/ChannelMap;

    .prologue
    .line 59
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-virtual {p2}, Lcom/twobigears/audio360/ChannelMap;->swigValue()I

    move-result v2

    invoke-static {v0, v1, p0, p1, v2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_open__SWIG_0(JLcom/twobigears/audio360/SpatDecoderFile;Ljava/lang/String;I)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public seekToMs(F)Lcom/twobigears/audio360/EngineError;
    .locals 2
    .param p1, "timeInMs"    # F

    .prologue
    .line 87
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_seekToMs(JLcom/twobigears/audio360/SpatDecoderFile;F)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public seekToSample(J)Lcom/twobigears/audio360/EngineError;
    .locals 3
    .param p1, "timeInSamples"    # J

    .prologue
    .line 83
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_seekToSample(JLcom/twobigears/audio360/SpatDecoderFile;J)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public setEventListener(Lcom/twobigears/audio360/EventListener;)V
    .locals 1
    .param p1, "listener"    # Lcom/twobigears/audio360/EventListener;

    .prologue
    .line 37
    iget-object v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->eventListener_:Lcom/twobigears/audio360/EventListener;

    if-eqz v0, :cond_0

    .line 38
    iget-object v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->eventListener_:Lcom/twobigears/audio360/EventListener;

    invoke-virtual {v0}, Lcom/twobigears/audio360/EventListener;->delete()V

    .line 39
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->eventListener_:Lcom/twobigears/audio360/EventListener;

    .line 42
    :cond_0
    iput-object p1, p0, Lcom/twobigears/audio360/SpatDecoderFile;->eventListener_:Lcom/twobigears/audio360/EventListener;

    .line 43
    iget-object v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->eventListener_:Lcom/twobigears/audio360/EventListener;

    invoke-direct {p0, v0}, Lcom/twobigears/audio360/SpatDecoderFile;->setEventListenerInternal(Lcom/twobigears/audio360/EventListener;)V

    .line 44
    return-void
.end method

.method public setExternalClockInMs(D)V
    .locals 3
    .param p1, "externalClockInMs"    # D

    .prologue
    .line 115
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_setExternalClockInMs(JLcom/twobigears/audio360/SpatDecoderFile;D)V

    .line 116
    return-void
.end method

.method public setFreewheelTimeInMs(D)V
    .locals 3
    .param p1, "freewheelInMs"    # D

    .prologue
    .line 119
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_setFreewheelTimeInMs(JLcom/twobigears/audio360/SpatDecoderFile;D)V

    .line 120
    return-void
.end method

.method public setResyncThresholdMs(D)V
    .locals 3
    .param p1, "resyncThresholdMs"    # D

    .prologue
    .line 127
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_setResyncThresholdMs(JLcom/twobigears/audio360/SpatDecoderFile;D)V

    .line 128
    return-void
.end method

.method public setSyncMode(Lcom/twobigears/audio360/SyncMode;)V
    .locals 3
    .param p1, "syncMode"    # Lcom/twobigears/audio360/SyncMode;

    .prologue
    .line 107
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-virtual {p1}, Lcom/twobigears/audio360/SyncMode;->swigValue()I

    move-result v2

    invoke-static {v0, v1, p0, v2}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_setSyncMode(JLcom/twobigears/audio360/SpatDecoderFile;I)V

    .line 108
    return-void
.end method

.method public stop()Lcom/twobigears/audio360/EngineError;
    .locals 2

    .prologue
    .line 47
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_stop(JLcom/twobigears/audio360/SpatDecoderFile;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public stopScheduled(F)Lcom/twobigears/audio360/EngineError;
    .locals 2
    .param p1, "millisecondsFromNow"    # F

    .prologue
    .line 51
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_stopScheduled(JLcom/twobigears/audio360/SpatDecoderFile;F)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public stopWithFade(F)Lcom/twobigears/audio360/EngineError;
    .locals 2
    .param p1, "fadeDurationInMs"    # F

    .prologue
    .line 55
    iget-wide v0, p0, Lcom/twobigears/audio360/SpatDecoderFile;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->SpatDecoderFile_stopWithFade(JLcom/twobigears/audio360/SpatDecoderFile;F)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method
