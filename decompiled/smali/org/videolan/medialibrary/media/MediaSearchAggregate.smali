.class public Lorg/videolan/medialibrary/media/MediaSearchAggregate;
.super Ljava/lang/Object;
.source "MediaSearchAggregate.java"


# instance fields
.field private final episodes:[Lorg/videolan/medialibrary/media/MediaWrapper;

.field private final movies:[Lorg/videolan/medialibrary/media/MediaWrapper;

.field private final others:[Lorg/videolan/medialibrary/media/MediaWrapper;

.field private final tracks:[Lorg/videolan/medialibrary/media/MediaWrapper;


# direct methods
.method public constructor <init>([Lorg/videolan/medialibrary/media/MediaWrapper;[Lorg/videolan/medialibrary/media/MediaWrapper;[Lorg/videolan/medialibrary/media/MediaWrapper;[Lorg/videolan/medialibrary/media/MediaWrapper;)V
    .locals 0
    .param p1, "episodes"    # [Lorg/videolan/medialibrary/media/MediaWrapper;
    .param p2, "movies"    # [Lorg/videolan/medialibrary/media/MediaWrapper;
    .param p3, "others"    # [Lorg/videolan/medialibrary/media/MediaWrapper;
    .param p4, "tracks"    # [Lorg/videolan/medialibrary/media/MediaWrapper;

    .prologue
    .line 9
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 10
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->episodes:[Lorg/videolan/medialibrary/media/MediaWrapper;

    .line 11
    iput-object p2, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->movies:[Lorg/videolan/medialibrary/media/MediaWrapper;

    .line 12
    iput-object p3, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->others:[Lorg/videolan/medialibrary/media/MediaWrapper;

    .line 13
    iput-object p4, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->tracks:[Lorg/videolan/medialibrary/media/MediaWrapper;

    .line 14
    return-void
.end method


# virtual methods
.method public getEpisodes()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1

    .prologue
    .line 17
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->episodes:[Lorg/videolan/medialibrary/media/MediaWrapper;

    return-object v0
.end method

.method public getMovies()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1

    .prologue
    .line 21
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->movies:[Lorg/videolan/medialibrary/media/MediaWrapper;

    return-object v0
.end method

.method public getOthers()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1

    .prologue
    .line 25
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->others:[Lorg/videolan/medialibrary/media/MediaWrapper;

    return-object v0
.end method

.method public getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1

    .prologue
    .line 29
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->tracks:[Lorg/videolan/medialibrary/media/MediaWrapper;

    return-object v0
.end method

.method public isEmpty()Z
    .locals 1

    .prologue
    .line 33
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->episodes:[Lorg/videolan/medialibrary/media/MediaWrapper;

    invoke-static {v0}, Lorg/videolan/medialibrary/Tools;->isArrayEmpty([Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_0

    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->movies:[Lorg/videolan/medialibrary/media/MediaWrapper;

    invoke-static {v0}, Lorg/videolan/medialibrary/Tools;->isArrayEmpty([Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_0

    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->others:[Lorg/videolan/medialibrary/media/MediaWrapper;

    invoke-static {v0}, Lorg/videolan/medialibrary/Tools;->isArrayEmpty([Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_0

    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->tracks:[Lorg/videolan/medialibrary/media/MediaWrapper;

    invoke-static {v0}, Lorg/videolan/medialibrary/Tools;->isArrayEmpty([Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public toString()Ljava/lang/String;
    .locals 11

    .prologue
    const/4 v5, 0x0

    .line 38
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    .line 39
    .local v3, "sb":Ljava/lang/StringBuilder;
    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->episodes:[Lorg/videolan/medialibrary/media/MediaWrapper;

    if-eqz v6, :cond_0

    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->episodes:[Lorg/videolan/medialibrary/media/MediaWrapper;

    array-length v6, v6

    if-lez v6, :cond_0

    .line 40
    const-string v6, "Episodes:\n"

    invoke-virtual {v3, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 41
    iget-object v7, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->episodes:[Lorg/videolan/medialibrary/media/MediaWrapper;

    array-length v8, v7

    move v6, v5

    :goto_0
    if-ge v6, v8, :cond_0

    aget-object v0, v7, v6

    .line 42
    .local v0, "episode":Lorg/videolan/medialibrary/media/MediaWrapper;
    invoke-virtual {v0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTitle()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v3, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, "\n"

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 41
    add-int/lit8 v6, v6, 0x1

    goto :goto_0

    .line 44
    .end local v0    # "episode":Lorg/videolan/medialibrary/media/MediaWrapper;
    :cond_0
    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->movies:[Lorg/videolan/medialibrary/media/MediaWrapper;

    if-eqz v6, :cond_1

    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->movies:[Lorg/videolan/medialibrary/media/MediaWrapper;

    array-length v6, v6

    if-lez v6, :cond_1

    .line 45
    const-string v6, "Movies:\n"

    invoke-virtual {v3, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 46
    iget-object v7, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->movies:[Lorg/videolan/medialibrary/media/MediaWrapper;

    array-length v8, v7

    move v6, v5

    :goto_1
    if-ge v6, v8, :cond_1

    aget-object v1, v7, v6

    .line 47
    .local v1, "movie":Lorg/videolan/medialibrary/media/MediaWrapper;
    invoke-virtual {v1}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTitle()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v3, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, "\n"

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 46
    add-int/lit8 v6, v6, 0x1

    goto :goto_1

    .line 49
    .end local v1    # "movie":Lorg/videolan/medialibrary/media/MediaWrapper;
    :cond_1
    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->tracks:[Lorg/videolan/medialibrary/media/MediaWrapper;

    if-eqz v6, :cond_2

    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->tracks:[Lorg/videolan/medialibrary/media/MediaWrapper;

    array-length v6, v6

    if-lez v6, :cond_2

    .line 50
    const-string v6, "Tracks:\n"

    invoke-virtual {v3, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 51
    iget-object v7, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->tracks:[Lorg/videolan/medialibrary/media/MediaWrapper;

    array-length v8, v7

    move v6, v5

    :goto_2
    if-ge v6, v8, :cond_2

    aget-object v4, v7, v6

    .line 52
    .local v4, "track":Lorg/videolan/medialibrary/media/MediaWrapper;
    invoke-virtual {v4}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTitle()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v3, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, "\n"

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 51
    add-int/lit8 v6, v6, 0x1

    goto :goto_2

    .line 54
    .end local v4    # "track":Lorg/videolan/medialibrary/media/MediaWrapper;
    :cond_2
    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->others:[Lorg/videolan/medialibrary/media/MediaWrapper;

    if-eqz v6, :cond_3

    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->others:[Lorg/videolan/medialibrary/media/MediaWrapper;

    array-length v6, v6

    if-lez v6, :cond_3

    .line 55
    const-string v6, "Others:\n"

    invoke-virtual {v3, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 56
    iget-object v6, p0, Lorg/videolan/medialibrary/media/MediaSearchAggregate;->others:[Lorg/videolan/medialibrary/media/MediaWrapper;

    array-length v7, v6

    :goto_3
    if-ge v5, v7, :cond_3

    aget-object v2, v6, v5

    .line 57
    .local v2, "other":Lorg/videolan/medialibrary/media/MediaWrapper;
    invoke-virtual {v2}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTitle()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v3, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v8

    const-string v9, "\n"

    invoke-virtual {v8, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 56
    add-int/lit8 v5, v5, 0x1

    goto :goto_3

    .line 59
    .end local v2    # "other":Lorg/videolan/medialibrary/media/MediaWrapper;
    :cond_3
    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    return-object v5
.end method
