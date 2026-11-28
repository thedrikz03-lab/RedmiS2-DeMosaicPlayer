.class public Lorg/videolan/medialibrary/media/Playlist;
.super Lorg/videolan/medialibrary/media/MediaLibraryItem;
.source "Playlist.java"


# static fields
.field public static CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lorg/videolan/medialibrary/media/Playlist;",
            ">;"
        }
    .end annotation
.end field


# instance fields
.field private mTracksCount:I


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 73
    new-instance v0, Lorg/videolan/medialibrary/media/Playlist$1;

    invoke-direct {v0}, Lorg/videolan/medialibrary/media/Playlist$1;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/media/Playlist;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method protected constructor <init>(JLjava/lang/String;I)V
    .locals 1
    .param p1, "id"    # J
    .param p3, "name"    # Ljava/lang/String;
    .param p4, "trackCount"    # I

    .prologue
    .line 15
    invoke-direct {p0, p1, p2, p3}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(JLjava/lang/String;)V

    .line 16
    iput p4, p0, Lorg/videolan/medialibrary/media/Playlist;->mTracksCount:I

    .line 17
    return-void
.end method

.method private constructor <init>(Landroid/os/Parcel;)V
    .locals 1
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 91
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(Landroid/os/Parcel;)V

    .line 92
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v0

    iput v0, p0, Lorg/videolan/medialibrary/media/Playlist;->mTracksCount:I

    .line 93
    return-void
.end method

.method synthetic constructor <init>(Landroid/os/Parcel;Lorg/videolan/medialibrary/media/Playlist$1;)V
    .locals 0
    .param p1, "x0"    # Landroid/os/Parcel;
    .param p2, "x1"    # Lorg/videolan/medialibrary/media/Playlist$1;

    .prologue
    .line 10
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/Playlist;-><init>(Landroid/os/Parcel;)V

    return-void
.end method

.method private native nativeGetTracksFromPlaylist(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativePlaylistAdd(Lorg/videolan/medialibrary/Medialibrary;JJI)Z
.end method

.method private native nativePlaylistAppend(Lorg/videolan/medialibrary/Medialibrary;JJ)Z
.end method

.method private native nativePlaylistAppendGroup(Lorg/videolan/medialibrary/Medialibrary;J[J)Z
.end method

.method private native nativePlaylistDelete(Lorg/videolan/medialibrary/Medialibrary;J)Z
.end method

.method private native nativePlaylistMove(Lorg/videolan/medialibrary/Medialibrary;JJI)Z
.end method

.method private native nativePlaylistRemove(Lorg/videolan/medialibrary/Medialibrary;JJ)Z
.end method


# virtual methods
.method public add(JI)Z
    .locals 7
    .param p1, "mediaId"    # J
    .param p3, "position"    # I

    .prologue
    .line 54
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v1

    .line 55
    .local v1, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v1, :cond_0

    invoke-virtual {v1}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v0

    if-eqz v0, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Playlist;->mId:J

    move-object v0, p0

    move-wide v4, p1

    move v6, p3

    invoke-direct/range {v0 .. v6}, Lorg/videolan/medialibrary/media/Playlist;->nativePlaylistAdd(Lorg/videolan/medialibrary/Medialibrary;JJI)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public append(J)Z
    .locals 7
    .param p1, "mediaId"    # J

    .prologue
    .line 34
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v1

    .line 35
    .local v1, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v1, :cond_0

    invoke-virtual {v1}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v0

    if-eqz v0, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Playlist;->mId:J

    move-object v0, p0

    move-wide v4, p1

    invoke-direct/range {v0 .. v5}, Lorg/videolan/medialibrary/media/Playlist;->nativePlaylistAppend(Lorg/videolan/medialibrary/Medialibrary;JJ)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public append(Ljava/util/List;)Z
    .locals 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List",
            "<",
            "Ljava/lang/Long;",
            ">;)Z"
        }
    .end annotation

    .prologue
    .line 44
    .local p1, "mediaIds":Ljava/util/List;, "Ljava/util/List<Ljava/lang/Long;>;"
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v2

    .line 45
    .local v2, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v2, :cond_0

    invoke-virtual {v2}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v3

    if-nez v3, :cond_1

    .line 46
    :cond_0
    const/4 v3, 0x0

    .line 50
    :goto_0
    return v3

    .line 47
    :cond_1
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v3

    new-array v1, v3, [J

    .line 48
    .local v1, "ids":[J
    const/4 v0, 0x0

    .local v0, "i":I
    :goto_1
    array-length v3, v1

    if-ge v0, v3, :cond_2

    .line 49
    invoke-interface {p1, v0}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Ljava/lang/Long;

    invoke-virtual {v3}, Ljava/lang/Long;->longValue()J

    move-result-wide v4

    aput-wide v4, v1, v0

    .line 48
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 50
    :cond_2
    iget-wide v4, p0, Lorg/videolan/medialibrary/media/Playlist;->mId:J

    invoke-direct {p0, v2, v4, v5, v1}, Lorg/videolan/medialibrary/media/Playlist;->nativePlaylistAppendGroup(Lorg/videolan/medialibrary/Medialibrary;J[J)Z

    move-result v3

    goto :goto_0
.end method

.method public append([J)Z
    .locals 4
    .param p1, "mediaIds"    # [J

    .prologue
    .line 39
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 40
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v0, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Playlist;->mId:J

    invoke-direct {p0, v0, v2, v3, p1}, Lorg/videolan/medialibrary/media/Playlist;->nativePlaylistAppendGroup(Lorg/videolan/medialibrary/Medialibrary;J[J)Z

    move-result v1

    if-eqz v1, :cond_0

    const/4 v1, 0x1

    :goto_0
    return v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public delete()Z
    .locals 4

    .prologue
    .line 69
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 70
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v0, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Playlist;->mId:J

    invoke-direct {p0, v0, v2, v3}, Lorg/videolan/medialibrary/media/Playlist;->nativePlaylistDelete(Lorg/videolan/medialibrary/Medialibrary;J)Z

    move-result v1

    if-eqz v1, :cond_0

    const/4 v1, 0x1

    :goto_0
    return v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public getItemType()I
    .locals 1

    .prologue
    .line 30
    const/16 v0, 0x10

    return v0
.end method

.method public getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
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

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Playlist;->mId:J

    invoke-direct {p0, v0, v2, v3}, Lorg/videolan/medialibrary/media/Playlist;->nativeGetTracksFromPlaylist(Lorg/videolan/medialibrary/Medialibrary;J)[Lorg/videolan/medialibrary/media/MediaWrapper;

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
    .line 25
    iget v0, p0, Lorg/videolan/medialibrary/media/Playlist;->mTracksCount:I

    return v0
.end method

.method public move(JI)Z
    .locals 7
    .param p1, "mediaId"    # J
    .param p3, "position"    # I

    .prologue
    .line 59
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v1

    .line 60
    .local v1, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v1, :cond_0

    invoke-virtual {v1}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v0

    if-eqz v0, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Playlist;->mId:J

    move-object v0, p0

    move-wide v4, p1

    move v6, p3

    invoke-direct/range {v0 .. v6}, Lorg/videolan/medialibrary/media/Playlist;->nativePlaylistMove(Lorg/videolan/medialibrary/Medialibrary;JJI)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public remove(J)Z
    .locals 7
    .param p1, "mediaId"    # J

    .prologue
    .line 64
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v1

    .line 65
    .local v1, "ml":Lorg/videolan/medialibrary/Medialibrary;
    if-eqz v1, :cond_0

    invoke-virtual {v1}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v0

    if-eqz v0, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/Playlist;->mId:J

    move-object v0, p0

    move-wide v4, p1

    invoke-direct/range {v0 .. v5}, Lorg/videolan/medialibrary/media/Playlist;->nativePlaylistRemove(Lorg/videolan/medialibrary/Medialibrary;JJ)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 1
    .param p1, "parcel"    # Landroid/os/Parcel;
    .param p2, "i"    # I

    .prologue
    .line 86
    invoke-super {p0, p1, p2}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->writeToParcel(Landroid/os/Parcel;I)V

    .line 87
    iget v0, p0, Lorg/videolan/medialibrary/media/Playlist;->mTracksCount:I

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 88
    return-void
.end method
