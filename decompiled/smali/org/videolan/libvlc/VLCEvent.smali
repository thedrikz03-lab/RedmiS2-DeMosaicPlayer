.class public abstract Lorg/videolan/libvlc/VLCEvent;
.super Ljava/lang/Object;
.source "VLCEvent.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/libvlc/VLCEvent$Listener;
    }
.end annotation


# instance fields
.field protected final arg1:J

.field protected final arg2:J

.field protected final argf1:F

.field public final type:I


# direct methods
.method constructor <init>(I)V
    .locals 2
    .param p1, "type"    # I

    .prologue
    .line 29
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 30
    iput p1, p0, Lorg/videolan/libvlc/VLCEvent;->type:I

    .line 31
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lorg/videolan/libvlc/VLCEvent;->arg2:J

    iput-wide v0, p0, Lorg/videolan/libvlc/VLCEvent;->arg1:J

    .line 32
    const/4 v0, 0x0

    iput v0, p0, Lorg/videolan/libvlc/VLCEvent;->argf1:F

    .line 33
    return-void
.end method

.method constructor <init>(IF)V
    .locals 2
    .param p1, "type"    # I
    .param p2, "argf"    # F

    .prologue
    .line 46
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 47
    iput p1, p0, Lorg/videolan/libvlc/VLCEvent;->type:I

    .line 48
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lorg/videolan/libvlc/VLCEvent;->arg2:J

    iput-wide v0, p0, Lorg/videolan/libvlc/VLCEvent;->arg1:J

    .line 49
    iput p2, p0, Lorg/videolan/libvlc/VLCEvent;->argf1:F

    .line 50
    return-void
.end method

.method constructor <init>(IJ)V
    .locals 2
    .param p1, "type"    # I
    .param p2, "arg1"    # J

    .prologue
    .line 34
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 35
    iput p1, p0, Lorg/videolan/libvlc/VLCEvent;->type:I

    .line 36
    iput-wide p2, p0, Lorg/videolan/libvlc/VLCEvent;->arg1:J

    .line 37
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lorg/videolan/libvlc/VLCEvent;->arg2:J

    .line 38
    const/4 v0, 0x0

    iput v0, p0, Lorg/videolan/libvlc/VLCEvent;->argf1:F

    .line 39
    return-void
.end method

.method constructor <init>(IJJ)V
    .locals 2
    .param p1, "type"    # I
    .param p2, "arg1"    # J
    .param p4, "arg2"    # J

    .prologue
    .line 40
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 41
    iput p1, p0, Lorg/videolan/libvlc/VLCEvent;->type:I

    .line 42
    iput-wide p2, p0, Lorg/videolan/libvlc/VLCEvent;->arg1:J

    .line 43
    iput-wide p4, p0, Lorg/videolan/libvlc/VLCEvent;->arg2:J

    .line 44
    const/4 v0, 0x0

    iput v0, p0, Lorg/videolan/libvlc/VLCEvent;->argf1:F

    .line 45
    return-void
.end method


# virtual methods
.method release()V
    .locals 0

    .prologue
    .line 54
    return-void
.end method
