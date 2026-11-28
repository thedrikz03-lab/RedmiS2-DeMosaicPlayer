.class public Lcom/twobigears/audio360/AudioEngine;
.super Ljava/lang/Object;
.source "AudioEngine.java"


# instance fields
.field private eventListener_:Lcom/twobigears/audio360/EventListener;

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
    iput-boolean p3, p0, Lcom/twobigears/audio360/AudioEngine;->swigCMemOwn:Z

    .line 17
    iput-wide p1, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    .line 18
    return-void
.end method

.method public static create(FIILandroid/content/Context;)Lcom/twobigears/audio360/AudioEngine;
    .locals 6
    .param p0, "sampleRate"    # F
    .param p1, "bufferSize"    # I
    .param p2, "queueSizeInSamples"    # I
    .param p3, "context"    # Landroid/content/Context;

    .prologue
    const/4 v3, 0x0

    .line 202
    if-eqz p3, :cond_0

    invoke-virtual {p3}, Landroid/content/Context;->getAssets()Landroid/content/res/AssetManager;

    move-result-object v2

    :goto_0
    invoke-static {p0, p1, p2, v2}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_create__SWIG_3(FIILandroid/content/res/AssetManager;)J

    move-result-wide v0

    .line 203
    .local v0, "cPtr":J
    const-wide/16 v4, 0x0

    cmp-long v2, v0, v4

    if-nez v2, :cond_1

    :goto_1
    return-object v3

    .end local v0    # "cPtr":J
    :cond_0
    move-object v2, v3

    .line 202
    goto :goto_0

    .line 203
    .restart local v0    # "cPtr":J
    :cond_1
    new-instance v3, Lcom/twobigears/audio360/AudioEngine;

    const/4 v2, 0x0

    invoke-direct {v3, v0, v1, v2}, Lcom/twobigears/audio360/AudioEngine;-><init>(JZ)V

    goto :goto_1
.end method

.method public static create(FILandroid/content/Context;)Lcom/twobigears/audio360/AudioEngine;
    .locals 6
    .param p0, "sampleRate"    # F
    .param p1, "bufferSize"    # I
    .param p2, "context"    # Landroid/content/Context;

    .prologue
    const/4 v3, 0x0

    .line 197
    if-eqz p2, :cond_0

    invoke-virtual {p2}, Landroid/content/Context;->getAssets()Landroid/content/res/AssetManager;

    move-result-object v2

    :goto_0
    invoke-static {p0, p1, v2}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_create__SWIG_2(FILandroid/content/res/AssetManager;)J

    move-result-wide v0

    .line 198
    .local v0, "cPtr":J
    const-wide/16 v4, 0x0

    cmp-long v2, v0, v4

    if-nez v2, :cond_1

    :goto_1
    return-object v3

    .end local v0    # "cPtr":J
    :cond_0
    move-object v2, v3

    .line 197
    goto :goto_0

    .line 198
    .restart local v0    # "cPtr":J
    :cond_1
    new-instance v3, Lcom/twobigears/audio360/AudioEngine;

    const/4 v2, 0x0

    invoke-direct {v3, v0, v1, v2}, Lcom/twobigears/audio360/AudioEngine;-><init>(JZ)V

    goto :goto_1
.end method

.method public static create(FLandroid/content/Context;)Lcom/twobigears/audio360/AudioEngine;
    .locals 6
    .param p0, "sampleRate"    # F
    .param p1, "context"    # Landroid/content/Context;

    .prologue
    const/4 v3, 0x0

    .line 192
    if-eqz p1, :cond_0

    invoke-virtual {p1}, Landroid/content/Context;->getAssets()Landroid/content/res/AssetManager;

    move-result-object v2

    :goto_0
    invoke-static {p0, v2}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_create__SWIG_1(FLandroid/content/res/AssetManager;)J

    move-result-wide v0

    .line 193
    .local v0, "cPtr":J
    const-wide/16 v4, 0x0

    cmp-long v2, v0, v4

    if-nez v2, :cond_1

    :goto_1
    return-object v3

    .end local v0    # "cPtr":J
    :cond_0
    move-object v2, v3

    .line 192
    goto :goto_0

    .line 193
    .restart local v0    # "cPtr":J
    :cond_1
    new-instance v3, Lcom/twobigears/audio360/AudioEngine;

    const/4 v2, 0x1

    invoke-direct {v3, v0, v1, v2}, Lcom/twobigears/audio360/AudioEngine;-><init>(JZ)V

    goto :goto_1
.end method

.method public static create(Lcom/twobigears/audio360/EngineInitSettings;Landroid/content/Context;)Lcom/twobigears/audio360/AudioEngine;
    .locals 6
    .param p0, "initSettings"    # Lcom/twobigears/audio360/EngineInitSettings;
    .param p1, "context"    # Landroid/content/Context;

    .prologue
    const/4 v3, 0x0

    .line 187
    invoke-static {p0}, Lcom/twobigears/audio360/EngineInitSettings;->getCPtr(Lcom/twobigears/audio360/EngineInitSettings;)J

    move-result-wide v4

    if-eqz p1, :cond_0

    invoke-virtual {p1}, Landroid/content/Context;->getAssets()Landroid/content/res/AssetManager;

    move-result-object v2

    :goto_0
    invoke-static {v4, v5, p0, v2}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_create__SWIG_0(JLcom/twobigears/audio360/EngineInitSettings;Landroid/content/res/AssetManager;)J

    move-result-wide v0

    .line 188
    .local v0, "cPtr":J
    const-wide/16 v4, 0x0

    cmp-long v2, v0, v4

    if-nez v2, :cond_1

    :goto_1
    return-object v3

    .end local v0    # "cPtr":J
    :cond_0
    move-object v2, v3

    .line 187
    goto :goto_0

    .line 188
    .restart local v0    # "cPtr":J
    :cond_1
    new-instance v3, Lcom/twobigears/audio360/AudioEngine;

    const/4 v2, 0x1

    invoke-direct {v3, v0, v1, v2}, Lcom/twobigears/audio360/AudioEngine;-><init>(JZ)V

    goto :goto_1
.end method

.method public static getAudioDeviceName(I)Ljava/lang/String;
    .locals 1
    .param p0, "index"    # I

    .prologue
    .line 183
    invoke-static {p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getAudioDeviceName(I)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method protected static getCPtr(Lcom/twobigears/audio360/AudioEngine;)J
    .locals 2
    .param p0, "obj"    # Lcom/twobigears/audio360/AudioEngine;

    .prologue
    .line 21
    if-nez p0, :cond_0

    const-wide/16 v0, 0x0

    :goto_0
    return-wide v0

    :cond_0
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    goto :goto_0
.end method

.method public static getNumAudioDevices()I
    .locals 1

    .prologue
    .line 179
    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getNumAudioDevices()I

    move-result v0

    return v0
.end method

.method private setEventListenerInternal(Lcom/twobigears/audio360/EventListener;)V
    .locals 6
    .param p1, "listener"    # Lcom/twobigears/audio360/EventListener;

    .prologue
    .line 222
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/EventListener;->getCPtr(Lcom/twobigears/audio360/EventListener;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_setEventListenerInternal(JLcom/twobigears/audio360/AudioEngine;JLcom/twobigears/audio360/EventListener;)V

    .line 223
    return-void
.end method


# virtual methods
.method public createAudioObject()Lcom/twobigears/audio360/AudioObject;
    .locals 4

    .prologue
    .line 217
    iget-wide v2, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_createAudioObject(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v0

    .line 218
    .local v0, "cPtr":J
    const-wide/16 v2, 0x0

    cmp-long v2, v0, v2

    if-nez v2, :cond_0

    const/4 v2, 0x0

    :goto_0
    return-object v2

    :cond_0
    new-instance v2, Lcom/twobigears/audio360/AudioObject;

    const/4 v3, 0x0

    invoke-direct {v2, v0, v1, v3}, Lcom/twobigears/audio360/AudioObject;-><init>(JZ)V

    goto :goto_0
.end method

.method public createSpatDecoderFile(Lcom/twobigears/audio360/SpatDecoderFile;Lcom/twobigears/audio360/Options;)Lcom/twobigears/audio360/EngineError;
    .locals 7
    .param p1, "spatDecoder"    # Lcom/twobigears/audio360/SpatDecoderFile;
    .param p2, "options"    # Lcom/twobigears/audio360/Options;

    .prologue
    .line 111
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/SpatDecoderFile;->getCPtr(Lcom/twobigears/audio360/SpatDecoderFile;)J

    move-result-wide v3

    invoke-virtual {p2}, Lcom/twobigears/audio360/Options;->swigValue()I

    move-result v6

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v6}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_createSpatDecoderFile__SWIG_0(JLcom/twobigears/audio360/AudioEngine;JLcom/twobigears/audio360/SpatDecoderFile;I)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public createSpatDecoderFile()Lcom/twobigears/audio360/SpatDecoderFile;
    .locals 4

    .prologue
    .line 212
    iget-wide v2, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_createSpatDecoderFile__SWIG_1(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v0

    .line 213
    .local v0, "cPtr":J
    const-wide/16 v2, 0x0

    cmp-long v2, v0, v2

    if-nez v2, :cond_0

    const/4 v2, 0x0

    :goto_0
    return-object v2

    :cond_0
    new-instance v2, Lcom/twobigears/audio360/SpatDecoderFile;

    const/4 v3, 0x0

    invoke-direct {v2, v0, v1, v3}, Lcom/twobigears/audio360/SpatDecoderFile;-><init>(JZ)V

    goto :goto_0
.end method

.method public createSpatDecoderQueue()Lcom/twobigears/audio360/SpatDecoderQueue;
    .locals 4

    .prologue
    .line 207
    iget-wide v2, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_createSpatDecoderQueue(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v0

    .line 208
    .local v0, "cPtr":J
    const-wide/16 v2, 0x0

    cmp-long v2, v0, v2

    if-nez v2, :cond_0

    const/4 v2, 0x0

    :goto_0
    return-object v2

    :cond_0
    new-instance v2, Lcom/twobigears/audio360/SpatDecoderQueue;

    const/4 v3, 0x0

    invoke-direct {v2, v0, v1, v3}, Lcom/twobigears/audio360/SpatDecoderQueue;-><init>(JZ)V

    goto :goto_0
.end method

.method public declared-synchronized delete()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 29
    monitor-enter p0

    :try_start_0
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_1

    .line 30
    iget-boolean v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCMemOwn:Z

    if-eqz v0, :cond_0

    .line 31
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCMemOwn:Z

    .line 32
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1}, Lcom/twobigears/audio360/Audio360JNI;->delete_AudioEngine(J)V

    .line 34
    :cond_0
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J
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

.method public destroyAudioObject(Lcom/twobigears/audio360/AudioObject;)V
    .locals 6
    .param p1, "audioObject"    # Lcom/twobigears/audio360/AudioObject;

    .prologue
    .line 119
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/AudioObject;->getCPtr(Lcom/twobigears/audio360/AudioObject;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_destroyAudioObject(JLcom/twobigears/audio360/AudioEngine;JLcom/twobigears/audio360/AudioObject;)V

    .line 120
    return-void
.end method

.method public destroySpatDecoderFile(Lcom/twobigears/audio360/SpatDecoderFile;)V
    .locals 6
    .param p1, "spatDecoder"    # Lcom/twobigears/audio360/SpatDecoderFile;

    .prologue
    .line 115
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/SpatDecoderFile;->getCPtr(Lcom/twobigears/audio360/SpatDecoderFile;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_destroySpatDecoderFile(JLcom/twobigears/audio360/AudioEngine;JLcom/twobigears/audio360/SpatDecoderFile;)V

    .line 116
    return-void
.end method

.method public destroySpatDecoderQueue(Lcom/twobigears/audio360/SpatDecoderQueue;)V
    .locals 6
    .param p1, "spatDecoder"    # Lcom/twobigears/audio360/SpatDecoderQueue;

    .prologue
    .line 107
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/SpatDecoderQueue;->getCPtr(Lcom/twobigears/audio360/SpatDecoderQueue;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_destroySpatDecoderQueue(JLcom/twobigears/audio360/AudioEngine;JLcom/twobigears/audio360/SpatDecoderQueue;)V

    .line 108
    return-void
.end method

.method public enableLoudness()V
    .locals 2

    .prologue
    .line 159
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_enableLoudness__SWIG_1(JLcom/twobigears/audio360/AudioEngine;)V

    .line 160
    return-void
.end method

.method public enableLoudness(Z)V
    .locals 2
    .param p1, "enabled"    # Z

    .prologue
    .line 155
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_enableLoudness__SWIG_0(JLcom/twobigears/audio360/AudioEngine;Z)V

    .line 156
    return-void
.end method

.method public enablePositionalTracking(ZLcom/twobigears/audio360/TBVector;)V
    .locals 7
    .param p1, "enable"    # Z
    .param p2, "initialListenerPosition"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 91
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p2}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v4

    move-object v2, p0

    move v3, p1

    move-object v6, p2

    invoke-static/range {v0 .. v6}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_enablePositionalTracking(JLcom/twobigears/audio360/AudioEngine;ZJLcom/twobigears/audio360/TBVector;)V

    .line 92
    return-void
.end method

.method public enableTestTone(Z)V
    .locals 2
    .param p1, "enable"    # Z

    .prologue
    .line 131
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0, p1}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_enableTestTone__SWIG_2(JLcom/twobigears/audio360/AudioEngine;Z)V

    .line 132
    return-void
.end method

.method public enableTestTone(ZF)V
    .locals 2
    .param p1, "enable"    # Z
    .param p2, "frequency"    # F

    .prologue
    .line 127
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_enableTestTone__SWIG_1(JLcom/twobigears/audio360/AudioEngine;ZF)V

    .line 128
    return-void
.end method

.method public enableTestTone(ZFF)V
    .locals 6
    .param p1, "enable"    # Z
    .param p2, "frequency"    # F
    .param p3, "gain"    # F

    .prologue
    .line 123
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    move-object v2, p0

    move v3, p1

    move v4, p2

    move v5, p3

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_enableTestTone__SWIG_0(JLcom/twobigears/audio360/AudioEngine;ZFF)V

    .line 124
    return-void
.end method

.method protected finalize()V
    .locals 0

    .prologue
    .line 25
    invoke-virtual {p0}, Lcom/twobigears/audio360/AudioEngine;->delete()V

    .line 26
    return-void
.end method

.method public getBufferSize()I
    .locals 2

    .prologue
    .line 99
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getBufferSize(JLcom/twobigears/audio360/AudioEngine;)I

    move-result v0

    return v0
.end method

.method public getDSPTime()J
    .locals 2

    .prologue
    .line 163
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getDSPTime(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v0

    return-wide v0
.end method

.method public getListenerForward()Lcom/twobigears/audio360/TBVector;
    .locals 4

    .prologue
    .line 83
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    iget-wide v2, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getListenerForward(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public getListenerPosition()Lcom/twobigears/audio360/TBVector;
    .locals 4

    .prologue
    .line 75
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    iget-wide v2, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getListenerPosition(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public getListenerRotation()Lcom/twobigears/audio360/TBQuat;
    .locals 4

    .prologue
    .line 79
    new-instance v0, Lcom/twobigears/audio360/TBQuat;

    iget-wide v2, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getListenerRotation(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBQuat;-><init>(JZ)V

    return-object v0
.end method

.method public getListenerUp()Lcom/twobigears/audio360/TBVector;
    .locals 4

    .prologue
    .line 87
    new-instance v0, Lcom/twobigears/audio360/TBVector;

    iget-wide v2, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getListenerUp(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/TBVector;-><init>(JZ)V

    return-object v0
.end method

.method public getOutputAudioDeviceName()Ljava/lang/String;
    .locals 2

    .prologue
    .line 175
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getOutputAudioDeviceName(JLcom/twobigears/audio360/AudioEngine;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getOutputLatency()J
    .locals 2

    .prologue
    .line 171
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getOutputLatency(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v0

    return-wide v0
.end method

.method public getRenderedLoudness()Lcom/twobigears/audio360/LoudnessStatistics;
    .locals 4

    .prologue
    .line 147
    new-instance v0, Lcom/twobigears/audio360/LoudnessStatistics;

    iget-wide v2, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v2, v3, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getRenderedLoudness(JLcom/twobigears/audio360/AudioEngine;)J

    move-result-wide v2

    const/4 v1, 0x1

    invoke-direct {v0, v2, v3, v1}, Lcom/twobigears/audio360/LoudnessStatistics;-><init>(JZ)V

    return-object v0
.end method

.method public getSampleRate()F
    .locals 2

    .prologue
    .line 103
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getSampleRate(JLcom/twobigears/audio360/AudioEngine;)F

    move-result v0

    return v0
.end method

.method public getVersionMajor()I
    .locals 2

    .prologue
    .line 135
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getVersionMajor(JLcom/twobigears/audio360/AudioEngine;)I

    move-result v0

    return v0
.end method

.method public getVersionMinor()I
    .locals 2

    .prologue
    .line 139
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getVersionMinor(JLcom/twobigears/audio360/AudioEngine;)I

    move-result v0

    return v0
.end method

.method public getVersionPatch()I
    .locals 2

    .prologue
    .line 143
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_getVersionPatch(JLcom/twobigears/audio360/AudioEngine;)I

    move-result v0

    return v0
.end method

.method public positionalTrackingEnabled()Z
    .locals 2

    .prologue
    .line 95
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_positionalTrackingEnabled(JLcom/twobigears/audio360/AudioEngine;)Z

    move-result v0

    return v0
.end method

.method public resetLoudness()V
    .locals 2

    .prologue
    .line 151
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_resetLoudness(JLcom/twobigears/audio360/AudioEngine;)V

    .line 152
    return-void
.end method

.method public setEventListener(Lcom/twobigears/audio360/EventListener;)V
    .locals 1
    .param p1, "listener"    # Lcom/twobigears/audio360/EventListener;

    .prologue
    .line 41
    iget-object v0, p0, Lcom/twobigears/audio360/AudioEngine;->eventListener_:Lcom/twobigears/audio360/EventListener;

    if-eqz v0, :cond_0

    .line 42
    iget-object v0, p0, Lcom/twobigears/audio360/AudioEngine;->eventListener_:Lcom/twobigears/audio360/EventListener;

    invoke-virtual {v0}, Lcom/twobigears/audio360/EventListener;->delete()V

    .line 43
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/twobigears/audio360/AudioEngine;->eventListener_:Lcom/twobigears/audio360/EventListener;

    .line 46
    :cond_0
    iput-object p1, p0, Lcom/twobigears/audio360/AudioEngine;->eventListener_:Lcom/twobigears/audio360/EventListener;

    .line 47
    iget-object v0, p0, Lcom/twobigears/audio360/AudioEngine;->eventListener_:Lcom/twobigears/audio360/EventListener;

    invoke-direct {p0, v0}, Lcom/twobigears/audio360/AudioEngine;->setEventListenerInternal(Lcom/twobigears/audio360/EventListener;)V

    .line 48
    return-void
.end method

.method public setListenerPosition(Lcom/twobigears/audio360/TBVector;)V
    .locals 6
    .param p1, "position"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 71
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_setListenerPosition(JLcom/twobigears/audio360/AudioEngine;JLcom/twobigears/audio360/TBVector;)V

    .line 72
    return-void
.end method

.method public setListenerRotation(FFF)V
    .locals 6
    .param p1, "yaw"    # F
    .param p2, "pitch"    # F
    .param p3, "roll"    # F

    .prologue
    .line 67
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    move-object v2, p0

    move v3, p1

    move v4, p2

    move v5, p3

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_setListenerRotation__SWIG_2(JLcom/twobigears/audio360/AudioEngine;FFF)V

    .line 68
    return-void
.end method

.method public setListenerRotation(Lcom/twobigears/audio360/TBQuat;)V
    .locals 6
    .param p1, "quat"    # Lcom/twobigears/audio360/TBQuat;

    .prologue
    .line 63
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/TBQuat;->getCPtr(Lcom/twobigears/audio360/TBQuat;)J

    move-result-wide v3

    move-object v2, p0

    move-object v5, p1

    invoke-static/range {v0 .. v5}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_setListenerRotation__SWIG_1(JLcom/twobigears/audio360/AudioEngine;JLcom/twobigears/audio360/TBQuat;)V

    .line 64
    return-void
.end method

.method public setListenerRotation(Lcom/twobigears/audio360/TBVector;Lcom/twobigears/audio360/TBVector;)V
    .locals 9
    .param p1, "forward"    # Lcom/twobigears/audio360/TBVector;
    .param p2, "upVector"    # Lcom/twobigears/audio360/TBVector;

    .prologue
    .line 59
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {p1}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v3

    invoke-static {p2}, Lcom/twobigears/audio360/TBVector;->getCPtr(Lcom/twobigears/audio360/TBVector;)J

    move-result-wide v6

    move-object v2, p0

    move-object v5, p1

    move-object v8, p2

    invoke-static/range {v0 .. v8}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_setListenerRotation__SWIG_0(JLcom/twobigears/audio360/AudioEngine;JLcom/twobigears/audio360/TBVector;JLcom/twobigears/audio360/TBVector;)V

    .line 60
    return-void
.end method

.method public setOutputLatency(J)Lcom/twobigears/audio360/EngineError;
    .locals 3
    .param p1, "numOfBuffers"    # J

    .prologue
    .line 167
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0, p1, p2}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_setOutputLatency(JLcom/twobigears/audio360/AudioEngine;J)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public start()Lcom/twobigears/audio360/EngineError;
    .locals 2

    .prologue
    .line 51
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_start(JLcom/twobigears/audio360/AudioEngine;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method

.method public suspend()Lcom/twobigears/audio360/EngineError;
    .locals 2

    .prologue
    .line 55
    iget-wide v0, p0, Lcom/twobigears/audio360/AudioEngine;->swigCPtr:J

    invoke-static {v0, v1, p0}, Lcom/twobigears/audio360/Audio360JNI;->AudioEngine_suspend(JLcom/twobigears/audio360/AudioEngine;)I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError;->swigToEnum(I)Lcom/twobigears/audio360/EngineError;

    move-result-object v0

    return-object v0
.end method
