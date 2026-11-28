.class public Lorg/videolan/medialibrary/media/Artist;
.super Lorg/videolan/medialibrary/media/MediaLibraryItem;
.source "Artist.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/medialibrary/media/Artist$SpecialRes;
    }
.end annotation


# static fields
.field public static CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lorg/videolan/medialibrary/media/Artist;",
            ">;"
        }
    .end annotation
.end field


# instance fields
.field private artworkMrl:Ljava/lang/String;

.field private musicBrainzId:Ljava/lang/String;

.field private shortBio:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 79
    new-instance v0, Lorg/videolan/medialibrary/media/Artist$1;

    invoke-direct {v0}, Lorg/videolan/medialibrary/media/Artist$1;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/media/Artist;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method public constructor <init>(JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .locals 3
    .param p1, "id"    # J
    .param p3, "name"    # Ljava/lang/String;
    .param p4, "shortBio"    # Ljava/lang/String;
    .param p5, "artworkMrl"    # Ljava/lang/String;
    .param p6, "musicBrainzId"    # Ljava/lang/String;

    .prologue
    .line 22
    invoke-direct {p0, p1, p2, p3}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(JLjava/lang/String;)V

    .line 23
    iput-object p4, p0, Lorg/videolan/medialibrary/media/Artist;->shortBio:Ljava/lang/String;

    .line 24
    if-eqz p5, :cond_1

    invoke-static {p5}, Lorg/videolan/libvlc/util/VLCUtil;->UriFromMrl(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    invoke-virtual {v0}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v0

    :goto_0
    iput-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->artworkMrl:Ljava/lang/String;

    .line 25
    iput-object p6, p0, Lorg/videolan/medialibrary/media/Artist;->musicBrainzId:Ljava/lang/String;

    .line 26
    const-wide/16 v0, 0x1

    cmp-long v0, p1, v0

    if-nez v0, :cond_2

    .line 27
    sget-object v0, Lorg/videolan/medialibrary/media/Artist$SpecialRes;->UNKNOWN_ARTIST:Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->mTitle:Ljava/lang/String;

    .line 31
    :cond_0
    :goto_1
    return-void

    .line 24
    :cond_1
    const/4 v0, 0x0

    goto :goto_0

    .line 28
    :cond_2
    const-wide/16 v0, 0x2

    cmp-long v0, p1, v0

    if-nez v0, :cond_0

    .line 29
    sget-object v0, Lorg/videolan/medialibrary/media/Artist$SpecialRes;->VARIOUS_ARTISTS:Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->mTitle:Ljava/lang/String;

    goto :goto_1
.end method

.method private constructor <init>(Landroid/os/Parcel;)V
    .locals 1
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 91
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(Landroid/os/Parcel;)V

    .line 92
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->shortBio:Ljava/lang/String;

    .line 93
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->artworkMrl:Ljava/lang/String;

    .line 94
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->musicBrainzId:Ljava/lang/String;

    .line 95
    return-void
.end method

.method synthetic constructor <init>(Landroid/os/Parcel;Lorg/videolan/medialibrary/media/Artist$1;)V
    .locals 0
    .param p1, "x0"    # Landroid/os/Parcel;
    .param p2, "x1"    # Lorg/videolan/medialibrary/media/Artist$1;

    .prologue
    .line 10
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/Artist;-><init>(Landroid/os/Parcel;)V

    return-void
.end method

.method private native nativeGetAlbumsFromArtist(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/Album;
.end method

.method private native nativeGetMediaFromArtist(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method


# virtual methods
.method public getAlbums()[Lorg/videolan/medialibrary/media/Album;
    .locals 4

    .prologue
    .line 54
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 55
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v0, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Artist;->mId:J

    invoke-direct {p0, v0, v2, v3}, Lorg/videolan/medialibrary/media/Artist;->nativeGetAlbumsFromArtist(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/Album;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    const/4 v1, 0x0

    new-array v1, v1, [Lorg/videolan/medialibrary/media/Album;

    goto :goto_0
.end method

.method public getArtworkMrl()Ljava/lang/String;
    .locals 1

    .prologue
    .line 38
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->artworkMrl:Ljava/lang/String;

    return-object v0
.end method

.method public getItemType()I
    .locals 1

    .prologue
    .line 65
    const/4 v0, 0x4

    return v0
.end method

.method public getMusicBrainzId()Ljava/lang/String;
    .locals 1

    .prologue
    .line 42
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->musicBrainzId:Ljava/lang/String;

    return-object v0
.end method

.method public getShortBio()Ljava/lang/String;
    .locals 1

    .prologue
    .line 34
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->shortBio:Ljava/lang/String;

    return-object v0
.end method

.method public getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 4

    .prologue
    .line 59
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 60
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v0, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Artist;->mId:J

    invoke-direct {p0, v0, v2, v3}, Lorg/videolan/medialibrary/media/Artist;->nativeGetMediaFromArtist(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    sget-object v1, Lorg/videolan/medialibrary/Medialibrary;->EMPTY_COLLECTION:[Lorg/videolan/medialibrary/media/MediaWrapper;

    goto :goto_0
.end method

.method public setArtworkMrl(Ljava/lang/String;)V
    .locals 0
    .param p1, "artworkMrl"    # Ljava/lang/String;

    .prologue
    .line 50
    iput-object p1, p0, Lorg/videolan/medialibrary/media/Artist;->artworkMrl:Ljava/lang/String;

    .line 51
    return-void
.end method

.method public setShortBio(Ljava/lang/String;)V
    .locals 0
    .param p1, "shortBio"    # Ljava/lang/String;

    .prologue
    .line 46
    iput-object p1, p0, Lorg/videolan/medialibrary/media/Artist;->shortBio:Ljava/lang/String;

    .line 47
    return-void
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 1
    .param p1, "parcel"    # Landroid/os/Parcel;
    .param p2, "i"    # I

    .prologue
    .line 73
    invoke-super {p0, p1, p2}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->writeToParcel(Landroid/os/Parcel;I)V

    .line 74
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->shortBio:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 75
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->artworkMrl:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 76
    iget-object v0, p0, Lorg/videolan/medialibrary/media/Artist;->musicBrainzId:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 77
    return-void
.end method
