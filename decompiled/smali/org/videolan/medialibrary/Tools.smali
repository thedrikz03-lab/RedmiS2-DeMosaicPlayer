.class public Lorg/videolan/medialibrary/Tools;
.super Ljava/lang/Object;
.source "Tools.java"


# static fields
.field private static final TAG:Ljava/lang/String; = "VLC/Tools"

.field private static format:Ljava/text/DecimalFormat;

.field private static sb:Ljava/lang/StringBuilder;


# direct methods
.method static constructor <clinit>()V
    .locals 2

    .prologue
    .line 19
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    .line 20
    sget-object v0, Ljava/util/Locale;->US:Ljava/util/Locale;

    invoke-static {v0}, Ljava/text/NumberFormat;->getInstance(Ljava/util/Locale;)Ljava/text/NumberFormat;

    move-result-object v0

    check-cast v0, Ljava/text/DecimalFormat;

    sput-object v0, Lorg/videolan/medialibrary/Tools;->format:Ljava/text/DecimalFormat;

    .line 22
    sget-object v0, Lorg/videolan/medialibrary/Tools;->format:Ljava/text/DecimalFormat;

    const-string v1, "00"

    invoke-virtual {v0, v1}, Ljava/text/DecimalFormat;->applyPattern(Ljava/lang/String;)V

    .line 23
    return-void
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 16
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static convertLocalUri(Landroid/net/Uri;)Landroid/net/Uri;
    .locals 3
    .param p0, "uri"    # Landroid/net/Uri;

    .prologue
    .line 29
    invoke-virtual {p0}, Landroid/net/Uri;->getScheme()Ljava/lang/String;

    move-result-object v1

    const-string v2, "file"

    invoke-static {v1, v2}, Landroid/text/TextUtils;->equals(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Z

    move-result v1

    if-eqz v1, :cond_0

    invoke-virtual {p0}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v1

    const-string v2, "/sdcard"

    invoke-virtual {v1, v2}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v1

    if-nez v1, :cond_1

    .line 32
    .end local p0    # "uri":Landroid/net/Uri;
    :cond_0
    :goto_0
    return-object p0

    .line 31
    .restart local p0    # "uri":Landroid/net/Uri;
    :cond_1
    invoke-virtual {p0}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v0

    .line 32
    .local v0, "path":Ljava/lang/String;
    const-string v1, "/sdcard"

    invoke-static {}, Landroid/os/Environment;->getExternalStorageDirectory()Ljava/io/File;

    move-result-object v2

    invoke-virtual {v2}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Ljava/lang/String;->replace(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object p0

    goto :goto_0
.end method

.method static encodeVLCMrl(Ljava/lang/String;)Ljava/lang/String;
    .locals 2
    .param p0, "mrl"    # Ljava/lang/String;

    .prologue
    .line 127
    const-string v0, "/"

    invoke-virtual {p0, v0}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "file://"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    .line 128
    :cond_0
    invoke-static {p0}, Landroid/net/Uri;->decode(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    const-string v1, ".-_~/()&!$*+,;=\'@:"

    invoke-static {v0, v1}, Landroid/net/Uri;->encode(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public static getProgressText(Lorg/videolan/medialibrary/media/MediaWrapper;)Ljava/lang/String;
    .locals 8
    .param p0, "media"    # Lorg/videolan/medialibrary/media/MediaWrapper;

    .prologue
    const/4 v7, 0x1

    const/4 v6, 0x0

    .line 39
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTime()J

    move-result-wide v0

    .line 40
    .local v0, "lastTime":J
    const-wide/16 v2, 0x0

    cmp-long v2, v0, v2

    if-nez v2, :cond_0

    const-string v2, ""

    .line 41
    :goto_0
    return-object v2

    :cond_0
    const-string v2, "%s / %s"

    const/4 v3, 0x2

    new-array v3, v3, [Ljava/lang/Object;

    .line 42
    invoke-static {v0, v1, v7, v6}, Lorg/videolan/medialibrary/Tools;->millisToString(JZZ)Ljava/lang/String;

    move-result-object v4

    aput-object v4, v3, v6

    .line 43
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getLength()J

    move-result-wide v4

    invoke-static {v4, v5, v7, v6}, Lorg/videolan/medialibrary/Tools;->millisToString(JZZ)Ljava/lang/String;

    move-result-object v4

    aput-object v4, v3, v7

    .line 41
    invoke-static {v2, v3}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    goto :goto_0
.end method

.method public static getResolution(Lorg/videolan/medialibrary/media/MediaWrapper;)Ljava/lang/String;
    .locals 5
    .param p0, "media"    # Lorg/videolan/medialibrary/media/MediaWrapper;

    .prologue
    .line 65
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getWidth()I

    move-result v0

    if-lez v0, :cond_0

    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getHeight()I

    move-result v0

    if-lez v0, :cond_0

    .line 66
    sget-object v0, Ljava/util/Locale;->US:Ljava/util/Locale;

    const-string v1, "%dx%d"

    const/4 v2, 0x2

    new-array v2, v2, [Ljava/lang/Object;

    const/4 v3, 0x0

    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getWidth()I

    move-result v4

    invoke-static {v4}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v4

    aput-object v4, v2, v3

    const/4 v3, 0x1

    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getHeight()I

    move-result v4

    invoke-static {v4}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v4

    aput-object v4, v2, v3

    invoke-static {v0, v1, v2}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    .line 67
    :goto_0
    return-object v0

    :cond_0
    const-string v0, ""

    goto :goto_0
.end method

.method public static isArrayEmpty([Ljava/lang/Object;)Z
    .locals 1
    .param p0, "array"    # [Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    .prologue
    .line 36
    if-eqz p0, :cond_0

    array-length v0, p0

    if-nez v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public static millisToString(J)Ljava/lang/String;
    .locals 2
    .param p0, "millis"    # J

    .prologue
    .line 52
    const/4 v0, 0x0

    const/4 v1, 0x1

    invoke-static {p0, p1, v0, v1}, Lorg/videolan/medialibrary/Tools;->millisToString(JZZ)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public static millisToString(JZZ)Ljava/lang/String;
    .locals 10
    .param p0, "millis"    # J
    .param p2, "text"    # Z
    .param p3, "seconds"    # Z

    .prologue
    const/16 v8, 0x3a

    const-wide/16 v6, 0x3c

    .line 97
    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    const/4 v4, 0x0

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->setLength(I)V

    .line 98
    const-wide/16 v4, 0x0

    cmp-long v3, p0, v4

    if-gez v3, :cond_0

    .line 99
    neg-long p0, p0

    .line 100
    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    const-string v4, "-"

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 103
    :cond_0
    const-wide/16 v4, 0x3e8

    div-long/2addr p0, v4

    .line 104
    rem-long v4, p0, v6

    long-to-int v2, v4

    .line 105
    .local v2, "sec":I
    div-long/2addr p0, v6

    .line 106
    rem-long v4, p0, v6

    long-to-int v1, v4

    .line 107
    .local v1, "min":I
    div-long/2addr p0, v6

    .line 108
    long-to-int v0, p0

    .line 110
    .local v0, "hours":I
    if-eqz p2, :cond_5

    .line 111
    if-lez v0, :cond_1

    .line 112
    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    const/16 v4, 0x68

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    .line 113
    :cond_1
    if-lez v1, :cond_2

    .line 114
    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    const-string v4, "min"

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 115
    :cond_2
    if-nez p3, :cond_3

    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->length()I

    move-result v3

    if-nez v3, :cond_4

    :cond_3
    if-lez v2, :cond_4

    .line 116
    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    const-string v4, "s"

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 123
    :cond_4
    :goto_0
    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    return-object v3

    .line 118
    :cond_5
    if-lez v0, :cond_6

    .line 119
    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v8}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    move-result-object v3

    sget-object v4, Lorg/videolan/medialibrary/Tools;->format:Ljava/text/DecimalFormat;

    int-to-long v6, v1

    invoke-virtual {v4, v6, v7}, Ljava/text/DecimalFormat;->format(J)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v8}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    move-result-object v3

    sget-object v4, Lorg/videolan/medialibrary/Tools;->format:Ljava/text/DecimalFormat;

    int-to-long v6, v2

    invoke-virtual {v4, v6, v7}, Ljava/text/DecimalFormat;->format(J)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    goto :goto_0

    .line 121
    :cond_6
    sget-object v3, Lorg/videolan/medialibrary/Tools;->sb:Ljava/lang/StringBuilder;

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v8}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    move-result-object v3

    sget-object v4, Lorg/videolan/medialibrary/Tools;->format:Ljava/text/DecimalFormat;

    int-to-long v6, v2

    invoke-virtual {v4, v6, v7}, Ljava/text/DecimalFormat;->format(J)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    goto :goto_0
.end method

.method public static millisToText(J)Ljava/lang/String;
    .locals 2
    .param p0, "millis"    # J

    .prologue
    const/4 v0, 0x1

    .line 61
    invoke-static {p0, p1, v0, v0}, Lorg/videolan/medialibrary/Tools;->millisToString(JZZ)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public static setMediaDescription(Lorg/videolan/medialibrary/media/MediaLibraryItem;)V
    .locals 14
    .param p0, "item"    # Lorg/videolan/medialibrary/media/MediaLibraryItem;

    .prologue
    .line 71
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getItemType()I

    move-result v9

    const/16 v10, 0x20

    if-ne v9, v10, :cond_0

    move-object v6, p0

    .line 72
    check-cast v6, Lorg/videolan/medialibrary/media/MediaWrapper;

    .line 73
    .local v6, "mw":Lorg/videolan/medialibrary/media/MediaWrapper;
    invoke-virtual {v6}, Lorg/videolan/medialibrary/media/MediaWrapper;->getType()I

    move-result v9

    if-nez v9, :cond_7

    .line 74
    invoke-virtual {v6}, Lorg/videolan/medialibrary/media/MediaWrapper;->getLength()J

    move-result-wide v10

    const-wide/16 v12, 0x0

    cmp-long v9, v10, v12

    if-nez v9, :cond_1

    const/4 v7, 0x0

    .line 75
    .local v7, "progress":Ljava/lang/String;
    :goto_0
    invoke-static {v6}, Lorg/videolan/medialibrary/Tools;->getResolution(Lorg/videolan/medialibrary/media/MediaWrapper;)Ljava/lang/String;

    move-result-object v8

    .line 76
    .local v8, "resolution":Ljava/lang/String;
    invoke-static {v7}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v9

    if-nez v9, :cond_3

    const/4 v5, 0x1

    .local v5, "hasprogress":Z
    :goto_1
    invoke-static {v8}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v9

    if-nez v9, :cond_4

    const/4 v4, 0x1

    .line 77
    .local v4, "hasResolution":Z
    :goto_2
    if-eqz v5, :cond_5

    if-eqz v4, :cond_5

    .line 78
    new-instance v9, Ljava/lang/StringBuilder;

    invoke-direct {v9}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v9, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, " - "

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    invoke-virtual {v9, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    invoke-virtual {v9}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {p0, v9}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->setDescription(Ljava/lang/String;)V

    .line 94
    .end local v4    # "hasResolution":Z
    .end local v5    # "hasprogress":Z
    .end local v6    # "mw":Lorg/videolan/medialibrary/media/MediaWrapper;
    .end local v7    # "progress":Ljava/lang/String;
    .end local v8    # "resolution":Ljava/lang/String;
    :cond_0
    :goto_3
    return-void

    .line 74
    .restart local v6    # "mw":Lorg/videolan/medialibrary/media/MediaWrapper;
    :cond_1
    invoke-virtual {v6}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTime()J

    move-result-wide v10

    const-wide/16 v12, 0x0

    cmp-long v9, v10, v12

    if-nez v9, :cond_2

    invoke-virtual {v6}, Lorg/videolan/medialibrary/media/MediaWrapper;->getLength()J

    move-result-wide v10

    invoke-static {v10, v11}, Lorg/videolan/medialibrary/Tools;->millisToString(J)Ljava/lang/String;

    move-result-object v7

    goto :goto_0

    :cond_2
    invoke-static {v6}, Lorg/videolan/medialibrary/Tools;->getProgressText(Lorg/videolan/medialibrary/media/MediaWrapper;)Ljava/lang/String;

    move-result-object v7

    goto :goto_0

    .line 76
    .restart local v7    # "progress":Ljava/lang/String;
    .restart local v8    # "resolution":Ljava/lang/String;
    :cond_3
    const/4 v5, 0x0

    goto :goto_1

    .restart local v5    # "hasprogress":Z
    :cond_4
    const/4 v4, 0x0

    goto :goto_2

    .line 79
    .restart local v4    # "hasResolution":Z
    :cond_5
    if-eqz v5, :cond_6

    .line 80
    invoke-virtual {p0, v7}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->setDescription(Ljava/lang/String;)V

    goto :goto_3

    .line 82
    :cond_6
    invoke-virtual {p0, v8}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->setDescription(Ljava/lang/String;)V

    goto :goto_3

    .line 83
    .end local v4    # "hasResolution":Z
    .end local v5    # "hasprogress":Z
    .end local v7    # "progress":Ljava/lang/String;
    .end local v8    # "resolution":Ljava/lang/String;
    :cond_7
    invoke-virtual {v6}, Lorg/videolan/medialibrary/media/MediaWrapper;->getType()I

    move-result v9

    const/4 v10, 0x1

    if-ne v9, v10, :cond_0

    .line 84
    invoke-virtual {v6}, Lorg/videolan/medialibrary/media/MediaWrapper;->getReferenceArtist()Ljava/lang/String;

    move-result-object v1

    .local v1, "artist":Ljava/lang/String;
    invoke-virtual {v6}, Lorg/videolan/medialibrary/media/MediaWrapper;->getAlbum()Ljava/lang/String;

    move-result-object v0

    .line 85
    .local v0, "album":Ljava/lang/String;
    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v9

    if-nez v9, :cond_8

    const/4 v3, 0x1

    .local v3, "hasArtist":Z
    :goto_4
    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v9

    if-nez v9, :cond_9

    const/4 v2, 0x1

    .line 86
    .local v2, "hasAlbum":Z
    :goto_5
    if-eqz v3, :cond_a

    if-eqz v2, :cond_a

    .line 87
    new-instance v9, Ljava/lang/StringBuilder;

    invoke-direct {v9}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v9, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, " - "

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    invoke-virtual {v9, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    invoke-virtual {v9}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {p0, v9}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->setDescription(Ljava/lang/String;)V

    goto :goto_3

    .line 85
    .end local v2    # "hasAlbum":Z
    .end local v3    # "hasArtist":Z
    :cond_8
    const/4 v3, 0x0

    goto :goto_4

    .restart local v3    # "hasArtist":Z
    :cond_9
    const/4 v2, 0x0

    goto :goto_5

    .line 88
    .restart local v2    # "hasAlbum":Z
    :cond_a
    if-eqz v3, :cond_b

    .line 89
    invoke-virtual {p0, v1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->setDescription(Ljava/lang/String;)V

    goto :goto_3

    .line 91
    :cond_b
    invoke-virtual {p0, v0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->setDescription(Ljava/lang/String;)V

    goto :goto_3
.end method
