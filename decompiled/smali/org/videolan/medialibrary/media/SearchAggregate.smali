.class public Lorg/videolan/medialibrary/media/SearchAggregate;
.super Ljava/lang/Object;
.source "SearchAggregate.java"


# instance fields
.field private final albums:[Lorg/videolan/medialibrary/media/Album;

.field private final artists:[Lorg/videolan/medialibrary/media/Artist;

.field private final genres:[Lorg/videolan/medialibrary/media/Genre;

.field private final mediaSearchAggregate:Lorg/videolan/medialibrary/media/MediaSearchAggregate;

.field private final playlists:[Lorg/videolan/medialibrary/media/Playlist;


# direct methods
.method public constructor <init>()V
    .locals 1

    .prologue
    const/4 v0, 0x0

    .line 13
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 14
    iput-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->albums:[Lorg/videolan/medialibrary/media/Album;

    .line 15
    iput-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->artists:[Lorg/videolan/medialibrary/media/Artist;

    .line 16
    iput-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->genres:[Lorg/videolan/medialibrary/media/Genre;

    .line 17
    iput-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->mediaSearchAggregate:Lorg/videolan/medialibrary/media/MediaSearchAggregate;

    .line 18
    iput-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->playlists:[Lorg/videolan/medialibrary/media/Playlist;

    return-void
.end method

.method public constructor <init>([Lorg/videolan/medialibrary/media/Album;[Lorg/videolan/medialibrary/media/Artist;[Lorg/videolan/medialibrary/media/Genre;Lorg/videolan/medialibrary/media/MediaSearchAggregate;[Lorg/videolan/medialibrary/media/Playlist;)V
    .locals 0
    .param p1, "albums"    # [Lorg/videolan/medialibrary/media/Album;
    .param p2, "artists"    # [Lorg/videolan/medialibrary/media/Artist;
    .param p3, "genres"    # [Lorg/videolan/medialibrary/media/Genre;
    .param p4, "mediaSearchAggregate"    # Lorg/videolan/medialibrary/media/MediaSearchAggregate;
    .param p5, "playlists"    # [Lorg/videolan/medialibrary/media/Playlist;

    .prologue
    .line 20
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 21
    iput-object p1, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->albums:[Lorg/videolan/medialibrary/media/Album;

    .line 22
    iput-object p2, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->artists:[Lorg/videolan/medialibrary/media/Artist;

    .line 23
    iput-object p3, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->genres:[Lorg/videolan/medialibrary/media/Genre;

    .line 24
    iput-object p4, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->mediaSearchAggregate:Lorg/videolan/medialibrary/media/MediaSearchAggregate;

    .line 25
    iput-object p5, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->playlists:[Lorg/videolan/medialibrary/media/Playlist;

    .line 26
    return-void
.end method


# virtual methods
.method public getAlbums()[Lorg/videolan/medialibrary/media/Album;
    .locals 1

    .prologue
    .line 29
    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->albums:[Lorg/videolan/medialibrary/media/Album;

    return-object v0
.end method

.method public getArtists()[Lorg/videolan/medialibrary/media/Artist;
    .locals 1

    .prologue
    .line 33
    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->artists:[Lorg/videolan/medialibrary/media/Artist;

    return-object v0
.end method

.method public getGenres()[Lorg/videolan/medialibrary/media/Genre;
    .locals 1

    .prologue
    .line 37
    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->genres:[Lorg/videolan/medialibrary/media/Genre;

    return-object v0
.end method

.method public getMediaSearchAggregate()Lorg/videolan/medialibrary/media/MediaSearchAggregate;
    .locals 1

    .prologue
    .line 41
    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->mediaSearchAggregate:Lorg/videolan/medialibrary/media/MediaSearchAggregate;

    return-object v0
.end method

.method public getPlaylists()[Lorg/videolan/medialibrary/media/Playlist;
    .locals 1

    .prologue
    .line 45
    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->playlists:[Lorg/videolan/medialibrary/media/Playlist;

    return-object v0
.end method

.method public isEmpty()Z
    .locals 1

    .prologue
    .line 49
    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->albums:[Lorg/videolan/medialibrary/media/Album;

    invoke-static {v0}, Lorg/videolan/medialibrary/Tools;->isArrayEmpty([Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1

    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->artists:[Lorg/videolan/medialibrary/media/Artist;

    invoke-static {v0}, Lorg/videolan/medialibrary/Tools;->isArrayEmpty([Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1

    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->genres:[Lorg/videolan/medialibrary/media/Genre;

    invoke-static {v0}, Lorg/videolan/medialibrary/Tools;->isArrayEmpty([Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1

    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->playlists:[Lorg/videolan/medialibrary/media/Playlist;

    invoke-static {v0}, Lorg/videolan/medialibrary/Tools;->isArrayEmpty([Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1

    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->mediaSearchAggregate:Lorg/videolan/medialibrary/media/MediaSearchAggregate;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->mediaSearchAggregate:Lorg/videolan/medialibrary/media/MediaSearchAggregate;

    invoke-virtual {v0}, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->isEmpty()Z

    move-result v0

    if-eqz v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public toString()Ljava/lang/String;
    .locals 11

    .prologue
    const/4 v5, 0x0

    .line 54
    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    .line 55
    .local v4, "sb":Ljava/lang/StringBuilder;
    iget-object v6, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->albums:[Lorg/videolan/medialibrary/media/Album;

    array-length v6, v6

    if-lez v6, :cond_0

    .line 56
    const-string v6, "Albums:\n"

    invoke-virtual {v4, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 57
    iget-object v7, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->albums:[Lorg/videolan/medialibrary/media/Album;

    array-length v8, v7

    move v6, v5

    :goto_0
    if-ge v6, v8, :cond_0

    aget-object v0, v7, v6

    .line 58
    .local v0, "album":Lorg/videolan/medialibrary/media/Album;
    invoke-virtual {v0}, Lorg/videolan/medialibrary/media/Album;->getTitle()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v4, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, "\n"

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 57
    add-int/lit8 v6, v6, 0x1

    goto :goto_0

    .line 60
    .end local v0    # "album":Lorg/videolan/medialibrary/media/Album;
    :cond_0
    iget-object v6, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->artists:[Lorg/videolan/medialibrary/media/Artist;

    array-length v6, v6

    if-lez v6, :cond_1

    .line 61
    const-string v6, "Artists:\n"

    invoke-virtual {v4, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 62
    iget-object v7, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->artists:[Lorg/videolan/medialibrary/media/Artist;

    array-length v8, v7

    move v6, v5

    :goto_1
    if-ge v6, v8, :cond_1

    aget-object v1, v7, v6

    .line 63
    .local v1, "artist":Lorg/videolan/medialibrary/media/Artist;
    invoke-virtual {v1}, Lorg/videolan/medialibrary/media/Artist;->getTitle()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v4, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, "\n"

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 62
    add-int/lit8 v6, v6, 0x1

    goto :goto_1

    .line 65
    .end local v1    # "artist":Lorg/videolan/medialibrary/media/Artist;
    :cond_1
    iget-object v6, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->genres:[Lorg/videolan/medialibrary/media/Genre;

    array-length v6, v6

    if-lez v6, :cond_2

    .line 66
    const-string v6, "Genres:\n"

    invoke-virtual {v4, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 67
    iget-object v7, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->genres:[Lorg/videolan/medialibrary/media/Genre;

    array-length v8, v7

    move v6, v5

    :goto_2
    if-ge v6, v8, :cond_2

    aget-object v2, v7, v6

    .line 68
    .local v2, "genre":Lorg/videolan/medialibrary/media/Genre;
    invoke-virtual {v2}, Lorg/videolan/medialibrary/media/Genre;->getTitle()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v4, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, "\n"

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 67
    add-int/lit8 v6, v6, 0x1

    goto :goto_2

    .line 70
    .end local v2    # "genre":Lorg/videolan/medialibrary/media/Genre;
    :cond_2
    iget-object v6, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->mediaSearchAggregate:Lorg/videolan/medialibrary/media/MediaSearchAggregate;

    if-eqz v6, :cond_3

    .line 71
    iget-object v6, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->mediaSearchAggregate:Lorg/videolan/medialibrary/media/MediaSearchAggregate;

    invoke-virtual {v6}, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->toString()Ljava/lang/String;

    move-result-object v6

    invoke-virtual {v4, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 72
    :cond_3
    iget-object v6, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->playlists:[Lorg/videolan/medialibrary/media/Playlist;

    array-length v6, v6

    if-lez v6, :cond_4

    .line 73
    const-string v6, "Playlists:\n"

    invoke-virtual {v4, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 74
    iget-object v6, p0, Lorg/videolan/medialibrary/media/SearchAggregate;->playlists:[Lorg/videolan/medialibrary/media/Playlist;

    array-length v7, v6

    :goto_3
    if-ge v5, v7, :cond_4

    aget-object v3, v6, v5

    .line 75
    .local v3, "playlist":Lorg/videolan/medialibrary/media/Playlist;
    invoke-virtual {v3}, Lorg/videolan/medialibrary/media/Playlist;->getTitle()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v4, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v8

    const-string v9, "\n"

    invoke-virtual {v8, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 74
    add-int/lit8 v5, v5, 0x1

    goto :goto_3

    .line 77
    .end local v3    # "playlist":Lorg/videolan/medialibrary/media/Playlist;
    :cond_4
    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    return-object v5
.end method
