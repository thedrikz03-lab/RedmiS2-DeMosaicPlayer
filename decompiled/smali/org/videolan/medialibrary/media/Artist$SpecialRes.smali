.class Lorg/videolan/medialibrary/media/Artist$SpecialRes;
.super Ljava/lang/Object;
.source "Artist.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lorg/videolan/medialibrary/media/Artist;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = "SpecialRes"
.end annotation


# static fields
.field static UNKNOWN_ARTIST:Ljava/lang/String;

.field static VARIOUS_ARTISTS:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .locals 2

    .prologue
    .line 17
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getContext()Landroid/content/Context;

    move-result-object v0

    sget v1, Lunitydirectionkit/universalmediaplayer/R$string;->unknown_artist:I

    invoke-virtual {v0, v1}, Landroid/content/Context;->getString(I)Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lorg/videolan/medialibrary/media/Artist$SpecialRes;->UNKNOWN_ARTIST:Ljava/lang/String;

    .line 18
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getContext()Landroid/content/Context;

    move-result-object v0

    sget v1, Lunitydirectionkit/universalmediaplayer/R$string;->various_artists:I

    invoke-virtual {v0, v1}, Landroid/content/Context;->getString(I)Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lorg/videolan/medialibrary/media/Artist$SpecialRes;->VARIOUS_ARTISTS:Ljava/lang/String;

    return-void
.end method

.method constructor <init>()V
    .locals 0

    .prologue
    .line 16
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method
