.class public Lorg/videolan/libvlc/RendererItem;
.super Lorg/videolan/libvlc/VLCObject;
.source "RendererItem.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/libvlc/RendererItem$Event;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lorg/videolan/libvlc/VLCObject",
        "<",
        "Lorg/videolan/libvlc/RendererItem$Event;",
        ">;"
    }
.end annotation


# static fields
.field public static final LIBVLC_RENDERER_CAN_AUDIO:I = 0x1

.field public static final LIBVLC_RENDERER_CAN_VIDEO:I = 0x2


# instance fields
.field public final displayName:Ljava/lang/String;

.field final flags:I

.field final iconUrl:Ljava/lang/String;

.field public final name:Ljava/lang/String;

.field private final ref:J

.field final type:Ljava/lang/String;


# direct methods
.method constructor <init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IJ)V
    .locals 5
    .param p1, "name"    # Ljava/lang/String;
    .param p2, "type"    # Ljava/lang/String;
    .param p3, "iconUrl"    # Ljava/lang/String;
    .param p4, "flags"    # I
    .param p5, "ref"    # J

    .prologue
    const/16 v3, 0x2d

    .line 29
    invoke-direct {p0}, Lorg/videolan/libvlc/VLCObject;-><init>()V

    .line 30
    invoke-virtual {p1, v3}, Ljava/lang/String;->lastIndexOf(I)I

    move-result v0

    .line 31
    .local v0, "index":I
    iput-object p1, p0, Lorg/videolan/libvlc/RendererItem;->name:Ljava/lang/String;

    .line 32
    const/4 v1, -0x1

    if-ne v0, v1, :cond_0

    .end local p1    # "name":Ljava/lang/String;
    :goto_0
    iput-object p1, p0, Lorg/videolan/libvlc/RendererItem;->displayName:Ljava/lang/String;

    .line 33
    iput-object p2, p0, Lorg/videolan/libvlc/RendererItem;->type:Ljava/lang/String;

    .line 34
    iput-object p3, p0, Lorg/videolan/libvlc/RendererItem;->iconUrl:Ljava/lang/String;

    .line 35
    iput p4, p0, Lorg/videolan/libvlc/RendererItem;->flags:I

    .line 36
    iput-wide p5, p0, Lorg/videolan/libvlc/RendererItem;->ref:J

    .line 37
    return-void

    .line 32
    .restart local p1    # "name":Ljava/lang/String;
    :cond_0
    const/4 v1, 0x0

    invoke-virtual {p1, v1, v0}, Ljava/lang/String;->substring(II)Ljava/lang/String;

    move-result-object v1

    const/16 v2, 0x20

    invoke-virtual {v1, v3, v2}, Ljava/lang/String;->replace(CC)Ljava/lang/String;

    move-result-object p1

    goto :goto_0
.end method

.method constructor <init>(Lorg/videolan/libvlc/RendererDiscoverer;J)V
    .locals 4
    .param p1, "rd"    # Lorg/videolan/libvlc/RendererDiscoverer;
    .param p2, "ref"    # J

    .prologue
    const/4 v2, 0x0

    .line 19
    invoke-direct {p0, p1}, Lorg/videolan/libvlc/VLCObject;-><init>(Lorg/videolan/libvlc/VLCObject;)V

    .line 20
    invoke-direct {p0, p1, p2, p3}, Lorg/videolan/libvlc/RendererItem;->nativeNewItem(Lorg/videolan/libvlc/RendererDiscoverer;J)Lorg/videolan/libvlc/RendererItem;

    move-result-object v0

    .line 21
    .local v0, "item":Lorg/videolan/libvlc/RendererItem;
    if-nez v0, :cond_0

    move-object v1, v2

    :goto_0
    iput-object v1, p0, Lorg/videolan/libvlc/RendererItem;->name:Ljava/lang/String;

    .line 22
    if-nez v0, :cond_1

    move-object v1, v2

    :goto_1
    iput-object v1, p0, Lorg/videolan/libvlc/RendererItem;->displayName:Ljava/lang/String;

    .line 23
    if-nez v0, :cond_2

    move-object v1, v2

    :goto_2
    iput-object v1, p0, Lorg/videolan/libvlc/RendererItem;->type:Ljava/lang/String;

    .line 24
    if-nez v0, :cond_3

    :goto_3
    iput-object v2, p0, Lorg/videolan/libvlc/RendererItem;->iconUrl:Ljava/lang/String;

    .line 25
    if-nez v0, :cond_4

    const/4 v1, 0x0

    :goto_4
    iput v1, p0, Lorg/videolan/libvlc/RendererItem;->flags:I

    .line 26
    if-nez v0, :cond_5

    .end local p2    # "ref":J
    :goto_5
    iput-wide p2, p0, Lorg/videolan/libvlc/RendererItem;->ref:J

    .line 27
    return-void

    .line 21
    .restart local p2    # "ref":J
    :cond_0
    iget-object v1, v0, Lorg/videolan/libvlc/RendererItem;->name:Ljava/lang/String;

    goto :goto_0

    .line 22
    :cond_1
    iget-object v1, v0, Lorg/videolan/libvlc/RendererItem;->displayName:Ljava/lang/String;

    goto :goto_1

    .line 23
    :cond_2
    iget-object v1, v0, Lorg/videolan/libvlc/RendererItem;->type:Ljava/lang/String;

    goto :goto_2

    .line 24
    :cond_3
    iget-object v2, v0, Lorg/videolan/libvlc/RendererItem;->iconUrl:Ljava/lang/String;

    goto :goto_3

    .line 25
    :cond_4
    iget v1, v0, Lorg/videolan/libvlc/RendererItem;->flags:I

    goto :goto_4

    .line 26
    :cond_5
    iget-wide p2, v0, Lorg/videolan/libvlc/RendererItem;->ref:J

    goto :goto_5
.end method

.method private native nativeNewItem(Lorg/videolan/libvlc/RendererDiscoverer;J)Lorg/videolan/libvlc/RendererItem;
.end method

.method private native nativeReleaseItem()V
.end method


# virtual methods
.method public equals(Ljava/lang/Object;)Z
    .locals 4
    .param p1, "obj"    # Ljava/lang/Object;

    .prologue
    .line 41
    instance-of v0, p1, Lorg/videolan/libvlc/RendererItem;

    if-eqz v0, :cond_0

    iget-wide v0, p0, Lorg/videolan/libvlc/RendererItem;->ref:J

    check-cast p1, Lorg/videolan/libvlc/RendererItem;

    .end local p1    # "obj":Ljava/lang/Object;
    iget-wide v2, p1, Lorg/videolan/libvlc/RendererItem;->ref:J

    cmp-long v0, v0, v2

    if-nez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public bridge synthetic isReleased()Z
    .locals 1

    .prologue
    .line 3
    invoke-super {p0}, Lorg/videolan/libvlc/VLCObject;->isReleased()Z

    move-result v0

    return v0
.end method

.method protected onEventNative(IJJF)Lorg/videolan/libvlc/RendererItem$Event;
    .locals 1
    .param p1, "eventType"    # I
    .param p2, "arg1"    # J
    .param p4, "arg2"    # J
    .param p6, "argf1"    # F

    .prologue
    .line 46
    new-instance v0, Lorg/videolan/libvlc/RendererItem$Event;

    invoke-direct {v0, p1}, Lorg/videolan/libvlc/RendererItem$Event;-><init>(I)V

    return-object v0
.end method

.method protected bridge synthetic onEventNative(IJJF)Lorg/videolan/libvlc/VLCEvent;
    .locals 2

    .prologue
    .line 3
    invoke-virtual/range {p0 .. p6}, Lorg/videolan/libvlc/RendererItem;->onEventNative(IJJF)Lorg/videolan/libvlc/RendererItem$Event;

    move-result-object v0

    return-object v0
.end method

.method protected onReleaseNative()V
    .locals 0

    .prologue
    .line 51
    invoke-direct {p0}, Lorg/videolan/libvlc/RendererItem;->nativeReleaseItem()V

    .line 52
    return-void
.end method
