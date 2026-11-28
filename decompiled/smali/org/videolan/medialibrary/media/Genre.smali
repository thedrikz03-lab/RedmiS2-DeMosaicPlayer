.class public Lorg/videolan/medialibrary/media/Genre;
.super Lorg/videolan/medialibrary/media/MediaLibraryItem;
.source "Genre.java"


# static fields
.field public static CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lorg/videolan/medialibrary/media/Genre;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 38
    new-instance v0, Lorg/videolan/medialibrary/media/Genre$1;

    invoke-direct {v0}, Lorg/videolan/medialibrary/media/Genre$1;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/media/Genre;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method public constructor <init>(JLjava/lang/String;)V
    .locals 1
    .param p1, "id"    # J
    .param p3, "title"    # Ljava/lang/String;

    .prologue
    .line 11
    invoke-direct {p0, p1, p2, p3}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(JLjava/lang/String;)V

    .line 12
    return-void
.end method

.method public constructor <init>(Landroid/os/Parcel;)V
    .locals 0
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 49
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(Landroid/os/Parcel;)V

    .line 50
    return-void
.end method

.method private native nativeGetAlbumsFromGenre(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/Album;
.end method

.method private native nativeGetArtistsFromGenre(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/Artist;
.end method

.method private native nativeGetTracksFromGenre(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method


# virtual methods
.method public getAlbums()[Lorg/videolan/medialibrary/media/Album;
    .locals 4

    .prologue
    .line 15
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 16
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v0, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Genre;->mId:J

    invoke-direct {p0, v0, v2, v3}, Lorg/videolan/medialibrary/media/Genre;->nativeGetAlbumsFromGenre(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/Album;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    const/4 v1, 0x0

    new-array v1, v1, [Lorg/videolan/medialibrary/media/Album;

    goto :goto_0
.end method

.method public getArtists()[Lorg/videolan/medialibrary/media/Artist;
    .locals 4

    .prologue
    .line 20
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 21
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v0, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Genre;->mId:J

    invoke-direct {p0, v0, v2, v3}, Lorg/videolan/medialibrary/media/Genre;->nativeGetArtistsFromGenre(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/Artist;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    const/4 v1, 0x0

    new-array v1, v1, [Lorg/videolan/medialibrary/media/Artist;

    goto :goto_0
.end method

.method public getItemType()I
    .locals 1

    .prologue
    .line 31
    const/16 v0, 0x8

    return v0
.end method

.method public getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 4

    .prologue
    .line 25
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 26
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v0, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Genre;->mId:J

    invoke-direct {p0, v0, v2, v3}, Lorg/videolan/medialibrary/media/Genre;->nativeGetTracksFromGenre(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    sget-object v1, Lorg/videolan/medialibrary/Medialibrary;->EMPTY_COLLECTION:[Lorg/videolan/medialibrary/media/MediaWrapper;

    goto :goto_0
.end method
