.class public final Lcom/RenderHeads/AVProVideo/JarDataSource;
.super Ljava/lang/Object;
.source "JarDataSource.java"

# interfaces
.implements Lcom/google/android/exoplayer2/upstream/DataSource;


# static fields
.field private static final extensions:[Ljava/lang/String;


# instance fields
.field private m_File:Ljava/io/InputStream;

.field private m_Path:Ljava/lang/String;

.field private m_Size:J

.field private m_Uri:Landroid/net/Uri;

.field private m_ZipFile:Ljava/util/zip/ZipFile;


# direct methods
.method static constructor <clinit>()V
    .locals 3

    .prologue
    .line 25
    const/4 v0, 0x2

    new-array v0, v0, [Ljava/lang/String;

    const/4 v1, 0x0

    const-string v2, "obb!/"

    aput-object v2, v0, v1

    const/4 v1, 0x1

    const-string v2, "apk!/"

    aput-object v2, v0, v1

    sput-object v0, Lcom/RenderHeads/AVProVideo/JarDataSource;->extensions:[Ljava/lang/String;

    return-void
.end method

.method public constructor <init>(Ljava/lang/String;)V
    .locals 2
    .param p1, "path"    # Ljava/lang/String;

    .prologue
    const/4 v1, 0x0

    .line 35
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 36
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Path:Ljava/lang/String;

    .line 37
    invoke-static {p1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Uri:Landroid/net/Uri;

    .line 38
    iput-object v1, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    .line 39
    iput-object v1, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_ZipFile:Ljava/util/zip/ZipFile;

    .line 40
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Size:J

    .line 41
    return-void
.end method


# virtual methods
.method public final close()V
    .locals 4

    .prologue
    const/4 v3, 0x0

    .line 45
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    if-eqz v1, :cond_0

    .line 49
    :try_start_0
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    invoke-virtual {v1}, Ljava/io/InputStream;->close()V
    :try_end_0
    .catch Ljava/io/IOException; {:try_start_0 .. :try_end_0} :catch_0

    .line 57
    :cond_0
    :goto_0
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_ZipFile:Ljava/util/zip/ZipFile;

    if-eqz v1, :cond_1

    .line 61
    :try_start_1
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_ZipFile:Ljava/util/zip/ZipFile;

    invoke-virtual {v1}, Ljava/util/zip/ZipFile;->close()V
    :try_end_1
    .catch Ljava/io/IOException; {:try_start_1 .. :try_end_1} :catch_1

    .line 69
    :cond_1
    :goto_1
    iput-object v3, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_ZipFile:Ljava/util/zip/ZipFile;

    .line 70
    iput-object v3, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    .line 71
    const-wide/16 v2, 0x0

    iput-wide v2, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Size:J

    .line 72
    return-void

    .line 51
    :catch_0
    move-exception v0

    .line 53
    .local v0, "e":Ljava/io/IOException;
    sget-object v1, Ljava/lang/System;->err:Ljava/io/PrintStream;

    invoke-virtual {v0}, Ljava/io/IOException;->getMessage()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    goto :goto_0

    .line 63
    .end local v0    # "e":Ljava/io/IOException;
    :catch_1
    move-exception v0

    .line 65
    .restart local v0    # "e":Ljava/io/IOException;
    sget-object v1, Ljava/lang/System;->err:Ljava/io/PrintStream;

    invoke-virtual {v0}, Ljava/io/IOException;->getMessage()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    goto :goto_1
.end method

.method public final getUri()Landroid/net/Uri;
    .locals 1

    .prologue
    .line 76
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Uri:Landroid/net/Uri;

    return-object v0
.end method

.method public final open(Lcom/google/android/exoplayer2/upstream/DataSpec;)J
    .locals 14
    .param p1, "dataSpec"    # Lcom/google/android/exoplayer2/upstream/DataSpec;
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/exoplayer2/upstream/AssetDataSource$AssetDataSourceException;
        }
    .end annotation

    .prologue
    const-wide/16 v8, 0x0

    .line 82
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Uri:Landroid/net/Uri;

    if-nez v7, :cond_1

    .line 129
    :cond_0
    :goto_0
    return-wide v8

    .line 87
    :cond_1
    const/4 v2, 0x0

    .local v2, "i":I
    :goto_1
    sget-object v7, Lcom/RenderHeads/AVProVideo/JarDataSource;->extensions:[Ljava/lang/String;

    array-length v7, v7

    if-ge v2, v7, :cond_0

    .line 89
    sget-object v7, Lcom/RenderHeads/AVProVideo/JarDataSource;->extensions:[Ljava/lang/String;

    aget-object v4, v7, v2

    .line 90
    .local v4, "lookFor":Ljava/lang/String;
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Path:Ljava/lang/String;

    invoke-virtual {v7, v4}, Ljava/lang/String;->lastIndexOf(Ljava/lang/String;)I

    move-result v3

    .line 91
    .local v3, "iIndexIntoString":I
    if-ltz v3, :cond_5

    .line 96
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Path:Ljava/lang/String;

    const/16 v10, 0xb

    invoke-virtual {v4}, Ljava/lang/String;->length()I

    move-result v11

    add-int/2addr v11, v3

    add-int/lit8 v11, v11, -0x2

    invoke-virtual {v7, v10, v11}, Ljava/lang/String;->substring(II)Ljava/lang/String;

    move-result-object v6

    .line 97
    .local v6, "zipPathName":Ljava/lang/String;
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Path:Ljava/lang/String;

    invoke-virtual {v4}, Ljava/lang/String;->length()I

    move-result v10

    add-int/2addr v10, v3

    invoke-virtual {v7, v10}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object v5

    .line 101
    .local v5, "zipFileName":Ljava/lang/String;
    :try_start_0
    new-instance v7, Ljava/util/zip/ZipFile;

    invoke-direct {v7, v6}, Ljava/util/zip/ZipFile;-><init>(Ljava/lang/String;)V

    iput-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_ZipFile:Ljava/util/zip/ZipFile;

    .line 102
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_ZipFile:Ljava/util/zip/ZipFile;

    invoke-virtual {v7, v5}, Ljava/util/zip/ZipFile;->getEntry(Ljava/lang/String;)Ljava/util/zip/ZipEntry;

    move-result-object v1

    .line 103
    .local v1, "entry":Ljava/util/zip/ZipEntry;
    if-nez v1, :cond_2

    .line 105
    new-instance v7, Lcom/google/android/exoplayer2/upstream/AssetDataSource$AssetDataSourceException;

    new-instance v8, Ljava/io/IOException;

    new-instance v9, Ljava/lang/StringBuilder;

    const-string v10, "Unable to locate file "

    invoke-direct {v9, v10}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v9, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    const-string v10, " in zip "

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    invoke-virtual {v9, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v9

    invoke-virtual {v9}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    invoke-direct {v8, v9}, Ljava/io/IOException;-><init>(Ljava/lang/String;)V

    invoke-direct {v7, v8}, Lcom/google/android/exoplayer2/upstream/AssetDataSource$AssetDataSourceException;-><init>(Ljava/io/IOException;)V

    throw v7
    :try_end_0
    .catch Ljava/io/IOException; {:try_start_0 .. :try_end_0} :catch_0

    .line 117
    .end local v1    # "entry":Ljava/util/zip/ZipEntry;
    :catch_0
    move-exception v0

    .line 119
    .local v0, "e":Ljava/io/IOException;
    new-instance v7, Lcom/google/android/exoplayer2/upstream/AssetDataSource$AssetDataSourceException;

    invoke-direct {v7, v0}, Lcom/google/android/exoplayer2/upstream/AssetDataSource$AssetDataSourceException;-><init>(Ljava/io/IOException;)V

    throw v7

    .line 108
    .end local v0    # "e":Ljava/io/IOException;
    .restart local v1    # "entry":Ljava/util/zip/ZipEntry;
    :cond_2
    :try_start_1
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_ZipFile:Ljava/util/zip/ZipFile;

    invoke-virtual {v7, v1}, Ljava/util/zip/ZipFile;->getInputStream(Ljava/util/zip/ZipEntry;)Ljava/io/InputStream;

    move-result-object v7

    iput-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    .line 109
    invoke-virtual {v1}, Ljava/util/zip/ZipEntry;->getSize()J

    move-result-wide v10

    iput-wide v10, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Size:J

    .line 111
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    iget-wide v10, p1, Lcom/google/android/exoplayer2/upstream/DataSpec;->position:J

    invoke-virtual {v7, v10, v11}, Ljava/io/InputStream;->skip(J)J

    move-result-wide v10

    .line 112
    iget-wide v12, p1, Lcom/google/android/exoplayer2/upstream/DataSpec;->position:J

    cmp-long v7, v10, v12

    if-gez v7, :cond_3

    .line 114
    new-instance v7, Lcom/google/android/exoplayer2/upstream/AssetDataSource$AssetDataSourceException;

    new-instance v8, Ljava/io/IOException;

    const-string v9, "End of file reached"

    invoke-direct {v8, v9}, Ljava/io/IOException;-><init>(Ljava/lang/String;)V

    invoke-direct {v7, v8}, Lcom/google/android/exoplayer2/upstream/AssetDataSource$AssetDataSourceException;-><init>(Ljava/io/IOException;)V

    throw v7
    :try_end_1
    .catch Ljava/io/IOException; {:try_start_1 .. :try_end_1} :catch_0

    .line 122
    :cond_3
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    if-eqz v7, :cond_5

    .line 126
    iget-wide v8, p1, Lcom/google/android/exoplayer2/upstream/DataSpec;->length:J

    const-wide/16 v10, -0x1

    cmp-long v7, v8, v10

    if-nez v7, :cond_4

    iget-wide v8, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_Size:J

    goto/16 :goto_0

    :cond_4
    iget-wide v8, p1, Lcom/google/android/exoplayer2/upstream/DataSpec;->length:J

    goto/16 :goto_0

    .line 87
    .end local v1    # "entry":Ljava/util/zip/ZipEntry;
    .end local v5    # "zipFileName":Ljava/lang/String;
    .end local v6    # "zipPathName":Ljava/lang/String;
    :cond_5
    add-int/lit8 v2, v2, 0x1

    goto/16 :goto_1
.end method

.method public final read([BII)I
    .locals 4
    .param p1, "buffer"    # [B
    .param p2, "offset"    # I
    .param p3, "readLength"    # I
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 134
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    if-nez v2, :cond_0

    .line 136
    const/4 v2, 0x0

    .line 141
    :goto_0
    return v2

    .line 138
    :cond_0
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    invoke-virtual {v2}, Ljava/io/InputStream;->available()I

    move-result v2

    invoke-static {p3, v2}, Ljava/lang/Math;->min(II)I

    move-result v2

    int-to-long v0, v2

    .line 139
    .local v0, "bytesToRead":J
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/JarDataSource;->m_File:Ljava/io/InputStream;

    long-to-int v3, v0

    invoke-virtual {v2, p1, p2, v3}, Ljava/io/InputStream;->read([BII)I

    move-result v2

    goto :goto_0
.end method
