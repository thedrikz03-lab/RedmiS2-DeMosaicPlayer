.class public final Lcom/google/vr/ndk/base/Event;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Ljava/lang/AutoCloseable;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/ndk/base/Event$RecenterType;,
        Lcom/google/vr/ndk/base/Event$EventType;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "Event"


# instance fields
.field nativeEvent:J


# direct methods
.method public constructor <init>()V
    .locals 2

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    invoke-static {}, Lcom/google/vr/ndk/base/GvrApi;->nativeCreateEvent()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    .line 3
    return-void
.end method


# virtual methods
.method public final close()V
    .locals 2

    .prologue
    .line 4
    iget-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeDestroyEvent(J)V

    .line 5
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    .line 6
    return-void
.end method

.method protected final finalize()V
    .locals 4

    .prologue
    .line 7
    iget-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-eqz v0, :cond_0

    .line 8
    const-string v0, "Event"

    const-string v1, "Event.close() should be called when done with the event."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 9
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/Event;->close()V

    .line 10
    :cond_0
    return-void
.end method

.method public final getFlags()J
    .locals 2

    .prologue
    .line 13
    iget-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeGetEventFlags(J)J

    move-result-wide v0

    return-wide v0
.end method

.method public final getRecenterEventFlags()J
    .locals 2

    .prologue
    .line 15
    iget-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeGetRecenterEventFlags(J)J

    move-result-wide v0

    return-wide v0
.end method

.method public final getRecenterEventStartSpaceFromTrackingSpaceTransform([F)V
    .locals 2

    .prologue
    .line 16
    iget-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    invoke-static {v0, v1, p1}, Lcom/google/vr/ndk/base/GvrApi;->nativeGetRecenterEventStartSpaceFromTrackingSpaceTransform(J[F)V

    .line 17
    return-void
.end method

.method public final getRecenterEventType()I
    .locals 2

    .prologue
    .line 14
    iget-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeGetRecenterEventType(J)I

    move-result v0

    return v0
.end method

.method public final getTimestamp()J
    .locals 2

    .prologue
    .line 11
    iget-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeGetEventTimestamp(J)J

    move-result-wide v0

    return-wide v0
.end method

.method public final getType()I
    .locals 2

    .prologue
    .line 12
    iget-wide v0, p0, Lcom/google/vr/ndk/base/Event;->nativeEvent:J

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/GvrApi;->nativeGetEventType(J)I

    move-result v0

    return v0
.end method
