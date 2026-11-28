.class public interface abstract Lcom/twobigears/audio360exo/AudioTrackInterface;
.super Ljava/lang/Object;
.source "AudioTrackInterface.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;
    }
.end annotation


# virtual methods
.method public abstract configure(III)V
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/twobigears/audio360exo/AudioTrackInterface$InitializationException;
        }
    .end annotation
.end method

.method public abstract getCurrentPositionUs(Z)J
.end method

.method public abstract handleBuffer(Ljava/nio/ByteBuffer;J)Z
.end method

.method public abstract handleEndOfStream()V
.end method

.method public abstract hasPendingData()Z
.end method

.method public abstract pause()V
.end method

.method public abstract play()V
.end method

.method public abstract release()V
.end method

.method public abstract reset()V
.end method

.method public abstract setVolume(F)V
.end method
