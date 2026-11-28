.class public Lcom/twobigears/audio360/Audio360;
.super Ljava/lang/Object;
.source "Audio360.java"


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 11
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static getAudioSettings_default()Lcom/twobigears/audio360/AudioSettings;
    .locals 4

    .prologue
    .line 17
    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->AudioSettings_default_get()J

    move-result-wide v0

    .line 18
    .local v0, "cPtr":J
    const-wide/16 v2, 0x0

    cmp-long v2, v0, v2

    if-nez v2, :cond_0

    const/4 v2, 0x0

    :goto_0
    return-object v2

    :cond_0
    new-instance v2, Lcom/twobigears/audio360/AudioSettings;

    const/4 v3, 0x0

    invoke-direct {v2, v0, v1, v3}, Lcom/twobigears/audio360/AudioSettings;-><init>(JZ)V

    goto :goto_0
.end method

.method public static getEngineInitSettings_default()Lcom/twobigears/audio360/EngineInitSettings;
    .locals 4

    .prologue
    .line 32
    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->EngineInitSettings_default_get()J

    move-result-wide v0

    .line 33
    .local v0, "cPtr":J
    const-wide/16 v2, 0x0

    cmp-long v2, v0, v2

    if-nez v2, :cond_0

    const/4 v2, 0x0

    :goto_0
    return-object v2

    :cond_0
    new-instance v2, Lcom/twobigears/audio360/EngineInitSettings;

    const/4 v3, 0x0

    invoke-direct {v2, v0, v1, v3}, Lcom/twobigears/audio360/EngineInitSettings;-><init>(JZ)V

    goto :goto_0
.end method

.method public static getMemorySettings_default()Lcom/twobigears/audio360/MemorySettings;
    .locals 4

    .prologue
    .line 27
    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->MemorySettings_default_get()J

    move-result-wide v0

    .line 28
    .local v0, "cPtr":J
    const-wide/16 v2, 0x0

    cmp-long v2, v0, v2

    if-nez v2, :cond_0

    const/4 v2, 0x0

    :goto_0
    return-object v2

    :cond_0
    new-instance v2, Lcom/twobigears/audio360/MemorySettings;

    const/4 v3, 0x0

    invoke-direct {v2, v0, v1, v3}, Lcom/twobigears/audio360/MemorySettings;-><init>(JZ)V

    goto :goto_0
.end method

.method public static getNetworkSettings_default()Lcom/twobigears/audio360/NetworkSettings;
    .locals 4

    .prologue
    .line 22
    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->NetworkSettings_default_get()J

    move-result-wide v0

    .line 23
    .local v0, "cPtr":J
    const-wide/16 v2, 0x0

    cmp-long v2, v0, v2

    if-nez v2, :cond_0

    const/4 v2, 0x0

    :goto_0
    return-object v2

    :cond_0
    new-instance v2, Lcom/twobigears/audio360/NetworkSettings;

    const/4 v3, 0x0

    invoke-direct {v2, v0, v1, v3}, Lcom/twobigears/audio360/NetworkSettings;-><init>(JZ)V

    goto :goto_0
.end method

.method public static getNumChannelsForMap(Lcom/twobigears/audio360/ChannelMap;)I
    .locals 1
    .param p0, "map"    # Lcom/twobigears/audio360/ChannelMap;

    .prologue
    .line 13
    invoke-virtual {p0}, Lcom/twobigears/audio360/ChannelMap;->swigValue()I

    move-result v0

    invoke-static {v0}, Lcom/twobigears/audio360/Audio360JNI;->getNumChannelsForMap(I)I

    move-result v0

    return v0
.end method
