.class public Lorg/videolan/medialibrary/media/Album;
.super Lorg/videolan/medialibrary/media/MediaLibraryItem;
.source "Album.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/medialibrary/media/Album$SpecialRes;
    }
.end annotation


# static fields
.field public static CREATOR:Landroid/os/Parcelable$Creator; = null
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lorg/videolan/medialibrary/media/Album;",
            ">;"
        }
    .end annotation
.end field

.field public static final TAG:Ljava/lang/String; = "VLC/Album"


# instance fields
.field private albumArtist:Ljava/lang/String;

.field private albumArtistId:J

.field private artworkMrl:Ljava/lang/String;

.field private duration:I

.field private mTracksCount:I

.field private releaseYear:I


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 93
    new-instance v0, Lorg/videolan/medialibrary/media/Album$1;

    invoke-direct {v0}, Lorg/videolan/medialibrary/media/Album$1;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/media/Album;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method public constructor <init>(JLjava/lang/String;ILjava/lang/String;Ljava/lang/String;JII)V
    .locals 3
    .param p1, "id"    # J
    .param p3, "title"    # Ljava/lang/String;
    .param p4, "releaseYear"    # I
    .param p5, "artworkMrl"    # Ljava/lang/String;
    .param p6, "albumArtist"    # Ljava/lang/String;
    .param p7, "albumArtistId"    # J
    .param p9, "nbTracks"    # I
    .param p10, "duration"    # I

    .prologue
    const/4 v1, 0x0

    .line 25
    invoke-direct {p0, p1, p2, p3}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(JLjava/lang/String;)V

    .line 26
    iput p4, p0, Lorg/videolan/medialibrary/media/Album;->releaseYear:I

    .line 27
    if-eqz p5, :cond_3

    invoke-static {p5}, Lorg/videolan/libvlc/util/VLCUtil;->UriFromMrl(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    invoke-virtual {v0}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v0

    :goto_0
    iput-object v0, p0, Lorg/videolan/medialibrary/media/Album;->artworkMrl:Ljava/lang/String;

    .line 28
    if-eqz p6, :cond_0

    invoke-virtual {p6}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v1

    :cond_0
    iput-object v1, p0, Lorg/videolan/medialibrary/media/Album;->albumArtist:Ljava/lang/String;

    .line 29
    iput-wide p7, p0, Lorg/videolan/medialibrary/media/Album;->albumArtistId:J

    .line 30
    iput p9, p0, Lorg/videolan/medialibrary/media/Album;->mTracksCount:I

    .line 31
    iput p10, p0, Lorg/videolan/medialibrary/media/Album;->duration:I

    .line 32
    invoke-static {p3}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-eqz v0, :cond_1

    sget-object v0, Lorg/videolan/medialibrary/media/Album$SpecialRes;->UNKNOWN_ALBUM:Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Album;->mTitle:Ljava/lang/String;

    .line 33
    :cond_1
    const-wide/16 v0, 0x1

    cmp-long v0, p7, v0

    if-nez v0, :cond_4

    .line 34
    sget-object v0, Lorg/videolan/medialibrary/media/Artist$SpecialRes;->UNKNOWN_ARTIST:Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Album;->albumArtist:Ljava/lang/String;

    .line 38
    :cond_2
    :goto_1
    return-void

    :cond_3
    move-object v0, v1

    .line 27
    goto :goto_0

    .line 35
    :cond_4
    const-wide/16 v0, 0x2

    cmp-long v0, p7, v0

    if-nez v0, :cond_2

    .line 36
    sget-object v0, Lorg/videolan/medialibrary/media/Artist$SpecialRes;->VARIOUS_ARTISTS:Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Album;->albumArtist:Ljava/lang/String;

    goto :goto_1
.end method

.method private constructor <init>(Landroid/os/Parcel;)V
    .locals 2
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 105
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(Landroid/os/Parcel;)V

    .line 106
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v0

    iput v0, p0, Lorg/videolan/medialibrary/media/Album;->releaseYear:I

    .line 107
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Album;->artworkMrl:Ljava/lang/String;

    .line 108
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Album;->albumArtist:Ljava/lang/String;

    .line 109
    invoke-virtual {p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v0

    iput-wide v0, p0, Lorg/videolan/medialibrary/media/Album;->albumArtistId:J

    .line 110
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v0

    iput v0, p0, Lorg/videolan/medialibrary/media/Album;->mTracksCount:I

    .line 111
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v0

    iput v0, p0, Lorg/videolan/medialibrary/media/Album;->duration:I

    .line 112
    return-void
.end method

.method synthetic constructor <init>(Landroid/os/Parcel;Lorg/videolan/medialibrary/media/Album$1;)V
    .locals 0
    .param p1, "x0"    # Landroid/os/Parcel;
    .param p2, "x1"    # Lorg/videolan/medialibrary/media/Album$1;

    .prologue
    .line 11
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/Album;-><init>(Landroid/os/Parcel;)V

    return-void
.end method

.method private native nativeGetTracksFromAlbum(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method


# virtual methods
.method public getAlbumArtist()Lorg/videolan/medialibrary/media/Artist;
    .locals 1

    .prologue
    .line 59
    const/4 v0, 0x0

    return-object v0
.end method

.method public getArtworkMrl()Ljava/lang/String;
    .locals 1

    .prologue
    .line 54
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Album;->artworkMrl:Ljava/lang/String;

    return-object v0
.end method

.method public getDescription()Ljava/lang/String;
    .locals 1

    .prologue
    .line 46
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Album;->albumArtist:Ljava/lang/String;

    return-object v0
.end method

.method public getDuration()I
    .locals 1

    .prologue
    .line 67
    iget v0, p0, Lorg/videolan/medialibrary/media/Album;->duration:I

    return v0
.end method

.method public getId()J
    .locals 2

    .prologue
    .line 41
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/Album;->mId:J

    return-wide v0
.end method

.method public getItemType()I
    .locals 1

    .prologue
    .line 77
    const/4 v0, 0x2

    return v0
.end method

.method public getReleaseYear()I
    .locals 1

    .prologue
    .line 50
    iget v0, p0, Lorg/videolan/medialibrary/media/Album;->releaseYear:I

    return v0
.end method

.method public getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 4

    .prologue
    .line 71
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 72
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v0, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Album;->mId:J

    invoke-direct {p0, v0, v2, v3}, Lorg/videolan/medialibrary/media/Album;->nativeGetTracksFromAlbum(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    sget-object v1, Lorg/videolan/medialibrary/Medialibrary;->EMPTY_COLLECTION:[Lorg/videolan/medialibrary/media/MediaWrapper;

    goto :goto_0
.end method

.method public getTracksCount()I
    .locals 1

    .prologue
    .line 63
    iget v0, p0, Lorg/videolan/medialibrary/media/Album;->mTracksCount:I

    return v0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 2
    .param p1, "parcel"    # Landroid/os/Parcel;
    .param p2, "i"    # I

    .prologue
    .line 84
    invoke-super {p0, p1, p2}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->writeToParcel(Landroid/os/Parcel;I)V

    .line 85
    iget v0, p0, Lorg/videolan/medialibrary/media/Album;->releaseYear:I

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 86
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Album;->artworkMrl:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 87
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Album;->albumArtist:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 88
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/Album;->albumArtistId:J

    invoke-virtual {p1, v0, v1}, Landroid/os/Parcel;->writeLong(J)V

    .line 89
    iget v0, p0, Lorg/videolan/medialibrary/media/Album;->mTracksCount:I

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 90
    iget v0, p0, Lorg/videolan/medialibrary/media/Album;->duration:I

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 91
    return-void
.end method
