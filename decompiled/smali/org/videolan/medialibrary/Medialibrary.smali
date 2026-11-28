.class public Lorg/videolan/medialibrary/Medialibrary;
.super Ljava/lang/Object;
.source "Medialibrary.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;,
        Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;,
        Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;,
        Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;
    }
.end annotation


# static fields
.field public static final ACTION_IDLE:Ljava/lang/String; = "action_idle"

.field public static final EMPTY_COLLECTION:[Lorg/videolan/medialibrary/media/MediaWrapper;

.field public static final FLAG_MEDIA_ADDED_AUDIO:I = 0x8

.field public static final FLAG_MEDIA_ADDED_AUDIO_EMPTY:I = 0x10

.field public static final FLAG_MEDIA_ADDED_VIDEO:I = 0x20

.field public static final FLAG_MEDIA_UPDATED_AUDIO:I = 0x1

.field public static final FLAG_MEDIA_UPDATED_AUDIO_EMPTY:I = 0x2

.field public static final FLAG_MEDIA_UPDATED_VIDEO:I = 0x4

.field public static final ML_INIT_ALREADY_INITIALIZED:I = 0x1

.field public static final ML_INIT_DB_RESET:I = 0x3

.field public static final ML_INIT_FAILED:I = 0x2

.field public static final ML_INIT_SUCCESS:I = 0x0

.field public static final STATE_IDLE:Ljava/lang/String; = "state_idle"

.field private static final TAG:Ljava/lang/String; = "VLC/JMedialibrary"

.field public static final THUMBS_FOLDER_NAME:Ljava/lang/String; = "/thumbs"

.field public static final VLC_MEDIA_DB_NAME:Ljava/lang/String; = "/vlc_media.db"

.field private static final instance:Lorg/videolan/medialibrary/Medialibrary;

.field private static sContext:Landroid/content/Context;


# instance fields
.field private final devicesDiscoveryCbList:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List",
            "<",
            "Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;",
            ">;"
        }
    .end annotation
.end field

.field private final entryPointsEventsCbList:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List",
            "<",
            "Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;",
            ">;"
        }
    .end annotation
.end field

.field private mAlbumsAddedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;

.field private mAlbumsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;

.field private mArtistsAddedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;

.field private mArtistsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;

.field private mInstanceID:J

.field private volatile mIsInitiated:Z

.field private volatile mIsWorking:Z

.field private mediaAddedCb:Lorg/videolan/medialibrary/interfaces/MediaAddedCb;

.field private mediaUpdatedCb:Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 57
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/MediaWrapper;

    sput-object v0, Lorg/videolan/medialibrary/Medialibrary;->EMPTY_COLLECTION:[Lorg/videolan/medialibrary/media/MediaWrapper;

    .line 76
    new-instance v0, Lorg/videolan/medialibrary/Medialibrary;

    invoke-direct {v0}, Lorg/videolan/medialibrary/Medialibrary;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/Medialibrary;->instance:Lorg/videolan/medialibrary/Medialibrary;

    return-void
.end method

.method public constructor <init>()V
    .locals 2

    .prologue
    const/4 v1, 0x0

    const/4 v0, 0x0

    .line 38
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 63
    iput-boolean v1, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    .line 64
    iput-boolean v1, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsWorking:Z

    .line 66
    iput-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mediaUpdatedCb:Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;

    .line 67
    iput-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mediaAddedCb:Lorg/videolan/medialibrary/interfaces/MediaAddedCb;

    .line 68
    iput-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mArtistsAddedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;

    .line 69
    iput-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mArtistsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;

    .line 70
    iput-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mAlbumsAddedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;

    .line 71
    iput-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mAlbumsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;

    .line 72
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    iput-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    .line 73
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    iput-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    return-void
.end method

.method private canReadStorage(Landroid/content/Context;)Z
    .locals 2
    .param p1, "context"    # Landroid/content/Context;

    .prologue
    .line 668
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x17

    if-lt v0, v1, :cond_0

    const-string v0, "android.permission.READ_EXTERNAL_STORAGE"

    invoke-static {p1, v0}, Landroid/support/v4/content/ContextCompat;->checkSelfPermission(Landroid/content/Context;Ljava/lang/String;)I

    move-result v0

    if-nez v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public static getBlackList()[Ljava/lang/String;
    .locals 3

    .prologue
    .line 581
    const/16 v0, 0xf

    new-array v0, v0, [Ljava/lang/String;

    const/4 v1, 0x0

    const-string v2, "/Android/data/"

    aput-object v2, v0, v1

    const/4 v1, 0x1

    const-string v2, "/Android/media/"

    aput-object v2, v0, v1

    const/4 v1, 0x2

    const-string v2, "/Alarms/"

    aput-object v2, v0, v1

    const/4 v1, 0x3

    const-string v2, "/Ringtones/"

    aput-object v2, v0, v1

    const/4 v1, 0x4

    const-string v2, "/Notifications/"

    aput-object v2, v0, v1

    const/4 v1, 0x5

    const-string v2, "/alarms/"

    aput-object v2, v0, v1

    const/4 v1, 0x6

    const-string v2, "/ringtones/"

    aput-object v2, v0, v1

    const/4 v1, 0x7

    const-string v2, "/notifications/"

    aput-object v2, v0, v1

    const/16 v1, 0x8

    const-string v2, "/audio/Alarms/"

    aput-object v2, v0, v1

    const/16 v1, 0x9

    const-string v2, "/audio/Ringtones/"

    aput-object v2, v0, v1

    const/16 v1, 0xa

    const-string v2, "/audio/Notifications/"

    aput-object v2, v0, v1

    const/16 v1, 0xb

    const-string v2, "/audio/alarms/"

    aput-object v2, v0, v1

    const/16 v1, 0xc

    const-string v2, "/audio/ringtones/"

    aput-object v2, v0, v1

    const/16 v1, 0xd

    const-string v2, "/audio/notifications/"

    aput-object v2, v0, v1

    const/16 v1, 0xe

    const-string v2, "/WhatsApp/Media/WhatsApp Animated Gifs/"

    aput-object v2, v0, v1

    return-object v0
.end method

.method public static getContext()Landroid/content/Context;
    .locals 1

    .prologue
    .line 79
    sget-object v0, Lorg/videolan/medialibrary/Medialibrary;->sContext:Landroid/content/Context;

    return-object v0
.end method

.method public static getDefaultFolders()[Ljava/io/File;
    .locals 3

    .prologue
    .line 601
    const/4 v0, 0x5

    new-array v0, v0, [Ljava/io/File;

    const/4 v1, 0x0

    sget-object v2, Landroid/os/Environment;->DIRECTORY_DOWNLOADS:Ljava/lang/String;

    .line 602
    invoke-static {v2}, Landroid/os/Environment;->getExternalStoragePublicDirectory(Ljava/lang/String;)Ljava/io/File;

    move-result-object v2

    aput-object v2, v0, v1

    const/4 v1, 0x1

    sget-object v2, Landroid/os/Environment;->DIRECTORY_MOVIES:Ljava/lang/String;

    .line 603
    invoke-static {v2}, Landroid/os/Environment;->getExternalStoragePublicDirectory(Ljava/lang/String;)Ljava/io/File;

    move-result-object v2

    aput-object v2, v0, v1

    const/4 v1, 0x2

    sget-object v2, Landroid/os/Environment;->DIRECTORY_MUSIC:Ljava/lang/String;

    .line 604
    invoke-static {v2}, Landroid/os/Environment;->getExternalStoragePublicDirectory(Ljava/lang/String;)Ljava/io/File;

    move-result-object v2

    aput-object v2, v0, v1

    const/4 v1, 0x3

    sget-object v2, Landroid/os/Environment;->DIRECTORY_PODCASTS:Ljava/lang/String;

    .line 605
    invoke-static {v2}, Landroid/os/Environment;->getExternalStoragePublicDirectory(Ljava/lang/String;)Ljava/io/File;

    move-result-object v2

    aput-object v2, v0, v1

    const/4 v1, 0x4

    sget-object v2, Landroid/os/Environment;->DIRECTORY_DCIM:Ljava/lang/String;

    .line 606
    invoke-static {v2}, Landroid/os/Environment;->getExternalStoragePublicDirectory(Ljava/lang/String;)Ljava/io/File;

    move-result-object v2

    aput-object v2, v0, v1

    .line 601
    return-object v0
.end method

.method public static getInstance()Lorg/videolan/medialibrary/Medialibrary;
    .locals 1

    .prologue
    .line 151
    sget-object v0, Lorg/videolan/medialibrary/Medialibrary;->instance:Lorg/videolan/medialibrary/Medialibrary;

    return-object v0
.end method

.method private getWeakReference()Ljava/lang/Object;
    .locals 1

    .prologue
    .line 613
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p0}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    return-object v0
.end method

.method private native nativeAddDevice(Ljava/lang/String;Ljava/lang/String;Z)Z
.end method

.method private native nativeAddMedia(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativeAddToHistory(Ljava/lang/String;Ljava/lang/String;)Z
.end method

.method private native nativeBanFolder(Ljava/lang/String;)V
.end method

.method private native nativeClearHistory()Z
.end method

.method private native nativeDevices()[Ljava/lang/String;
.end method

.method private native nativeDiscover(Ljava/lang/String;)V
.end method

.method private native nativeEntryPoints()[Ljava/lang/String;
.end method

.method private native nativeForceParserRetry()V
.end method

.method private native nativeForceRescan()V
.end method

.method private native nativeGetAlbum(J)Lorg/videolan/medialibrary/media/Album;
.end method

.method private native nativeGetAlbums()[Lorg/videolan/medialibrary/media/Album;
.end method

.method private native nativeGetArtist(J)Lorg/videolan/medialibrary/media/Artist;
.end method

.method private native nativeGetArtists(Z)[Lorg/videolan/medialibrary/media/Artist;
.end method

.method private native nativeGetAudio()[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativeGetAudioCount()I
.end method

.method private native nativeGetGenre(J)Lorg/videolan/medialibrary/media/Genre;
.end method

.method private native nativeGetGenres()[Lorg/videolan/medialibrary/media/Genre;
.end method

.method private native nativeGetMedia(J)Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativeGetMediaFromMrl(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativeGetPlaylist(J)Lorg/videolan/medialibrary/media/Playlist;
.end method

.method private native nativeGetPlaylists()[Lorg/videolan/medialibrary/media/Playlist;
.end method

.method private native nativeGetRecentAudio()[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativeGetRecentVideos()[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativeGetVideoCount()I
.end method

.method private native nativeGetVideos()[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativeIncreasePlayCount(J)Z
.end method

.method private native nativeInit(Ljava/lang/String;Ljava/lang/String;)I
.end method

.method private native nativeLastMediaPlayed()[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method private native nativeLastStreamsPlayed()[Lorg/videolan/medialibrary/media/HistoryItem;
.end method

.method private native nativePauseBackgroundOperations()V
.end method

.method private native nativePlaylistCreate(Ljava/lang/String;)Lorg/videolan/medialibrary/media/Playlist;
.end method

.method private native nativeRelease()V
.end method

.method private native nativeReload()V
.end method

.method private native nativeReload(Ljava/lang/String;)V
.end method

.method private native nativeRemoveDevice(Ljava/lang/String;)Z
.end method

.method private native nativeRemoveEntryPoint(Ljava/lang/String;)V
.end method

.method private native nativeResumeBackgroundOperations()V
.end method

.method private native nativeSearch(Ljava/lang/String;)Lorg/videolan/medialibrary/media/SearchAggregate;
.end method

.method private native nativeSearchAlbum(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Album;
.end method

.method private native nativeSearchArtist(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Artist;
.end method

.method private native nativeSearchGenre(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Genre;
.end method

.method private native nativeSearchMedia(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaSearchAggregate;
.end method

.method private native nativeSearchPlaylist(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Playlist;
.end method

.method private native nativeSetMediaAddedCbFlag(I)V
.end method

.method private native nativeSetMediaUpdatedCbFlag(I)V
.end method

.method private native nativeStart()V
.end method

.method private native nativeUnbanFolder(Ljava/lang/String;)V
.end method


# virtual methods
.method public addDevice(Ljava/lang/String;Ljava/lang/String;Z)Z
    .locals 2
    .param p1, "uuid"    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2, "path"    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3, "removable"    # Z

    .prologue
    .line 116
    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-static {p2}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-direct {p0, v0, v1, p3}, Lorg/videolan/medialibrary/Medialibrary;->nativeAddDevice(Ljava/lang/String;Ljava/lang/String;Z)Z

    move-result v0

    return v0
.end method

.method public addDeviceDiscoveryCb(Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;)V
    .locals 2
    .param p1, "cb"    # Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;

    .prologue
    .line 549
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    monitor-enter v1

    .line 550
    :try_start_0
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->contains(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_0

    .line 551
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 552
    :cond_0
    monitor-exit v1

    .line 553
    return-void

    .line 552
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public addEntryPointsEventsCb(Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;)V
    .locals 2
    .param p1, "cb"    # Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;

    .prologue
    .line 562
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    monitor-enter v1

    .line 563
    :try_start_0
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->contains(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_0

    .line 564
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 565
    :cond_0
    monitor-exit v1

    .line 566
    return-void

    .line 565
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public addMedia(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 2
    .param p1, "mrl"    # Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .prologue
    .line 288
    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 289
    .local v0, "vlcMrl":Ljava/lang/String;
    iget-boolean v1, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v1, :cond_0

    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-nez v1, :cond_0

    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeAddMedia(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public addToHistory(Ljava/lang/String;Ljava/lang/String;)Z
    .locals 2
    .param p1, "mrl"    # Ljava/lang/String;
    .param p2, "title"    # Ljava/lang/String;

    .prologue
    .line 266
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-static {p2}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-direct {p0, v0, v1}, Lorg/videolan/medialibrary/Medialibrary;->nativeAddToHistory(Ljava/lang/String;Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public banFolder(Ljava/lang/String;)V
    .locals 1
    .param p1, "path"    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 102
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    new-instance v0, Ljava/io/File;

    invoke-direct {v0, p1}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0}, Ljava/io/File;->exists()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 103
    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeBanFolder(Ljava/lang/String;)V

    .line 104
    :cond_0
    return-void
.end method

.method public clearHistory()Z
    .locals 1

    .prologue
    .line 262
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeClearHistory()Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public createPlaylist(Ljava/lang/String;)Lorg/videolan/medialibrary/media/Playlist;
    .locals 1
    .param p1, "name"    # Ljava/lang/String;

    .prologue
    .line 220
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/Medialibrary;->nativePlaylistCreate(Ljava/lang/String;)Lorg/videolan/medialibrary/media/Playlist;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public discover(Ljava/lang/String;)V
    .locals 1
    .param p1, "path"    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 120
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeDiscover(Ljava/lang/String;)V

    .line 121
    :cond_0
    return-void
.end method

.method protected finalize()V
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Throwable;
        }
    .end annotation

    .prologue
    .line 145
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    .line 146
    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeRelease()V

    .line 147
    :cond_0
    invoke-super {p0}, Ljava/lang/Object;->finalize()V

    .line 148
    return-void
.end method

.method public findMedia(Lorg/videolan/medialibrary/media/MediaWrapper;)Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 6
    .param p1, "mw"    # Lorg/videolan/medialibrary/media/MediaWrapper;

    .prologue
    .line 310
    iget-boolean v2, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v2, :cond_1

    if-eqz p1, :cond_1

    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/MediaWrapper;->getId()J

    move-result-wide v2

    const-wide/16 v4, 0x0

    cmp-long v2, v2, v4

    if-nez v2, :cond_1

    .line 311
    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/MediaWrapper;->getUri()Landroid/net/Uri;

    move-result-object v1

    .line 312
    .local v1, "uri":Landroid/net/Uri;
    invoke-virtual {p0, v1}, Lorg/videolan/medialibrary/Medialibrary;->getMedia(Landroid/net/Uri;)Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v0

    .line 313
    .local v0, "libraryMedia":Lorg/videolan/medialibrary/media/MediaWrapper;
    if-nez v0, :cond_0

    const-string v2, "file"

    invoke-virtual {v1}, Landroid/net/Uri;->getScheme()Ljava/lang/String;

    move-result-object v3

    invoke-static {v2, v3}, Landroid/text/TextUtils;->equals(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Z

    move-result v2

    if-eqz v2, :cond_0

    .line 314
    invoke-virtual {v1}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v2

    if-eqz v2, :cond_0

    invoke-virtual {v1}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v2

    const-string v3, "/sdcard"

    invoke-virtual {v2, v3}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v2

    if-eqz v2, :cond_0

    .line 315
    invoke-static {v1}, Lorg/videolan/medialibrary/Tools;->convertLocalUri(Landroid/net/Uri;)Landroid/net/Uri;

    move-result-object v1

    .line 316
    invoke-virtual {p0, v1}, Lorg/videolan/medialibrary/Medialibrary;->getMedia(Landroid/net/Uri;)Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v0

    .line 318
    :cond_0
    if-eqz v0, :cond_1

    .line 321
    .end local v0    # "libraryMedia":Lorg/videolan/medialibrary/media/MediaWrapper;
    .end local v1    # "uri":Landroid/net/Uri;
    :goto_0
    return-object v0

    :cond_1
    move-object v0, p1

    goto :goto_0
.end method

.method public forceParserRetry()V
    .locals 1

    .prologue
    .line 244
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeForceParserRetry()V

    .line 245
    :cond_0
    return-void
.end method

.method public forceRescan()V
    .locals 1

    .prologue
    .line 248
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeForceRescan()V

    .line 249
    :cond_0
    return-void
.end method

.method public getAlbum(J)Lorg/videolan/medialibrary/media/Album;
    .locals 1
    .param p1, "albumId"    # J
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 189
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0, p1, p2}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetAlbum(J)Lorg/videolan/medialibrary/media/Album;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getAlbums()[Lorg/videolan/medialibrary/media/Album;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 184
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetAlbums()[Lorg/videolan/medialibrary/media/Album;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/Album;

    goto :goto_0
.end method

.method public getArtist(J)Lorg/videolan/medialibrary/media/Artist;
    .locals 1
    .param p1, "artistId"    # J

    .prologue
    .line 198
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0, p1, p2}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetArtist(J)Lorg/videolan/medialibrary/media/Artist;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getArtists(Z)[Lorg/videolan/medialibrary/media/Artist;
    .locals 1
    .param p1, "all"    # Z
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 194
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetArtists(Z)[Lorg/videolan/medialibrary/media/Artist;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/Artist;

    goto :goto_0
.end method

.method public getAudio()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 166
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetAudio()[Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/MediaWrapper;

    goto :goto_0
.end method

.method public getAudioCount()I
    .locals 1

    .prologue
    .line 179
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetAudioCount()I

    move-result v0

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getDevices()[Ljava/lang/String;
    .locals 1

    .prologue
    .line 112
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeDevices()[Ljava/lang/String;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Ljava/lang/String;

    goto :goto_0
.end method

.method public getFoldersList()[Ljava/lang/String;
    .locals 1

    .prologue
    .line 134
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 135
    const/4 v0, 0x0

    new-array v0, v0, [Ljava/lang/String;

    .line 136
    :goto_0
    return-object v0

    :cond_0
    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeEntryPoints()[Ljava/lang/String;

    move-result-object v0

    goto :goto_0
.end method

.method public getGenre(J)Lorg/videolan/medialibrary/media/Genre;
    .locals 1
    .param p1, "genreId"    # J

    .prologue
    .line 207
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0, p1, p2}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetGenre(J)Lorg/videolan/medialibrary/media/Genre;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getGenres()[Lorg/videolan/medialibrary/media/Genre;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 203
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetGenres()[Lorg/videolan/medialibrary/media/Genre;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/Genre;

    goto :goto_0
.end method

.method public getId()J
    .locals 2

    .prologue
    .line 293
    iget-wide v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mInstanceID:J

    return-wide v0
.end method

.method public getMedia(J)Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1
    .param p1, "id"    # J
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .prologue
    .line 271
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0, p1, p2}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetMedia(J)Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getMedia(Landroid/net/Uri;)Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 2
    .param p1, "uri"    # Landroid/net/Uri;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .prologue
    .line 276
    invoke-virtual {p1}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 277
    .local v0, "vlcMrl":Ljava/lang/String;
    iget-boolean v1, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v1, :cond_0

    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-nez v1, :cond_0

    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetMediaFromMrl(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public getMedia(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 2
    .param p1, "mrl"    # Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .prologue
    .line 282
    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 283
    .local v0, "vlcMrl":Ljava/lang/String;
    iget-boolean v1, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v1, :cond_0

    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-nez v1, :cond_0

    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetMediaFromMrl(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v1

    :goto_0
    return-object v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public getPlaylist(J)Lorg/videolan/medialibrary/media/Playlist;
    .locals 1
    .param p1, "playlistId"    # J

    .prologue
    .line 216
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0, p1, p2}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetPlaylist(J)Lorg/videolan/medialibrary/media/Playlist;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getPlaylists()[Lorg/videolan/medialibrary/media/Playlist;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 212
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetPlaylists()[Lorg/videolan/medialibrary/media/Playlist;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/Playlist;

    goto :goto_0
.end method

.method public getRecentAudio()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 171
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetRecentAudio()[Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/MediaWrapper;

    goto :goto_0
.end method

.method public getRecentVideos()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 161
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetRecentVideos()[Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/MediaWrapper;

    goto :goto_0
.end method

.method public getVideoCount()I
    .locals 1

    .prologue
    .line 175
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetVideoCount()I

    move-result v0

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getVideos()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 156
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeGetVideos()[Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/MediaWrapper;

    goto :goto_0
.end method

.method public increasePlayCount(J)Z
    .locals 3
    .param p1, "mediaId"    # J

    .prologue
    .line 305
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    const-wide/16 v0, 0x0

    cmp-long v0, p1, v0

    if-lez v0, :cond_0

    invoke-direct {p0, p1, p2}, Lorg/videolan/medialibrary/Medialibrary;->nativeIncreasePlayCount(J)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public init(Landroid/content/Context;)I
    .locals 8
    .param p1, "context"    # Landroid/content/Context;

    .prologue
    const/4 v3, 0x0

    const/4 v4, 0x2

    .line 83
    if-nez p1, :cond_0

    move v2, v4

    .line 94
    :goto_0
    return v2

    .line 85
    :cond_0
    sput-object p1, Lorg/videolan/medialibrary/Medialibrary;->sContext:Landroid/content/Context;

    .line 86
    const/4 v5, 0x0

    invoke-virtual {p1, v5}, Landroid/content/Context;->getExternalFilesDir(Ljava/lang/String;)Ljava/io/File;

    move-result-object v1

    .line 87
    .local v1, "extFilesDir":Ljava/io/File;
    const-string v5, "db"

    invoke-virtual {p1, v5, v3}, Landroid/content/Context;->getDir(Ljava/lang/String;I)Ljava/io/File;

    move-result-object v0

    .line 88
    .local v0, "dbDirectory":Ljava/io/File;
    if-eqz v1, :cond_1

    invoke-virtual {v1}, Ljava/io/File;->exists()Z

    move-result v5

    if-eqz v5, :cond_1

    if-eqz v0, :cond_1

    .line 89
    invoke-virtual {v0}, Ljava/io/File;->canWrite()Z

    move-result v5

    if-nez v5, :cond_2

    :cond_1
    move v2, v4

    .line 90
    goto :goto_0

    .line 91
    :cond_2
    invoke-static {}, Lorg/videolan/libvlc/LibVLC;->loadLibraries()V

    .line 92
    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v5, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v5

    const-string v6, "/vlc_media.db"

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v6, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v6

    const-string v7, "/thumbs"

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v6

    invoke-direct {p0, v5, v6}, Lorg/videolan/medialibrary/Medialibrary;->nativeInit(Ljava/lang/String;Ljava/lang/String;)I

    move-result v2

    .line 93
    .local v2, "initCode":I
    if-eq v2, v4, :cond_3

    const/4 v3, 0x1

    :cond_3
    iput-boolean v3, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    goto :goto_0
.end method

.method public isInitiated()Z
    .locals 1

    .prologue
    .line 301
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    return v0
.end method

.method public isWorking()Z
    .locals 1

    .prologue
    .line 297
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsWorking:Z

    return v0
.end method

.method public lastMediaPlayed()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 253
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeLastMediaPlayed()[Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    sget-object v0, Lorg/videolan/medialibrary/Medialibrary;->EMPTY_COLLECTION:[Lorg/videolan/medialibrary/media/MediaWrapper;

    goto :goto_0
.end method

.method public lastStreamsPlayed()[Lorg/videolan/medialibrary/media/HistoryItem;
    .locals 1
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .prologue
    .line 258
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeLastStreamsPlayed()[Lorg/videolan/medialibrary/media/HistoryItem;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    new-array v0, v0, [Lorg/videolan/medialibrary/media/HistoryItem;

    goto :goto_0
.end method

.method public onAlbumsAdded()V
    .locals 1

    .prologue
    .line 356
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mAlbumsAddedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;

    if-eqz v0, :cond_0

    .line 357
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mAlbumsAddedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;

    invoke-interface {v0}, Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;->onAlbumsAdded()V

    .line 358
    :cond_0
    return-void
.end method

.method public onAlbumsDeleted([J)V
    .locals 7
    .param p1, "ids"    # [J

    .prologue
    .line 374
    array-length v3, p1

    const/4 v2, 0x0

    :goto_0
    if-ge v2, v3, :cond_0

    aget-wide v0, p1, v2

    .line 375
    .local v0, "id":J
    const-string v4, "VLC/JMedialibrary"

    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    const-string v6, "onAlbumsDeleted: "

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5, v0, v1}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-static {v4, v5}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 374
    add-int/lit8 v2, v2, 0x1

    goto :goto_0

    .line 376
    .end local v0    # "id":J
    :cond_0
    return-void
.end method

.method public onAlbumsModified()V
    .locals 1

    .prologue
    .line 362
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mAlbumsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;

    if-eqz v0, :cond_0

    .line 363
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mAlbumsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;

    invoke-interface {v0}, Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;->onAlbumsModified()V

    .line 364
    :cond_0
    return-void
.end method

.method public onArtistsAdded()V
    .locals 1

    .prologue
    .line 344
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mArtistsAddedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;

    if-eqz v0, :cond_0

    .line 345
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mArtistsAddedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;

    invoke-interface {v0}, Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;->onArtistsAdded()V

    .line 346
    :cond_0
    return-void
.end method

.method public onArtistsDeleted([J)V
    .locals 7
    .param p1, "ids"    # [J

    .prologue
    .line 368
    array-length v3, p1

    const/4 v2, 0x0

    :goto_0
    if-ge v2, v3, :cond_0

    aget-wide v0, p1, v2

    .line 369
    .local v0, "id":J
    const-string v4, "VLC/JMedialibrary"

    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    const-string v6, "onArtistsDeleted: "

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5, v0, v1}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-static {v4, v5}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 368
    add-int/lit8 v2, v2, 0x1

    goto :goto_0

    .line 370
    .end local v0    # "id":J
    :cond_0
    return-void
.end method

.method public onArtistsModified()V
    .locals 1

    .prologue
    .line 350
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mArtistsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;

    if-eqz v0, :cond_0

    .line 351
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mArtistsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;

    invoke-interface {v0}, Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;->onArtistsModified()V

    .line 352
    :cond_0
    return-void
.end method

.method public onBackgroundTasksIdleChanged(Z)V
    .locals 3
    .param p1, "isIdle"    # Z

    .prologue
    .line 427
    if-nez p1, :cond_0

    const/4 v0, 0x1

    :goto_0
    iput-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsWorking:Z

    .line 428
    sget-object v0, Lorg/videolan/medialibrary/Medialibrary;->sContext:Landroid/content/Context;

    invoke-static {v0}, Landroid/support/v4/content/LocalBroadcastManager;->getInstance(Landroid/content/Context;)Landroid/support/v4/content/LocalBroadcastManager;

    move-result-object v0

    new-instance v1, Landroid/content/Intent;

    const-string v2, "action_idle"

    invoke-direct {v1, v2}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    const-string v2, "state_idle"

    invoke-virtual {v1, v2, p1}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Z)Landroid/content/Intent;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/support/v4/content/LocalBroadcastManager;->sendBroadcast(Landroid/content/Intent;)Z

    .line 429
    return-void

    .line 427
    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public onDiscoveryCompleted(Ljava/lang/String;)V
    .locals 4
    .param p1, "entryPoint"    # Ljava/lang/String;

    .prologue
    .line 405
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    monitor-enter v2

    .line 406
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 407
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;

    .line 408
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;->onDiscoveryCompleted(Ljava/lang/String;)V

    goto :goto_0

    .line 409
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 410
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    monitor-enter v2

    .line 411
    :try_start_2
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_1

    .line 412
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_1
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_1

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;

    .line 413
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;->onDiscoveryCompleted(Ljava/lang/String;)V

    goto :goto_1

    .line 414
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    :catchall_1
    move-exception v1

    monitor-exit v2
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v1

    :cond_1
    :try_start_3
    monitor-exit v2
    :try_end_3
    .catchall {:try_start_3 .. :try_end_3} :catchall_1

    .line 415
    return-void
.end method

.method public onDiscoveryProgress(Ljava/lang/String;)V
    .locals 4
    .param p1, "entryPoint"    # Ljava/lang/String;

    .prologue
    .line 392
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    monitor-enter v2

    .line 393
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 394
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;

    .line 395
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;->onDiscoveryProgress(Ljava/lang/String;)V

    goto :goto_0

    .line 396
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 397
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    monitor-enter v2

    .line 398
    :try_start_2
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_1

    .line 399
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_1
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_1

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;

    .line 400
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;->onDiscoveryProgress(Ljava/lang/String;)V

    goto :goto_1

    .line 401
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    :catchall_1
    move-exception v1

    monitor-exit v2
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v1

    :cond_1
    :try_start_3
    monitor-exit v2
    :try_end_3
    .catchall {:try_start_3 .. :try_end_3} :catchall_1

    .line 402
    return-void
.end method

.method public onDiscoveryStarted(Ljava/lang/String;)V
    .locals 4
    .param p1, "entryPoint"    # Ljava/lang/String;

    .prologue
    .line 379
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    monitor-enter v2

    .line 380
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 381
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;

    .line 382
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;->onDiscoveryStarted(Ljava/lang/String;)V

    goto :goto_0

    .line 383
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 384
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    monitor-enter v2

    .line 385
    :try_start_2
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_1

    .line 386
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_1
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_1

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;

    .line 387
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;->onDiscoveryStarted(Ljava/lang/String;)V

    goto :goto_1

    .line 388
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    :catchall_1
    move-exception v1

    monitor-exit v2
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v1

    :cond_1
    :try_start_3
    monitor-exit v2
    :try_end_3
    .catchall {:try_start_3 .. :try_end_3} :catchall_1

    .line 389
    return-void
.end method

.method onEntryPointBanned(Ljava/lang/String;Z)V
    .locals 4
    .param p1, "entryPoint"    # Ljava/lang/String;
    .param p2, "success"    # Z

    .prologue
    .line 451
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    monitor-enter v2

    .line 452
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 453
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;

    .line 454
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    invoke-interface {v0, p1, p2}, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;->onEntryPointBanned(Ljava/lang/String;Z)V

    goto :goto_0

    .line 455
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 456
    return-void
.end method

.method onEntryPointRemoved(Ljava/lang/String;Z)V
    .locals 4
    .param p1, "entryPoint"    # Ljava/lang/String;
    .param p2, "success"    # Z

    .prologue
    .line 469
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    monitor-enter v2

    .line 470
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 471
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;

    .line 472
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    invoke-interface {v0, p1, p2}, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;->onEntryPointRemoved(Ljava/lang/String;Z)V

    goto :goto_0

    .line 473
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 474
    return-void
.end method

.method onEntryPointUnbanned(Ljava/lang/String;Z)V
    .locals 4
    .param p1, "entryPoint"    # Ljava/lang/String;
    .param p2, "success"    # Z

    .prologue
    .line 460
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    monitor-enter v2

    .line 461
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 462
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;

    .line 463
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    invoke-interface {v0, p1, p2}, Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;->onEntryPointUnbanned(Ljava/lang/String;Z)V

    goto :goto_0

    .line 464
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 465
    return-void
.end method

.method public onMediaAdded([Lorg/videolan/medialibrary/media/MediaWrapper;)V
    .locals 1
    .param p1, "mediaList"    # [Lorg/videolan/medialibrary/media/MediaWrapper;

    .prologue
    .line 326
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mediaAddedCb:Lorg/videolan/medialibrary/interfaces/MediaAddedCb;

    if-eqz v0, :cond_0

    .line 327
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mediaAddedCb:Lorg/videolan/medialibrary/interfaces/MediaAddedCb;

    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/MediaAddedCb;->onMediaAdded([Lorg/videolan/medialibrary/media/MediaWrapper;)V

    .line 328
    :cond_0
    return-void
.end method

.method public onMediaDeleted([J)V
    .locals 7
    .param p1, "ids"    # [J

    .prologue
    .line 338
    array-length v3, p1

    const/4 v2, 0x0

    :goto_0
    if-ge v2, v3, :cond_0

    aget-wide v0, p1, v2

    .line 339
    .local v0, "id":J
    const-string v4, "VLC/JMedialibrary"

    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    const-string v6, "onMediaDeleted: "

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5, v0, v1}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-static {v4, v5}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 338
    add-int/lit8 v2, v2, 0x1

    goto :goto_0

    .line 340
    .end local v0    # "id":J
    :cond_0
    return-void
.end method

.method public onMediaUpdated([Lorg/videolan/medialibrary/media/MediaWrapper;)V
    .locals 1
    .param p1, "mediaList"    # [Lorg/videolan/medialibrary/media/MediaWrapper;

    .prologue
    .line 332
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mediaUpdatedCb:Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;

    if-eqz v0, :cond_0

    .line 333
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mediaUpdatedCb:Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;

    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;->onMediaUpdated([Lorg/videolan/medialibrary/media/MediaWrapper;)V

    .line 334
    :cond_0
    return-void
.end method

.method public onParsingStatsUpdated(I)V
    .locals 4
    .param p1, "percent"    # I

    .prologue
    .line 418
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    monitor-enter v2

    .line 419
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 420
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;

    .line 421
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;->onParsingStatsUpdated(I)V

    goto :goto_0

    .line 422
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 423
    return-void
.end method

.method onReloadCompleted(Ljava/lang/String;)V
    .locals 4
    .param p1, "entryPoint"    # Ljava/lang/String;

    .prologue
    .line 442
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    monitor-enter v2

    .line 443
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 444
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;

    .line 445
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;->onReloadCompleted(Ljava/lang/String;)V

    goto :goto_0

    .line 446
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 447
    return-void
.end method

.method onReloadStarted(Ljava/lang/String;)V
    .locals 4
    .param p1, "entryPoint"    # Ljava/lang/String;

    .prologue
    .line 433
    iget-object v2, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    monitor-enter v2

    .line 434
    :try_start_0
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 435
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;

    .line 436
    .local v0, "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    invoke-interface {v0, p1}, Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;->onReloadStarted(Ljava/lang/String;)V

    goto :goto_0

    .line 437
    .end local v0    # "cb":Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_0
    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 438
    return-void
.end method

.method public pauseBackgroundOperations()V
    .locals 1

    .prologue
    .line 224
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    .line 225
    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativePauseBackgroundOperations()V

    .line 226
    :cond_0
    return-void
.end method

.method public reload()V
    .locals 1

    .prologue
    .line 234
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-virtual {p0}, Lorg/videolan/medialibrary/Medialibrary;->isWorking()Z

    move-result v0

    if-nez v0, :cond_0

    .line 235
    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeReload()V

    .line 236
    :cond_0
    return-void
.end method

.method public reload(Ljava/lang/String;)V
    .locals 1
    .param p1, "entryPoint"    # Ljava/lang/String;

    .prologue
    .line 239
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    .line 240
    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeReload(Ljava/lang/String;)V

    .line 241
    :cond_0
    return-void
.end method

.method public removeDevice(Ljava/lang/String;)Z
    .locals 1
    .param p1, "uuid"    # Ljava/lang/String;

    .prologue
    .line 140
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeRemoveDevice(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public removeDeviceDiscoveryCb(Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;)V
    .locals 2
    .param p1, "cb"    # Lorg/videolan/medialibrary/interfaces/DevicesDiscoveryCb;

    .prologue
    .line 556
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    monitor-enter v1

    .line 557
    :try_start_0
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->devicesDiscoveryCbList:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->remove(Ljava/lang/Object;)Z

    .line 558
    monitor-exit v1

    .line 559
    return-void

    .line 558
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public removeEntryPointsEventsCb(Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;)V
    .locals 2
    .param p1, "cb"    # Lorg/videolan/medialibrary/interfaces/EntryPointsEventsCb;

    .prologue
    .line 569
    iget-object v1, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    monitor-enter v1

    .line 570
    :try_start_0
    iget-object v0, p0, Lorg/videolan/medialibrary/Medialibrary;->entryPointsEventsCbList:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->remove(Ljava/lang/Object;)Z

    .line 571
    monitor-exit v1

    .line 572
    return-void

    .line 571
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public removeFolder(Ljava/lang/String;)V
    .locals 5
    .param p1, "mrl"    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 124
    iget-boolean v2, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v2, :cond_0

    .line 131
    :goto_0
    return-void

    .line 125
    :cond_0
    invoke-virtual {p0}, Lorg/videolan/medialibrary/Medialibrary;->getFoldersList()[Ljava/lang/String;

    move-result-object v1

    .line 126
    .local v1, "folders":[Ljava/lang/String;
    array-length v3, v1

    const/4 v2, 0x0

    :goto_1
    if-ge v2, v3, :cond_2

    aget-object v0, v1, v2

    .line 127
    .local v0, "folder":Ljava/lang/String;
    invoke-virtual {v0, p1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v4

    if-nez v4, :cond_1

    invoke-virtual {v0, p1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v4

    if-eqz v4, :cond_1

    .line 128
    invoke-virtual {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->removeFolder(Ljava/lang/String;)V

    .line 126
    :cond_1
    add-int/lit8 v2, v2, 0x1

    goto :goto_1

    .line 130
    .end local v0    # "folder":Ljava/lang/String;
    :cond_2
    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-direct {p0, v2}, Lorg/videolan/medialibrary/Medialibrary;->nativeRemoveEntryPoint(Ljava/lang/String;)V

    goto :goto_0
.end method

.method public removeMediaAddedCb()V
    .locals 2

    .prologue
    .line 575
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 578
    :goto_0
    return-void

    .line 577
    :cond_0
    const/4 v0, 0x0

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lorg/videolan/medialibrary/Medialibrary;->setMediaAddedCb(Lorg/videolan/medialibrary/interfaces/MediaAddedCb;I)V

    goto :goto_0
.end method

.method public removeMediaUpdatedCb()V
    .locals 2

    .prologue
    .line 484
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 487
    :goto_0
    return-void

    .line 486
    :cond_0
    const/4 v0, 0x0

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lorg/videolan/medialibrary/Medialibrary;->setMediaUpdatedCb(Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;I)V

    goto :goto_0
.end method

.method public resumeBackgroundOperations()V
    .locals 1

    .prologue
    .line 229
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    .line 230
    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeResumeBackgroundOperations()V

    .line 231
    :cond_0
    return-void
.end method

.method public search(Ljava/lang/String;)Lorg/videolan/medialibrary/media/SearchAggregate;
    .locals 1
    .param p1, "query"    # Ljava/lang/String;

    .prologue
    .line 525
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/Medialibrary;->nativeSearch(Ljava/lang/String;)Lorg/videolan/medialibrary/media/SearchAggregate;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public searchAlbum(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Album;
    .locals 1
    .param p1, "query"    # Ljava/lang/String;

    .prologue
    .line 537
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/Medialibrary;->nativeSearchAlbum(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Album;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public searchArtist(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Artist;
    .locals 1
    .param p1, "query"    # Ljava/lang/String;

    .prologue
    .line 533
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/Medialibrary;->nativeSearchArtist(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Artist;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public searchGenre(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Genre;
    .locals 1
    .param p1, "query"    # Ljava/lang/String;

    .prologue
    .line 541
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/Medialibrary;->nativeSearchGenre(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Genre;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public searchMedia(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaSearchAggregate;
    .locals 1
    .param p1, "query"    # Ljava/lang/String;

    .prologue
    .line 529
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/Medialibrary;->nativeSearchMedia(Ljava/lang/String;)Lorg/videolan/medialibrary/media/MediaSearchAggregate;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public searchPlaylist(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Playlist;
    .locals 1
    .param p1, "query"    # Ljava/lang/String;

    .prologue
    .line 545
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/Medialibrary;->nativeSearchPlaylist(Ljava/lang/String;)[Lorg/videolan/medialibrary/media/Playlist;

    move-result-object v0

    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public setAlbumsAddedCb(Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;)V
    .locals 1
    .param p1, "AlbumsAddedCb"    # Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;

    .prologue
    .line 511
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 515
    :goto_0
    return-void

    .line 513
    :cond_0
    iput-object p1, p0, Lorg/videolan/medialibrary/Medialibrary;->mAlbumsAddedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsAddedCb;

    .line 514
    if-nez p1, :cond_1

    const/4 v0, 0x0

    :goto_1
    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeSetMediaAddedCbFlag(I)V

    goto :goto_0

    :cond_1
    const/16 v0, 0x10

    goto :goto_1
.end method

.method public setAlbumsModifiedCb(Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;)V
    .locals 1
    .param p1, "AlbumsModifiedCb"    # Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;

    .prologue
    .line 518
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 522
    :goto_0
    return-void

    .line 520
    :cond_0
    iput-object p1, p0, Lorg/videolan/medialibrary/Medialibrary;->mAlbumsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$AlbumsModifiedCb;

    .line 521
    if-nez p1, :cond_1

    const/4 v0, 0x0

    :goto_1
    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeSetMediaUpdatedCbFlag(I)V

    goto :goto_0

    :cond_1
    const/4 v0, 0x2

    goto :goto_1
.end method

.method public setArtistsAddedCb(Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;)V
    .locals 1
    .param p1, "artistsAddedCb"    # Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;

    .prologue
    .line 497
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 501
    :goto_0
    return-void

    .line 499
    :cond_0
    iput-object p1, p0, Lorg/videolan/medialibrary/Medialibrary;->mArtistsAddedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsAddedCb;

    .line 500
    if-nez p1, :cond_1

    const/4 v0, 0x0

    :goto_1
    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeSetMediaAddedCbFlag(I)V

    goto :goto_0

    :cond_1
    const/16 v0, 0x10

    goto :goto_1
.end method

.method public setArtistsModifiedCb(Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;)V
    .locals 1
    .param p1, "artistsModifiedCb"    # Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;

    .prologue
    .line 504
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 508
    :goto_0
    return-void

    .line 506
    :cond_0
    iput-object p1, p0, Lorg/videolan/medialibrary/Medialibrary;->mArtistsModifiedCb:Lorg/videolan/medialibrary/Medialibrary$ArtistsModifiedCb;

    .line 507
    if-nez p1, :cond_1

    const/4 v0, 0x0

    :goto_1
    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeSetMediaUpdatedCbFlag(I)V

    goto :goto_0

    :cond_1
    const/4 v0, 0x2

    goto :goto_1
.end method

.method public setMediaAddedCb(Lorg/videolan/medialibrary/interfaces/MediaAddedCb;I)V
    .locals 1
    .param p1, "mediaAddedCb"    # Lorg/videolan/medialibrary/interfaces/MediaAddedCb;
    .param p2, "flags"    # I

    .prologue
    .line 490
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 494
    :goto_0
    return-void

    .line 492
    :cond_0
    iput-object p1, p0, Lorg/videolan/medialibrary/Medialibrary;->mediaAddedCb:Lorg/videolan/medialibrary/interfaces/MediaAddedCb;

    .line 493
    invoke-direct {p0, p2}, Lorg/videolan/medialibrary/Medialibrary;->nativeSetMediaAddedCbFlag(I)V

    goto :goto_0
.end method

.method public setMediaUpdatedCb(Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;I)V
    .locals 1
    .param p1, "mediaUpdatedCb"    # Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;
    .param p2, "flags"    # I

    .prologue
    .line 477
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-nez v0, :cond_0

    .line 481
    :goto_0
    return-void

    .line 479
    :cond_0
    iput-object p1, p0, Lorg/videolan/medialibrary/Medialibrary;->mediaUpdatedCb:Lorg/videolan/medialibrary/interfaces/MediaUpdatedCb;

    .line 480
    invoke-direct {p0, p2}, Lorg/videolan/medialibrary/Medialibrary;->nativeSetMediaUpdatedCbFlag(I)V

    goto :goto_0
.end method

.method public start()V
    .locals 0

    .prologue
    .line 98
    invoke-direct {p0}, Lorg/videolan/medialibrary/Medialibrary;->nativeStart()V

    .line 99
    return-void
.end method

.method public unbanFolder(Ljava/lang/String;)V
    .locals 1
    .param p1, "path"    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 107
    iget-boolean v0, p0, Lorg/videolan/medialibrary/Medialibrary;->mIsInitiated:Z

    if-eqz v0, :cond_0

    new-instance v0, Ljava/io/File;

    invoke-direct {v0, p1}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0}, Ljava/io/File;->exists()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 108
    invoke-static {p1}, Lorg/videolan/medialibrary/Tools;->encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-direct {p0, v0}, Lorg/videolan/medialibrary/Medialibrary;->nativeUnbanFolder(Ljava/lang/String;)V

    .line 109
    :cond_0
    return-void
.end method
