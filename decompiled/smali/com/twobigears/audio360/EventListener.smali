.class public abstract Lcom/twobigears/audio360/EventListener;
.super Ljava/lang/Object;
.source "EventListener.java"


# instance fields
.field protected transient swigCMemOwn:Z

.field private transient swigCPtr:J


# direct methods
.method public constructor <init>()V
    .locals 4

    .prologue
    const/4 v3, 0x1

    .line 56
    invoke-static {}, Lcom/twobigears/audio360/Audio360JNI;->new_EventListener()J

    move-result-wide v0

    invoke-direct {p0, v0, v1, v3}, Lcom/twobigears/audio360/EventListener;-><init>(JZ)V

    .line 57
    iget-wide v0, p0, Lcom/twobigears/audio360/EventListener;->swigCPtr:J

    iget-boolean v2, p0, Lcom/twobigears/audio360/EventListener;->swigCMemOwn:Z

    invoke-static {p0, v0, v1, v2, v3}, Lcom/twobigears/audio360/Audio360JNI;->EventListener_director_connect(Lcom/twobigears/audio360/EventListener;JZZ)V

    .line 58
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
    iput-boolean p3, p0, Lcom/twobigears/audio360/EventListener;->swigCMemOwn:Z

    .line 17
    iput-wide p1, p0, Lcom/twobigears/audio360/EventListener;->swigCPtr:J

    .line 18
    return-void
.end method

.method protected static getCPtr(Lcom/twobigears/audio360/EventListener;)J
    .locals 2
    .param p0, "obj"    # Lcom/twobigears/audio360/EventListener;

    .prologue
    .line 21
    if-nez p0, :cond_0

    const-wide/16 v0, 0x0

    :goto_0
    return-wide v0

    :cond_0
    iget-wide v0, p0, Lcom/twobigears/audio360/EventListener;->swigCPtr:J

    goto :goto_0
.end method


# virtual methods
.method public declared-synchronized delete()V
    .locals 4

    .prologue
    const-wide/16 v2, 0x0

    .line 29
    monitor-enter p0

    :try_start_0
    iget-wide v0, p0, Lcom/twobigears/audio360/EventListener;->swigCPtr:J

    cmp-long v0, v0, v2

    if-eqz v0, :cond_1

    .line 30
    iget-boolean v0, p0, Lcom/twobigears/audio360/EventListener;->swigCMemOwn:Z

    if-eqz v0, :cond_0

    .line 31
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360/EventListener;->swigCMemOwn:Z

    .line 32
    iget-wide v0, p0, Lcom/twobigears/audio360/EventListener;->swigCPtr:J

    invoke-static {v0, v1}, Lcom/twobigears/audio360/Audio360JNI;->delete_EventListener(J)V

    .line 34
    :cond_0
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/twobigears/audio360/EventListener;->swigCPtr:J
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
    invoke-virtual {p0}, Lcom/twobigears/audio360/EventListener;->delete()V

    .line 26
    return-void
.end method

.method public abstract onNewEvent(Lcom/twobigears/audio360/Event;)V
.end method

.method protected swigDirectorDisconnect()V
    .locals 1

    .prologue
    .line 39
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/twobigears/audio360/EventListener;->swigCMemOwn:Z

    .line 40
    invoke-virtual {p0}, Lcom/twobigears/audio360/EventListener;->delete()V

    .line 41
    return-void
.end method

.method public swigReleaseOwnership()V
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 44
    iput-boolean v2, p0, Lcom/twobigears/audio360/EventListener;->swigCMemOwn:Z

    .line 45
    iget-wide v0, p0, Lcom/twobigears/audio360/EventListener;->swigCPtr:J

    invoke-static {p0, v0, v1, v2}, Lcom/twobigears/audio360/Audio360JNI;->EventListener_change_ownership(Lcom/twobigears/audio360/EventListener;JZ)V

    .line 46
    return-void
.end method

.method public swigTakeOwnership()V
    .locals 3

    .prologue
    const/4 v2, 0x1

    .line 49
    iput-boolean v2, p0, Lcom/twobigears/audio360/EventListener;->swigCMemOwn:Z

    .line 50
    iget-wide v0, p0, Lcom/twobigears/audio360/EventListener;->swigCPtr:J

    invoke-static {p0, v0, v1, v2}, Lcom/twobigears/audio360/Audio360JNI;->EventListener_change_ownership(Lcom/twobigears/audio360/EventListener;JZ)V

    .line 51
    return-void
.end method
