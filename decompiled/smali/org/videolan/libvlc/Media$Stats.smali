.class public Lorg/videolan/libvlc/Media$Stats;
.super Ljava/lang/Object;
.source "Media.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lorg/videolan/libvlc/Media;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Stats"
.end annotation


# instance fields
.field public final decodedAudio:I

.field public final decodedVideo:I

.field public final demuxBitrate:F

.field public final demuxCorrupted:I

.field public final demuxDiscontinuity:I

.field public final demuxReadBytes:I

.field public final displayedPictures:I

.field public final inputBitrate:F

.field public final lostAbuffers:I

.field public final lostPictures:I

.field public final playedAbuffers:I

.field public final readBytes:I

.field public final sendBitrate:F

.field public final sentBytes:I

.field public final sentPackets:I


# direct methods
.method public constructor <init>(IFIFIIIIIIIIIIF)V
    .locals 0
    .param p1, "readBytes"    # I
    .param p2, "inputBitrate"    # F
    .param p3, "demuxReadBytes"    # I
    .param p4, "demuxBitrate"    # F
    .param p5, "demuxCorrupted"    # I
    .param p6, "demuxDiscontinuity"    # I
    .param p7, "decodedVideo"    # I
    .param p8, "decodedAudio"    # I
    .param p9, "displayedPictures"    # I
    .param p10, "lostPictures"    # I
    .param p11, "playedAbuffers"    # I
    .param p12, "lostAbuffers"    # I
    .param p13, "sentPackets"    # I
    .param p14, "sentBytes"    # I
    .param p15, "sendBitrate"    # F

    .prologue
    .line 365
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 366
    iput p1, p0, Lorg/videolan/libvlc/Media$Stats;->readBytes:I

    .line 367
    iput p2, p0, Lorg/videolan/libvlc/Media$Stats;->inputBitrate:F

    .line 368
    iput p3, p0, Lorg/videolan/libvlc/Media$Stats;->demuxReadBytes:I

    .line 369
    iput p4, p0, Lorg/videolan/libvlc/Media$Stats;->demuxBitrate:F

    .line 370
    iput p5, p0, Lorg/videolan/libvlc/Media$Stats;->demuxCorrupted:I

    .line 371
    iput p6, p0, Lorg/videolan/libvlc/Media$Stats;->demuxDiscontinuity:I

    .line 372
    iput p7, p0, Lorg/videolan/libvlc/Media$Stats;->decodedVideo:I

    .line 373
    iput p8, p0, Lorg/videolan/libvlc/Media$Stats;->decodedAudio:I

    .line 374
    iput p9, p0, Lorg/videolan/libvlc/Media$Stats;->displayedPictures:I

    .line 375
    iput p10, p0, Lorg/videolan/libvlc/Media$Stats;->lostPictures:I

    .line 376
    iput p11, p0, Lorg/videolan/libvlc/Media$Stats;->playedAbuffers:I

    .line 377
    iput p12, p0, Lorg/videolan/libvlc/Media$Stats;->lostAbuffers:I

    .line 378
    iput p13, p0, Lorg/videolan/libvlc/Media$Stats;->sentPackets:I

    .line 379
    iput p14, p0, Lorg/videolan/libvlc/Media$Stats;->sentBytes:I

    .line 380
    iput p15, p0, Lorg/videolan/libvlc/Media$Stats;->sendBitrate:F

    .line 381
    return-void
.end method
