.class public interface abstract Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;
.super Ljava/lang/Object;
.source "MediaPlayerBase.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;,
        Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;,
        Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
    }
.end annotation


# virtual methods
.method public abstract duration()J
.end method

.method public abstract getAudioTrack()I
.end method

.method public abstract getAudioTrackId(I)I
.end method

.method public abstract getAudioTrackName(I)Ljava/lang/String;
.end method

.method public abstract getAudioTracksLength()I
.end method

.method public abstract getPlaybackRate()F
.end method

.method public abstract getPlayer()Ljava/lang/Object;
.end method

.method public abstract getPosition()F
.end method

.method public abstract getSpuTrack()I
.end method

.method public abstract getSpuTrackId(I)I
.end method

.method public abstract getSpuTrackName(I)Ljava/lang/String;
.end method

.method public abstract getSpuTracksLength()I
.end method

.method public abstract getTime()J
.end method

.method public abstract getVideoHeight()I
.end method

.method public abstract getVideoWidth()I
.end method

.method public abstract getVolume()I
.end method

.method public abstract isPlaying()Z
.end method

.method public abstract isReady()Z
.end method

.method public abstract isReleased()Z
.end method

.method public abstract isSeekable()Z
.end method

.method public abstract onInitFrame(Landroid/graphics/SurfaceTexture;)V
.end method

.method public abstract onUpdate()V
.end method

.method public abstract pause()V
.end method

.method public abstract play()Z
.end method

.method public abstract release()V
.end method

.method public abstract setAudioTrack(I)V
.end method

.method public abstract setDataSource(Landroid/net/Uri;)V
.end method

.method public abstract setOnEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;)V
.end method

.method public abstract setOptions([Ljava/lang/String;)V
.end method

.method public abstract setPlaybackRate(F)V
.end method

.method public abstract setPosition(F)V
.end method

.method public abstract setSpuTrack(I)V
.end method

.method public abstract setSubtitleFile(Ljava/lang/String;)Z
.end method

.method public abstract setTime(J)V
.end method

.method public abstract setVideoSurface(Landroid/view/Surface;)V
.end method

.method public abstract setVolume(I)V
.end method

.method public abstract stop()V
.end method
