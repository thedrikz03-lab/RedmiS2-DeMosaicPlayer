.class public Lorg/videolan/libvlc/RendererDiscoverer$Event;
.super Lorg/videolan/libvlc/VLCEvent;
.source "RendererDiscoverer.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lorg/videolan/libvlc/RendererDiscoverer;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Event"
.end annotation


# static fields
.field public static final ItemAdded:I = 0x502

.field public static final ItemDeleted:I = 0x503


# instance fields
.field private item:Lorg/videolan/libvlc/RendererItem;


# direct methods
.method protected constructor <init>(IJLorg/videolan/libvlc/RendererItem;)V
    .locals 0
    .param p1, "type"    # I
    .param p2, "nativeHolder"    # J
    .param p4, "item"    # Lorg/videolan/libvlc/RendererItem;

    .prologue
    .line 36
    invoke-direct {p0, p1, p2, p3}, Lorg/videolan/libvlc/VLCEvent;-><init>(IJ)V

    .line 37
    iput-object p4, p0, Lorg/videolan/libvlc/RendererDiscoverer$Event;->item:Lorg/videolan/libvlc/RendererItem;

    .line 38
    return-void
.end method


# virtual methods
.method public getItem()Lorg/videolan/libvlc/RendererItem;
    .locals 1

    .prologue
    .line 41
    iget-object v0, p0, Lorg/videolan/libvlc/RendererDiscoverer$Event;->item:Lorg/videolan/libvlc/RendererItem;

    return-object v0
.end method
