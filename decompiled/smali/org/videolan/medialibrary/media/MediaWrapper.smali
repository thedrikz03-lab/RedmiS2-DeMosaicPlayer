.class public Lorg/videolan/medialibrary/media/MediaWrapper;
.super Lorg/videolan/medialibrary/media/MediaLibraryItem;
.source "MediaWrapper.java"

# interfaces
.implements Landroid/os/Parcelable;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;
    }
.end annotation


# static fields
.field public static final CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lorg/videolan/medialibrary/media/MediaWrapper;",
            ">;"
        }
    .end annotation
.end field

.field public static final MEDIA_FORCE_AUDIO:I = 0x8

.field public static final MEDIA_NO_HWACCEL:I = 0x2

.field public static final MEDIA_PAUSED:I = 0x4

.field public static final MEDIA_VIDEO:I = 0x1

.field public static final META_APPLICATION_SPECIFIC:I = 0xfa

.field public static final META_ASPECT_RATIO:I = 0x65

.field public static final META_AUDIODELAY:I = 0x98

.field public static final META_AUDIOTRACK:I = 0x96

.field public static final META_CHAPTER:I = 0x35

.field public static final META_CROP:I = 0x67

.field public static final META_DEINTERLACE:I = 0x68

.field public static final META_GAIN:I = 0x97

.field public static final META_PROGRAM:I = 0x36

.field public static final META_PROGRESS:I = 0x32

.field public static final META_RATING:I = 0x1

.field public static final META_SEEN:I = 0x37

.field public static final META_SPEED:I = 0x33

.field public static final META_SUBTITLE_DELAY:I = 0xc9

.field public static final META_SUBTITLE_TRACK:I = 0xc8

.field public static final META_TITLE:I = 0x34

.field public static final META_VIDEOFILTER:I = 0x69

.field public static final META_VIDEOTRACK:I = 0x64

.field public static final META_ZOOM:I = 0x66

.field private static final PODCAST_THRESHOLD:J = 0xdbba0L

.field public static final TAG:Ljava/lang/String; = "VLC/MediaWrapper"

.field public static final TYPE_ALL:I = -0x1

.field public static final TYPE_AUDIO:I = 0x1

.field public static final TYPE_DIR:I = 0x3

.field public static final TYPE_GROUP:I = 0x2

.field public static final TYPE_PLAYLIST:I = 0x5

.field public static final TYPE_STREAM:I = 0x6

.field public static final TYPE_SUBTITLE:I = 0x4

.field public static final TYPE_VIDEO:I


# instance fields
.field private mAlbum:Ljava/lang/String;

.field private mAlbumArtist:Ljava/lang/String;

.field private mArtist:Ljava/lang/String;

.field private mArtworkURL:Ljava/lang/String;

.field private mAudioTrack:I

.field private mCopyright:Ljava/lang/String;

.field private mDate:Ljava/lang/String;

.field private mDiscNumber:I

.field protected mDisplayTitle:Ljava/lang/String;

.field private mEncodedBy:Ljava/lang/String;

.field private mFilename:Ljava/lang/String;

.field private mFlags:I

.field private mGenre:Ljava/lang/String;

.field private mHeight:I

.field private mIsPictureParsed:Z

.field private mLastModified:J

.field private mLength:J

.field private mNowPlaying:Ljava/lang/String;

.field private mPicture:Landroid/graphics/Bitmap;

.field private mPublisher:Ljava/lang/String;

.field private mRating:Ljava/lang/String;

.field private mSeen:J

.field private mSettings:Ljava/lang/String;

.field private mSlaves:[Lorg/videolan/libvlc/Media$Slave;

.field private mSpuTrack:I

.field private mTime:J

.field private mTrackID:Ljava/lang/String;

.field private mTrackNumber:I

.field private mType:I

.field private final mUri:Landroid/net/Uri;

.field private mWidth:I


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 691
    new-instance v0, Lorg/videolan/medialibrary/media/MediaWrapper$1;

    invoke-direct {v0}, Lorg/videolan/medialibrary/media/MediaWrapper$1;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/media/MediaWrapper;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method public constructor <init>(JLjava/lang/String;JJILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IILjava/lang/String;IIIIJJ)V
    .locals 31
    .param p1, "id"    # J
    .param p3, "mrl"    # Ljava/lang/String;
    .param p4, "time"    # J
    .param p6, "length"    # J
    .param p8, "type"    # I
    .param p9, "title"    # Ljava/lang/String;
    .param p10, "artist"    # Ljava/lang/String;
    .param p11, "genre"    # Ljava/lang/String;
    .param p12, "album"    # Ljava/lang/String;
    .param p13, "albumArtist"    # Ljava/lang/String;
    .param p14, "width"    # I
    .param p15, "height"    # I
    .param p16, "artworkURL"    # Ljava/lang/String;
    .param p17, "audio"    # I
    .param p18, "spu"    # I
    .param p19, "trackNumber"    # I
    .param p20, "discNumber"    # I
    .param p21, "lastModified"    # J
    .param p23, "seen"    # J

    .prologue
    .line 130
    invoke-direct/range {p0 .. p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>()V

    .line 106
    const-wide/16 v6, 0x0

    move-object/from16 v0, p0

    iput-wide v6, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTime:J

    .line 108
    const/4 v5, -0x2

    move-object/from16 v0, p0

    iput v5, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAudioTrack:I

    .line 109
    const/4 v5, -0x2

    move-object/from16 v0, p0

    iput v5, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSpuTrack:I

    .line 110
    const-wide/16 v6, 0x0

    move-object/from16 v0, p0

    iput-wide v6, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    .line 112
    const/4 v5, 0x0

    move-object/from16 v0, p0

    iput v5, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mWidth:I

    .line 113
    const/4 v5, 0x0

    move-object/from16 v0, p0

    iput v5, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mHeight:I

    .line 116
    const/4 v5, 0x0

    move-object/from16 v0, p0

    iput v5, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    .line 117
    const-wide/16 v6, 0x0

    move-object/from16 v0, p0

    iput-wide v6, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLastModified:J

    .line 118
    const/4 v5, 0x0

    move-object/from16 v0, p0

    iput-object v5, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    .line 120
    const-wide/16 v6, 0x0

    move-object/from16 v0, p0

    iput-wide v6, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSeen:J

    .line 131
    invoke-static/range {p3 .. p3}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v5

    if-eqz v5, :cond_0

    .line 132
    new-instance v5, Ljava/lang/IllegalArgumentException;

    const-string v6, "uri was empty"

    invoke-direct {v5, v6}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v5

    .line 134
    :cond_0
    const/4 v5, 0x0

    move-object/from16 v0, p3

    invoke-virtual {v0, v5}, Ljava/lang/String;->charAt(I)C

    move-result v5

    const/16 v6, 0x2f

    if-ne v5, v6, :cond_1

    .line 135
    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    const-string v6, "file://"

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    move-object/from16 v0, p3

    invoke-virtual {v5, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p3

    .line 136
    :cond_1
    invoke-static/range {p3 .. p3}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v5

    move-object/from16 v0, p0

    iput-object v5, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    .line 137
    move-wide/from16 v0, p1

    move-object/from16 v2, p0

    iput-wide v0, v2, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    .line 138
    const/4 v11, 0x0

    if-eqz p16, :cond_5

    .line 139
    invoke-static/range {p16 .. p16}, Lorg/videolan/libvlc/util/VLCUtil;->UriFromMrl(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v5

    invoke-virtual {v5}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v19

    :goto_0
    const/16 v28, 0x0

    move-object/from16 v5, p0

    move-wide/from16 v6, p4

    move-wide/from16 v8, p6

    move/from16 v10, p8

    move-object/from16 v12, p9

    move-object/from16 v13, p10

    move-object/from16 v14, p11

    move-object/from16 v15, p12

    move-object/from16 v16, p13

    move/from16 v17, p14

    move/from16 v18, p15

    move/from16 v20, p17

    move/from16 v21, p18

    move/from16 v22, p19

    move/from16 v23, p20

    move-wide/from16 v24, p21

    move-wide/from16 v26, p23

    .line 138
    invoke-direct/range {v5 .. v28}, Lorg/videolan/medialibrary/media/MediaWrapper;->init(JJILandroid/graphics/Bitmap;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IILjava/lang/String;IIIIJJ[Lorg/videolan/libvlc/Media$Slave;)V

    .line 141
    new-instance v30, Ljava/lang/StringBuilder;

    invoke-direct/range {v30 .. v30}, Ljava/lang/StringBuilder;-><init>()V

    .line 142
    .local v30, "sb":Ljava/lang/StringBuilder;
    const/4 v5, 0x1

    move/from16 v0, p8

    if-ne v0, v5, :cond_8

    .line 143
    invoke-static/range {p10 .. p10}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v5

    if-nez v5, :cond_6

    const/16 v29, 0x1

    .line 144
    .local v29, "hasArtistMeta":Z
    :goto_1
    invoke-static/range {p12 .. p12}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v5

    if-nez v5, :cond_7

    const/4 v4, 0x1

    .line 145
    .local v4, "hasAlbumMeta":Z
    :goto_2
    if-eqz v29, :cond_2

    .line 146
    move-object/from16 v0, v30

    move-object/from16 v1, p10

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 147
    if-eqz v4, :cond_2

    .line 148
    const-string v5, " - "

    move-object/from16 v0, v30

    invoke-virtual {v0, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 150
    :cond_2
    if-eqz v4, :cond_3

    .line 151
    move-object/from16 v0, v30

    move-object/from16 v1, p12

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 156
    .end local v4    # "hasAlbumMeta":Z
    .end local v29    # "hasArtistMeta":Z
    :cond_3
    :goto_3
    invoke-virtual/range {v30 .. v30}, Ljava/lang/StringBuilder;->length()I

    move-result v5

    if-lez v5, :cond_4

    .line 157
    invoke-virtual/range {v30 .. v30}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    move-object/from16 v0, p0

    iput-object v5, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDescription:Ljava/lang/String;

    .line 158
    :cond_4
    invoke-virtual/range {p0 .. p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->defineType()V

    .line 159
    return-void

    .line 139
    .end local v30    # "sb":Ljava/lang/StringBuilder;
    :cond_5
    const/16 v19, 0x0

    goto :goto_0

    .line 143
    .restart local v30    # "sb":Ljava/lang/StringBuilder;
    :cond_6
    const/16 v29, 0x0

    goto :goto_1

    .line 144
    .restart local v29    # "hasArtistMeta":Z
    :cond_7
    const/4 v4, 0x0

    goto :goto_2

    .line 152
    .end local v29    # "hasArtistMeta":Z
    :cond_8
    if-nez p8, :cond_3

    .line 153
    invoke-static/range {p0 .. p0}, Lorg/videolan/medialibrary/Tools;->setMediaDescription(Lorg/videolan/medialibrary/media/MediaLibraryItem;)V

    goto :goto_3
.end method

.method public constructor <init>(Landroid/net/Uri;)V
    .locals 5
    .param p1, "uri"    # Landroid/net/Uri;

    .prologue
    const/4 v4, 0x0

    const/4 v3, -0x2

    const/4 v2, 0x0

    const-wide/16 v0, 0x0

    .line 166
    invoke-direct {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>()V

    .line 106
    iput-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTime:J

    .line 108
    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAudioTrack:I

    .line 109
    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSpuTrack:I

    .line 110
    iput-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    .line 112
    iput v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mWidth:I

    .line 113
    iput v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mHeight:I

    .line 116
    iput v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    .line 117
    iput-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLastModified:J

    .line 118
    iput-object v4, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    .line 120
    iput-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSeen:J

    .line 167
    if-nez p1, :cond_0

    .line 168
    new-instance v0, Ljava/lang/NullPointerException;

    const-string v1, "uri was null"

    invoke-direct {v0, v1}, Ljava/lang/NullPointerException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 170
    :cond_0
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    .line 171
    invoke-direct {p0, v4}, Lorg/videolan/medialibrary/media/MediaWrapper;->init(Lorg/videolan/libvlc/Media;)V

    .line 172
    return-void
.end method

.method public constructor <init>(Landroid/net/Uri;JJILandroid/graphics/Bitmap;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IILjava/lang/String;IIIIJJ)V
    .locals 28
    .param p1, "uri"    # Landroid/net/Uri;
    .param p2, "time"    # J
    .param p4, "length"    # J
    .param p6, "type"    # I
    .param p7, "picture"    # Landroid/graphics/Bitmap;
    .param p8, "title"    # Ljava/lang/String;
    .param p9, "artist"    # Ljava/lang/String;
    .param p10, "genre"    # Ljava/lang/String;
    .param p11, "album"    # Ljava/lang/String;
    .param p12, "albumArtist"    # Ljava/lang/String;
    .param p13, "width"    # I
    .param p14, "height"    # I
    .param p15, "artworkURL"    # Ljava/lang/String;
    .param p16, "audio"    # I
    .param p17, "spu"    # I
    .param p18, "trackNumber"    # I
    .param p19, "discNumber"    # I
    .param p20, "lastModified"    # J
    .param p22, "seen"    # J

    .prologue
    .line 298
    invoke-direct/range {p0 .. p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>()V

    .line 106
    const-wide/16 v2, 0x0

    move-object/from16 v0, p0

    iput-wide v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTime:J

    .line 108
    const/4 v2, -0x2

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAudioTrack:I

    .line 109
    const/4 v2, -0x2

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSpuTrack:I

    .line 110
    const-wide/16 v2, 0x0

    move-object/from16 v0, p0

    iput-wide v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    .line 112
    const/4 v2, 0x0

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mWidth:I

    .line 113
    const/4 v2, 0x0

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mHeight:I

    .line 116
    const/4 v2, 0x0

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    .line 117
    const-wide/16 v2, 0x0

    move-object/from16 v0, p0

    iput-wide v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLastModified:J

    .line 118
    const/4 v2, 0x0

    move-object/from16 v0, p0

    iput-object v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    .line 120
    const-wide/16 v2, 0x0

    move-object/from16 v0, p0

    iput-wide v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSeen:J

    .line 299
    move-object/from16 v0, p1

    move-object/from16 v1, p0

    iput-object v0, v1, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    .line 300
    const/16 v26, 0x0

    move-object/from16 v3, p0

    move-wide/from16 v4, p2

    move-wide/from16 v6, p4

    move/from16 v8, p6

    move-object/from16 v9, p7

    move-object/from16 v10, p8

    move-object/from16 v11, p9

    move-object/from16 v12, p10

    move-object/from16 v13, p11

    move-object/from16 v14, p12

    move/from16 v15, p13

    move/from16 v16, p14

    move-object/from16 v17, p15

    move/from16 v18, p16

    move/from16 v19, p17

    move/from16 v20, p18

    move/from16 v21, p19

    move-wide/from16 v22, p20

    move-wide/from16 v24, p22

    invoke-direct/range {v3 .. v26}, Lorg/videolan/medialibrary/media/MediaWrapper;->init(JJILandroid/graphics/Bitmap;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IILjava/lang/String;IIIIJJ[Lorg/videolan/libvlc/Media$Slave;)V

    .line 302
    return-void
.end method

.method public constructor <init>(Landroid/os/Parcel;)V
    .locals 27
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 634
    invoke-direct/range {p0 .. p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(Landroid/os/Parcel;)V

    .line 106
    const-wide/16 v2, 0x0

    move-object/from16 v0, p0

    iput-wide v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTime:J

    .line 108
    const/4 v2, -0x2

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAudioTrack:I

    .line 109
    const/4 v2, -0x2

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSpuTrack:I

    .line 110
    const-wide/16 v2, 0x0

    move-object/from16 v0, p0

    iput-wide v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    .line 112
    const/4 v2, 0x0

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mWidth:I

    .line 113
    const/4 v2, 0x0

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mHeight:I

    .line 116
    const/4 v2, 0x0

    move-object/from16 v0, p0

    iput v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    .line 117
    const-wide/16 v2, 0x0

    move-object/from16 v0, p0

    iput-wide v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLastModified:J

    .line 118
    const/4 v2, 0x0

    move-object/from16 v0, p0

    iput-object v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    .line 120
    const-wide/16 v2, 0x0

    move-object/from16 v0, p0

    iput-wide v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSeen:J

    .line 635
    const-class v2, Landroid/net/Uri;

    invoke-virtual {v2}, Ljava/lang/Class;->getClassLoader()Ljava/lang/ClassLoader;

    move-result-object v2

    move-object/from16 v0, p1

    invoke-virtual {v0, v2}, Landroid/os/Parcel;->readParcelable(Ljava/lang/ClassLoader;)Landroid/os/Parcelable;

    move-result-object v2

    check-cast v2, Landroid/net/Uri;

    move-object/from16 v0, p0

    iput-object v2, v0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    .line 636
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v4

    .line 637
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v6

    .line 638
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readInt()I

    move-result v8

    const-class v2, Landroid/graphics/Bitmap;

    .line 639
    invoke-virtual {v2}, Ljava/lang/Class;->getClassLoader()Ljava/lang/ClassLoader;

    move-result-object v2

    move-object/from16 v0, p1

    invoke-virtual {v0, v2}, Landroid/os/Parcel;->readParcelable(Ljava/lang/ClassLoader;)Landroid/os/Parcelable;

    move-result-object v9

    check-cast v9, Landroid/graphics/Bitmap;

    .line 640
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v10

    .line 641
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v11

    .line 642
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v12

    .line 643
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v13

    .line 644
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v14

    .line 645
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readInt()I

    move-result v15

    .line 646
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readInt()I

    move-result v16

    .line 647
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v17

    .line 648
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readInt()I

    move-result v18

    .line 649
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readInt()I

    move-result v19

    .line 650
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readInt()I

    move-result v20

    .line 651
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readInt()I

    move-result v21

    .line 652
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v22

    .line 653
    invoke-virtual/range {p1 .. p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v24

    sget-object v2, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;->CREATOR:Landroid/os/Parcelable$Creator;

    .line 654
    move-object/from16 v0, p1

    invoke-virtual {v0, v2}, Landroid/os/Parcel;->createTypedArray(Landroid/os/Parcelable$Creator;)[Ljava/lang/Object;

    move-result-object v26

    check-cast v26, [Lorg/videolan/libvlc/Media$Slave;

    move-object/from16 v3, p0

    .line 636
    invoke-direct/range {v3 .. v26}, Lorg/videolan/medialibrary/media/MediaWrapper;->init(JJILandroid/graphics/Bitmap;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IILjava/lang/String;IIIIJJ[Lorg/videolan/libvlc/Media$Slave;)V

    .line 655
    return-void
.end method

.method public constructor <init>(Lorg/videolan/libvlc/Media;)V
    .locals 4
    .param p1, "media"    # Lorg/videolan/libvlc/Media;

    .prologue
    const/4 v1, -0x2

    const/4 v0, 0x0

    const-wide/16 v2, 0x0

    .line 179
    invoke-direct {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>()V

    .line 106
    iput-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTime:J

    .line 108
    iput v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAudioTrack:I

    .line 109
    iput v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSpuTrack:I

    .line 110
    iput-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    .line 112
    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mWidth:I

    .line 113
    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mHeight:I

    .line 116
    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    .line 117
    iput-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLastModified:J

    .line 118
    const/4 v0, 0x0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    .line 120
    iput-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSeen:J

    .line 180
    if-nez p1, :cond_0

    .line 181
    new-instance v0, Ljava/lang/NullPointerException;

    const-string v1, "media was null"

    invoke-direct {v0, v1}, Ljava/lang/NullPointerException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 183
    :cond_0
    invoke-virtual {p1}, Lorg/videolan/libvlc/Media;->getUri()Landroid/net/Uri;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    .line 184
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/MediaWrapper;->init(Lorg/videolan/libvlc/Media;)V

    .line 185
    return-void
.end method

.method private static getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;
    .locals 1
    .param p0, "media"    # Lorg/videolan/libvlc/Media;
    .param p1, "defaultMeta"    # Ljava/lang/String;
    .param p2, "id"    # I
    .param p3, "trim"    # Z

    .prologue
    .line 327
    invoke-virtual {p0, p2}, Lorg/videolan/libvlc/Media;->getMeta(I)Ljava/lang/String;

    move-result-object v0

    .line 328
    .local v0, "meta":Ljava/lang/String;
    if-eqz v0, :cond_1

    if-eqz p3, :cond_0

    invoke-virtual {v0}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v0

    .end local v0    # "meta":Ljava/lang/String;
    :cond_0
    :goto_0
    return-object v0

    .restart local v0    # "meta":Ljava/lang/String;
    :cond_1
    move-object v0, p1

    goto :goto_0
.end method

.method private init(JJILandroid/graphics/Bitmap;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IILjava/lang/String;IIIIJJ[Lorg/videolan/libvlc/Media$Slave;)V
    .locals 3
    .param p1, "time"    # J
    .param p3, "length"    # J
    .param p5, "type"    # I
    .param p6, "picture"    # Landroid/graphics/Bitmap;
    .param p7, "title"    # Ljava/lang/String;
    .param p8, "artist"    # Ljava/lang/String;
    .param p9, "genre"    # Ljava/lang/String;
    .param p10, "album"    # Ljava/lang/String;
    .param p11, "albumArtist"    # Ljava/lang/String;
    .param p12, "width"    # I
    .param p13, "height"    # I
    .param p14, "artworkURL"    # Ljava/lang/String;
    .param p15, "audio"    # I
    .param p16, "spu"    # I
    .param p17, "trackNumber"    # I
    .param p18, "discNumber"    # I
    .param p19, "lastModified"    # J
    .param p21, "seen"    # J
    .param p23, "slaves"    # [Lorg/videolan/libvlc/Media$Slave;

    .prologue
    .line 273
    const/4 v2, 0x0

    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFilename:Ljava/lang/String;

    .line 274
    iput-wide p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTime:J

    .line 275
    move/from16 v0, p15

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAudioTrack:I

    .line 276
    move/from16 v0, p16

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSpuTrack:I

    .line 277
    iput-wide p3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    .line 278
    iput p5, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    .line 279
    iput-object p6, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mPicture:Landroid/graphics/Bitmap;

    .line 280
    iput p12, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mWidth:I

    .line 281
    move/from16 v0, p13

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mHeight:I

    .line 283
    if-eqz p7, :cond_0

    invoke-virtual {p7}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Landroid/net/Uri;->decode(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    :goto_0
    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    .line 284
    if-eqz p8, :cond_1

    invoke-virtual {p8}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v2

    :goto_1
    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtist:Ljava/lang/String;

    .line 285
    if-eqz p9, :cond_2

    invoke-virtual {p9}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v2

    :goto_2
    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    .line 286
    if-eqz p10, :cond_3

    invoke-virtual {p10}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v2

    :goto_3
    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbum:Ljava/lang/String;

    .line 287
    if-eqz p11, :cond_4

    invoke-virtual {p11}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v2

    :goto_4
    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbumArtist:Ljava/lang/String;

    .line 288
    move-object/from16 v0, p14

    iput-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtworkURL:Ljava/lang/String;

    .line 289
    move/from16 v0, p17

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTrackNumber:I

    .line 290
    move/from16 v0, p18

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDiscNumber:I

    .line 291
    move-wide/from16 v0, p19

    iput-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLastModified:J

    .line 292
    move-wide/from16 v0, p21

    iput-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSeen:J

    .line 293
    move-object/from16 v0, p23

    iput-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    .line 294
    return-void

    .line 283
    :cond_0
    const/4 v2, 0x0

    goto :goto_0

    .line 284
    :cond_1
    const/4 v2, 0x0

    goto :goto_1

    .line 285
    :cond_2
    const/4 v2, 0x0

    goto :goto_2

    .line 286
    :cond_3
    const/4 v2, 0x0

    goto :goto_3

    .line 287
    :cond_4
    const/4 v2, 0x0

    goto :goto_4
.end method

.method private init(Lorg/videolan/libvlc/Media;)V
    .locals 8
    .param p1, "media"    # Lorg/videolan/libvlc/Media;

    .prologue
    const/4 v7, 0x1

    const/4 v6, -0x1

    .line 203
    iput v6, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    .line 205
    if-eqz p1, :cond_5

    .line 206
    invoke-virtual {p1}, Lorg/videolan/libvlc/Media;->isParsed()Z

    move-result v3

    if-eqz v3, :cond_3

    .line 207
    invoke-virtual {p1}, Lorg/videolan/libvlc/Media;->getDuration()J

    move-result-wide v4

    iput-wide v4, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    .line 209
    const/4 v0, 0x0

    .local v0, "i":I
    :goto_0
    invoke-virtual {p1}, Lorg/videolan/libvlc/Media;->getTrackCount()I

    move-result v3

    if-ge v0, v3, :cond_3

    .line 210
    invoke-virtual {p1, v0}, Lorg/videolan/libvlc/Media;->getTrack(I)Lorg/videolan/libvlc/Media$Track;

    move-result-object v1

    .line 211
    .local v1, "track":Lorg/videolan/libvlc/Media$Track;
    if-nez v1, :cond_1

    .line 209
    :cond_0
    :goto_1
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 213
    :cond_1
    iget v3, v1, Lorg/videolan/libvlc/Media$Track;->type:I

    if-ne v3, v7, :cond_2

    move-object v2, v1

    .line 214
    check-cast v2, Lorg/videolan/libvlc/Media$VideoTrack;

    .line 215
    .local v2, "videoTrack":Lorg/videolan/libvlc/Media$VideoTrack;
    const/4 v3, 0x0

    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    .line 216
    iget v3, v2, Lorg/videolan/libvlc/Media$VideoTrack;->width:I

    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mWidth:I

    .line 217
    iget v3, v2, Lorg/videolan/libvlc/Media$VideoTrack;->height:I

    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mHeight:I

    goto :goto_1

    .line 218
    .end local v2    # "videoTrack":Lorg/videolan/libvlc/Media$VideoTrack;
    :cond_2
    iget v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    if-ne v3, v6, :cond_0

    iget v3, v1, Lorg/videolan/libvlc/Media$Track;->type:I

    if-nez v3, :cond_0

    .line 219
    iput v7, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    goto :goto_1

    .line 223
    .end local v0    # "i":I
    .end local v1    # "track":Lorg/videolan/libvlc/Media$Track;
    :cond_3
    invoke-virtual {p0, p1}, Lorg/videolan/medialibrary/media/MediaWrapper;->updateMeta(Lorg/videolan/libvlc/Media;)V

    .line 224
    iget v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    if-ne v3, v6, :cond_4

    .line 225
    invoke-virtual {p1}, Lorg/videolan/libvlc/Media;->getType()I

    move-result v3

    packed-switch v3, :pswitch_data_0

    .line 233
    :cond_4
    :goto_2
    :pswitch_0
    invoke-virtual {p1}, Lorg/videolan/libvlc/Media;->getSlaves()[Lorg/videolan/libvlc/Media$Slave;

    move-result-object v3

    iput-object v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    .line 235
    :cond_5
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->defineType()V

    .line 236
    return-void

    .line 227
    :pswitch_1
    const/4 v3, 0x3

    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    goto :goto_2

    .line 230
    :pswitch_2
    const/4 v3, 0x5

    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    goto :goto_2

    .line 225
    :pswitch_data_0
    .packed-switch 0x2
        :pswitch_1
        :pswitch_0
        :pswitch_0
        :pswitch_2
    .end packed-switch
.end method

.method private native nativeGetMediaLongMetadata(Lorg/videolan/medialibrary/Medialibrary;JI)J
.end method

.method private native nativeGetMediaStringMetadata(Lorg/videolan/medialibrary/Medialibrary;JI)Ljava/lang/String;
.end method

.method private native nativeSetMediaLongMetadata(Lorg/videolan/medialibrary/Medialibrary;JIJ)V
.end method

.method private native nativeSetMediaStringMetadata(Lorg/videolan/medialibrary/Medialibrary;JILjava/lang/String;)V
.end method


# virtual methods
.method public addFlags(I)V
    .locals 1
    .param p1, "flags"    # I

    .prologue
    .line 580
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    or-int/2addr v0, p1

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    .line 581
    return-void
.end method

.method public defineType()V
    .locals 6

    .prologue
    const/4 v5, 0x0

    const/4 v4, -0x1

    .line 239
    iget v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    if-eq v3, v4, :cond_1

    .line 267
    :cond_0
    :goto_0
    return-void

    .line 242
    :cond_1
    const/4 v0, 0x0

    .local v0, "fileExt":Ljava/lang/String;
    iget-object v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    invoke-virtual {v3}, Landroid/net/Uri;->getLastPathSegment()Ljava/lang/String;

    move-result-object v1

    .line 243
    .local v1, "filename":Ljava/lang/String;
    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v3

    if-eqz v3, :cond_2

    .line 244
    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    .line 245
    :cond_2
    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v3

    if-nez v3, :cond_0

    .line 247
    const/16 v3, 0x3f

    invoke-virtual {v1, v3}, Ljava/lang/String;->indexOf(I)I

    move-result v2

    .line 248
    .local v2, "index":I
    if-eq v2, v4, :cond_3

    .line 249
    invoke-virtual {v1, v5, v2}, Ljava/lang/String;->substring(II)Ljava/lang/String;

    move-result-object v1

    .line 251
    :cond_3
    const-string v3, "."

    invoke-virtual {v1, v3}, Ljava/lang/String;->lastIndexOf(Ljava/lang/String;)I

    move-result v2

    .line 253
    if-eq v2, v4, :cond_4

    .line 254
    invoke-virtual {v1, v2}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object v3

    sget-object v4, Ljava/util/Locale;->ENGLISH:Ljava/util/Locale;

    invoke-virtual {v3, v4}, Ljava/lang/String;->toLowerCase(Ljava/util/Locale;)Ljava/lang/String;

    move-result-object v0

    .line 256
    :cond_4
    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v3

    if-nez v3, :cond_0

    .line 257
    sget-object v3, Lorg/videolan/libvlc/util/Extensions;->VIDEO:Ljava/util/HashSet;

    invoke-virtual {v3, v0}, Ljava/util/HashSet;->contains(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_5

    .line 258
    iput v5, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    goto :goto_0

    .line 259
    :cond_5
    sget-object v3, Lorg/videolan/libvlc/util/Extensions;->AUDIO:Ljava/util/HashSet;

    invoke-virtual {v3, v0}, Ljava/util/HashSet;->contains(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_6

    .line 260
    const/4 v3, 0x1

    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    goto :goto_0

    .line 261
    :cond_6
    sget-object v3, Lorg/videolan/libvlc/util/Extensions;->SUBTITLES:Ljava/util/HashSet;

    invoke-virtual {v3, v0}, Ljava/util/HashSet;->contains(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_7

    .line 262
    const/4 v3, 0x4

    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    goto :goto_0

    .line 263
    :cond_7
    sget-object v3, Lorg/videolan/libvlc/util/Extensions;->PLAYLIST:Ljava/util/HashSet;

    invoke-virtual {v3, v0}, Ljava/util/HashSet;->contains(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_0

    .line 264
    const/4 v3, 0x5

    iput v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    goto :goto_0
.end method

.method public describeContents()I
    .locals 1

    .prologue
    .line 630
    const/4 v0, 0x0

    return v0
.end method

.method public equals(Ljava/lang/Object;)Z
    .locals 10
    .param p1, "obj"    # Ljava/lang/Object;

    .prologue
    const-wide/16 v8, 0x0

    const/4 v5, 0x1

    const/4 v4, 0x0

    .line 189
    if-ne p0, p1, :cond_1

    .line 199
    .end local p1    # "obj":Ljava/lang/Object;
    :cond_0
    :goto_0
    return v5

    .line 191
    .restart local p1    # "obj":Ljava/lang/Object;
    :cond_1
    instance-of v3, p1, Lorg/videolan/medialibrary/media/MediaLibraryItem;

    if-eqz v3, :cond_2

    move-object v3, p1

    check-cast v3, Lorg/videolan/medialibrary/media/MediaLibraryItem;

    invoke-virtual {v3}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getItemType()I

    move-result v3

    const/16 v6, 0x20

    if-eq v3, v6, :cond_3

    :cond_2
    move v5, v4

    .line 192
    goto :goto_0

    :cond_3
    move-object v3, p1

    .line 193
    check-cast v3, Lorg/videolan/medialibrary/media/MediaWrapper;

    invoke-virtual {v3}, Lorg/videolan/medialibrary/media/MediaWrapper;->getId()J

    move-result-wide v0

    .line 194
    .local v0, "otherId":J
    cmp-long v3, v0, v8

    if-eqz v3, :cond_4

    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getId()J

    move-result-wide v6

    cmp-long v3, v6, v8

    if-eqz v3, :cond_4

    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getId()J

    move-result-wide v6

    cmp-long v3, v0, v6

    if-eqz v3, :cond_0

    .line 196
    :cond_4
    check-cast p1, Lorg/videolan/medialibrary/media/MediaWrapper;

    .end local p1    # "obj":Ljava/lang/Object;
    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/MediaWrapper;->getUri()Landroid/net/Uri;

    move-result-object v2

    .line 197
    .local v2, "otherUri":Landroid/net/Uri;
    iget-object v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    if-eqz v3, :cond_5

    if-nez v2, :cond_6

    :cond_5
    move v5, v4

    .line 198
    goto :goto_0

    .line 199
    :cond_6
    iget-object v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    if-eq v3, v2, :cond_7

    iget-object v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    invoke-virtual {v3, v2}, Landroid/net/Uri;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_8

    :cond_7
    move v3, v5

    :goto_1
    move v5, v3

    goto :goto_0

    :cond_8
    move v3, v4

    goto :goto_1
.end method

.method public getAlbum()Ljava/lang/String;
    .locals 1

    .prologue
    .line 504
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbum:Ljava/lang/String;

    return-object v0
.end method

.method public getAlbumArtist()Ljava/lang/String;
    .locals 1

    .prologue
    .line 508
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbumArtist:Ljava/lang/String;

    return-object v0
.end method

.method public getArtist()Ljava/lang/String;
    .locals 1

    .prologue
    .line 483
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtist:Ljava/lang/String;

    return-object v0
.end method

.method public getArtworkMrl()Ljava/lang/String;
    .locals 1

    .prologue
    .line 556
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtworkURL:Ljava/lang/String;

    return-object v0
.end method

.method public getArtworkURL()Ljava/lang/String;
    .locals 1

    .prologue
    .line 552
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtworkURL:Ljava/lang/String;

    return-object v0
.end method

.method public getAudioTrack()I
    .locals 1

    .prologue
    .line 379
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAudioTrack:I

    return v0
.end method

.method public getCopyright()Ljava/lang/String;
    .locals 1

    .prologue
    .line 500
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mCopyright:Ljava/lang/String;

    return-object v0
.end method

.method public getDate()Ljava/lang/String;
    .locals 1

    .prologue
    .line 528
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDate:Ljava/lang/String;

    return-object v0
.end method

.method public getDiscNumber()I
    .locals 1

    .prologue
    .line 520
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDiscNumber:I

    return v0
.end method

.method public getEncodedBy()Ljava/lang/String;
    .locals 1

    .prologue
    .line 544
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mEncodedBy:Ljava/lang/String;

    return-object v0
.end method

.method public getFileName()Ljava/lang/String;
    .locals 1

    .prologue
    .line 364
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFilename:Ljava/lang/String;

    if-nez v0, :cond_0

    .line 365
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    invoke-virtual {v0}, Landroid/net/Uri;->getLastPathSegment()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFilename:Ljava/lang/String;

    .line 367
    :cond_0
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFilename:Ljava/lang/String;

    return-object v0
.end method

.method public getFlags()I
    .locals 1

    .prologue
    .line 586
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    return v0
.end method

.method public getGenre()Ljava/lang/String;
    .locals 4

    .prologue
    const/4 v3, 0x1

    .line 491
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    if-nez v0, :cond_0

    .line 492
    const/4 v0, 0x0

    .line 496
    :goto_0
    return-object v0

    .line 493
    :cond_0
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v0

    if-le v0, v3, :cond_1

    .line 494
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    const/4 v2, 0x0

    invoke-virtual {v1, v2}, Ljava/lang/String;->charAt(I)C

    move-result v1

    invoke-static {v1}, Ljava/lang/Character;->toUpperCase(C)C

    move-result v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    move-result-object v0

    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    invoke-virtual {v1, v3}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object v1

    invoke-static {}, Ljava/util/Locale;->getDefault()Ljava/util/Locale;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/String;->toLowerCase(Ljava/util/Locale;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    goto :goto_0

    .line 496
    :cond_1
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    goto :goto_0
.end method

.method public getHeight()I
    .locals 1

    .prologue
    .line 422
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mHeight:I

    return v0
.end method

.method public getId()J
    .locals 2

    .prologue
    .line 315
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    return-wide v0
.end method

.method public getItemType()I
    .locals 1

    .prologue
    .line 311
    const/16 v0, 0x20

    return v0
.end method

.method public getLastModified()J
    .locals 2

    .prologue
    .line 564
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLastModified:J

    return-wide v0
.end method

.method public getLength()J
    .locals 2

    .prologue
    .line 395
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    return-wide v0
.end method

.method public getLocation()Ljava/lang/String;
    .locals 1

    .prologue
    .line 319
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    invoke-virtual {v0}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getMetaLong(I)J
    .locals 6
    .param p1, "metaDataType"    # I

    .prologue
    const-wide/16 v2, 0x0

    .line 596
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 597
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    iget-wide v4, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    cmp-long v1, v4, v2

    if-eqz v1, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-nez v1, :cond_1

    :cond_0
    :goto_0
    return-wide v2

    :cond_1
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    invoke-direct {p0, v0, v2, v3, p1}, Lorg/videolan/medialibrary/media/MediaWrapper;->nativeGetMediaLongMetadata(Lorg/videolan/medialibrary/Medialibrary;JI)J

    move-result-wide v2

    goto :goto_0
.end method

.method public getMetaString(I)Ljava/lang/String;
    .locals 6
    .param p1, "metaDataType"    # I

    .prologue
    .line 600
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v0

    .line 601
    .local v0, "ml":Lorg/videolan/medialibrary/Medialibrary;
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    const-wide/16 v4, 0x0

    cmp-long v1, v2, v4

    if-eqz v1, :cond_0

    invoke-virtual {v0}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v1

    if-nez v1, :cond_1

    :cond_0
    const/4 v1, 0x0

    :goto_0
    return-object v1

    :cond_1
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    invoke-direct {p0, v0, v2, v3, p1}, Lorg/videolan/medialibrary/media/MediaWrapper;->nativeGetMediaStringMetadata(Lorg/videolan/medialibrary/Medialibrary;JI)Ljava/lang/String;

    move-result-object v1

    goto :goto_0
.end method

.method public getNowPlaying()Ljava/lang/String;
    .locals 1

    .prologue
    .line 536
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mNowPlaying:Ljava/lang/String;

    return-object v0
.end method

.method public getPicture()Landroid/graphics/Bitmap;
    .locals 1

    .prologue
    .line 432
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mPicture:Landroid/graphics/Bitmap;

    return-object v0
.end method

.method public getPublisher()Ljava/lang/String;
    .locals 1

    .prologue
    .line 540
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mPublisher:Ljava/lang/String;

    return-object v0
.end method

.method public getRating()Ljava/lang/String;
    .locals 1

    .prologue
    .line 524
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mRating:Ljava/lang/String;

    return-object v0
.end method

.method public getReferenceArtist()Ljava/lang/String;
    .locals 1

    .prologue
    .line 479
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbumArtist:Ljava/lang/String;

    if-nez v0, :cond_0

    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtist:Ljava/lang/String;

    :goto_0
    return-object v0

    :cond_0
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbumArtist:Ljava/lang/String;

    goto :goto_0
.end method

.method public getSeen()J
    .locals 2

    .prologue
    .line 572
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSeen:J

    return-wide v0
.end method

.method public getSettings()Ljava/lang/String;
    .locals 1

    .prologue
    .line 532
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSettings:Ljava/lang/String;

    return-object v0
.end method

.method public getSlaves()[Lorg/videolan/libvlc/Media$Slave;
    .locals 1
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .prologue
    .line 625
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    return-object v0
.end method

.method public getSpuTrack()I
    .locals 1

    .prologue
    .line 387
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSpuTrack:I

    return v0
.end method

.method public getTime()J
    .locals 2

    .prologue
    .line 371
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTime:J

    return-wide v0
.end method

.method public getTitle()Ljava/lang/String;
    .locals 3

    .prologue
    .line 465
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDisplayTitle:Ljava/lang/String;

    invoke-static {v2}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v2

    if-nez v2, :cond_1

    .line 466
    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDisplayTitle:Ljava/lang/String;

    .line 475
    :cond_0
    :goto_0
    return-object v1

    .line 467
    :cond_1
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    invoke-static {v2}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v2

    if-nez v2, :cond_2

    .line 468
    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    goto :goto_0

    .line 469
    :cond_2
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getFileName()Ljava/lang/String;

    move-result-object v1

    .line 470
    .local v1, "fileName":Ljava/lang/String;
    if-nez v1, :cond_3

    .line 471
    const-string v1, ""

    goto :goto_0

    .line 472
    :cond_3
    const-string v2, "."

    invoke-virtual {v1, v2}, Ljava/lang/String;->lastIndexOf(Ljava/lang/String;)I

    move-result v0

    .line 473
    .local v0, "end":I
    if-lez v0, :cond_0

    .line 475
    const/4 v2, 0x0

    invoke-virtual {v1, v2, v0}, Ljava/lang/String;->substring(II)Ljava/lang/String;

    move-result-object v1

    goto :goto_0
.end method

.method public getTrackID()Ljava/lang/String;
    .locals 1

    .prologue
    .line 548
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTrackID:Ljava/lang/String;

    return-object v0
.end method

.method public getTrackNumber()I
    .locals 1

    .prologue
    .line 516
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTrackNumber:I

    return v0
.end method

.method public getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 2

    .prologue
    .line 306
    const/4 v0, 0x1

    new-array v0, v0, [Lorg/videolan/medialibrary/media/MediaWrapper;

    const/4 v1, 0x0

    aput-object p0, v0, v1

    return-object v0
.end method

.method public getType()I
    .locals 1

    .prologue
    .line 403
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    return v0
.end method

.method public getUri()Landroid/net/Uri;
    .locals 1

    .prologue
    .line 323
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    return-object v0
.end method

.method public getWidth()I
    .locals 1

    .prologue
    .line 418
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mWidth:I

    return v0
.end method

.method public hasFlag(I)Z
    .locals 1
    .param p1, "flag"    # I

    .prologue
    .line 589
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    and-int/2addr v0, p1

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public isAlbumUnknown()Ljava/lang/Boolean;
    .locals 1

    .prologue
    .line 512
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbum:Ljava/lang/String;

    if-nez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    invoke-static {v0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v0

    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public isArtistUnknown()Ljava/lang/Boolean;
    .locals 1

    .prologue
    .line 487
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtist:Ljava/lang/String;

    if-nez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    invoke-static {v0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v0

    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public isPictureParsed()Z
    .locals 1

    .prologue
    .line 445
    iget-boolean v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mIsPictureParsed:Z

    return v0
.end method

.method public isPodcast()Z
    .locals 6

    .prologue
    const/4 v0, 0x1

    .line 407
    iget v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    if-ne v1, v0, :cond_0

    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbum:Ljava/lang/String;

    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-eqz v1, :cond_0

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    const-wide/32 v4, 0xdbba0

    cmp-long v1, v2, v4

    if-gtz v1, :cond_1

    :cond_0
    const-string v1, "podcast"

    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    .line 408
    invoke-virtual {v1, v2}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v1

    if-nez v1, :cond_1

    const-string v1, "audiobooks"

    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    .line 409
    invoke-virtual {v1, v2}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v1

    if-nez v1, :cond_1

    const-string v1, "audiobook"

    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    .line 410
    invoke-virtual {v1, v2}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_2

    .line 407
    :cond_1
    :goto_0
    return v0

    .line 410
    :cond_2
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public removeFlags(I)V
    .locals 2
    .param p1, "flags"    # I

    .prologue
    .line 592
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    xor-int/lit8 v1, p1, -0x1

    and-int/2addr v0, v1

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    .line 593
    return-void
.end method

.method public setArtist(Ljava/lang/String;)V
    .locals 0
    .param p1, "artist"    # Ljava/lang/String;

    .prologue
    .line 461
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtist:Ljava/lang/String;

    .line 462
    return-void
.end method

.method public setArtworkURL(Ljava/lang/String;)V
    .locals 0
    .param p1, "url"    # Ljava/lang/String;

    .prologue
    .line 560
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtworkURL:Ljava/lang/String;

    .line 561
    return-void
.end method

.method public setAudioTrack(I)V
    .locals 0
    .param p1, "track"    # I

    .prologue
    .line 383
    iput p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAudioTrack:I

    .line 384
    return-void
.end method

.method public setDisplayTitle(Ljava/lang/String;)V
    .locals 0
    .param p1, "title"    # Ljava/lang/String;

    .prologue
    .line 453
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDisplayTitle:Ljava/lang/String;

    .line 454
    return-void
.end method

.method public setFlags(I)V
    .locals 0
    .param p1, "flags"    # I

    .prologue
    .line 583
    iput p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mFlags:I

    .line 584
    return-void
.end method

.method public setLastModified(J)V
    .locals 1
    .param p1, "mLastModified"    # J

    .prologue
    .line 568
    iput-wide p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLastModified:J

    .line 569
    return-void
.end method

.method public setLength(J)V
    .locals 1
    .param p1, "length"    # J

    .prologue
    .line 399
    iput-wide p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mLength:J

    .line 400
    return-void
.end method

.method public setLongMeta(IJ)Z
    .locals 10
    .param p1, "metaDataType"    # I
    .param p2, "metadataValue"    # J

    .prologue
    const-wide/16 v8, 0x0

    .line 605
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v1

    .line 606
    .local v1, "ml":Lorg/videolan/medialibrary/Medialibrary;
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    cmp-long v0, v2, v8

    if-eqz v0, :cond_0

    invoke-virtual {v1}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 607
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    move-object v0, p0

    move v4, p1

    move-wide v5, p2

    invoke-direct/range {v0 .. v6}, Lorg/videolan/medialibrary/media/MediaWrapper;->nativeSetMediaLongMetadata(Lorg/videolan/medialibrary/Medialibrary;JIJ)V

    .line 608
    :cond_0
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    cmp-long v0, v2, v8

    if-eqz v0, :cond_1

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public setPicture(Landroid/graphics/Bitmap;)V
    .locals 0
    .param p1, "p"    # Landroid/graphics/Bitmap;

    .prologue
    .line 441
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mPicture:Landroid/graphics/Bitmap;

    .line 442
    return-void
.end method

.method public setPictureParsed(Z)V
    .locals 0
    .param p1, "isParsed"    # Z

    .prologue
    .line 449
    iput-boolean p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mIsPictureParsed:Z

    .line 450
    return-void
.end method

.method public setSeen(J)V
    .locals 1
    .param p1, "seen"    # J

    .prologue
    .line 576
    iput-wide p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSeen:J

    .line 577
    return-void
.end method

.method public setSpuTrack(I)V
    .locals 0
    .param p1, "track"    # I

    .prologue
    .line 391
    iput p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSpuTrack:I

    .line 392
    return-void
.end method

.method public setStringMeta(ILjava/lang/String;)Z
    .locals 8
    .param p1, "metaDataType"    # I
    .param p2, "metadataValue"    # Ljava/lang/String;

    .prologue
    const-wide/16 v6, 0x0

    .line 612
    invoke-static {}, Lorg/videolan/medialibrary/Medialibrary;->getInstance()Lorg/videolan/medialibrary/Medialibrary;

    move-result-object v1

    .line 613
    .local v1, "ml":Lorg/videolan/medialibrary/Medialibrary;
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    cmp-long v0, v2, v6

    if-eqz v0, :cond_0

    invoke-virtual {v1}, Lorg/videolan/medialibrary/Medialibrary;->isInitiated()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 614
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    move-object v0, p0

    move v4, p1

    move-object v5, p2

    invoke-direct/range {v0 .. v5}, Lorg/videolan/medialibrary/media/MediaWrapper;->nativeSetMediaStringMetadata(Lorg/videolan/medialibrary/Medialibrary;JILjava/lang/String;)V

    .line 615
    :cond_0
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mId:J

    cmp-long v0, v2, v6

    if-eqz v0, :cond_1

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public setTime(J)V
    .locals 1
    .param p1, "time"    # J

    .prologue
    .line 375
    iput-wide p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTime:J

    .line 376
    return-void
.end method

.method public setTitle(Ljava/lang/String;)V
    .locals 0
    .param p1, "title"    # Ljava/lang/String;

    .prologue
    .line 457
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    .line 458
    return-void
.end method

.method public setType(I)V
    .locals 0
    .param p1, "type"    # I

    .prologue
    .line 414
    iput p1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mType:I

    .line 415
    return-void
.end method

.method public updateMeta(Lorg/videolan/libvlc/Media;)V
    .locals 7
    .param p1, "media"    # Lorg/videolan/libvlc/Media;

    .prologue
    const/4 v6, 0x0

    const/4 v5, 0x0

    const/4 v4, 0x1

    .line 332
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    invoke-static {p1, v2, v5, v4}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    .line 333
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtist:Ljava/lang/String;

    invoke-static {p1, v2, v4, v4}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtist:Ljava/lang/String;

    .line 334
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbum:Ljava/lang/String;

    const/4 v3, 0x4

    invoke-static {p1, v2, v3, v4}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbum:Ljava/lang/String;

    .line 335
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    const/4 v3, 0x2

    invoke-static {p1, v2, v3, v4}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mGenre:Ljava/lang/String;

    .line 336
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbumArtist:Ljava/lang/String;

    const/16 v3, 0x17

    invoke-static {p1, v2, v3, v4}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mAlbumArtist:Ljava/lang/String;

    .line 337
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtworkURL:Ljava/lang/String;

    const/16 v3, 0xf

    invoke-static {p1, v2, v3, v5}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mArtworkURL:Ljava/lang/String;

    .line 338
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mNowPlaying:Ljava/lang/String;

    const/16 v3, 0xc

    invoke-static {p1, v2, v3, v5}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mNowPlaying:Ljava/lang/String;

    .line 339
    const/4 v2, 0x5

    invoke-static {p1, v6, v2, v5}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v1

    .line 340
    .local v1, "trackNumber":Ljava/lang/String;
    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v2

    if-nez v2, :cond_0

    .line 342
    :try_start_0
    invoke-static {v1}, Ljava/lang/Integer;->parseInt(Ljava/lang/String;)I

    move-result v2

    iput v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTrackNumber:I
    :try_end_0
    .catch Ljava/lang/NumberFormatException; {:try_start_0 .. :try_end_0} :catch_1

    .line 345
    :cond_0
    :goto_0
    const/16 v2, 0x18

    invoke-static {p1, v6, v2, v5}, Lorg/videolan/medialibrary/media/MediaWrapper;->getMetaId(Lorg/videolan/libvlc/Media;Ljava/lang/String;IZ)Ljava/lang/String;

    move-result-object v0

    .line 346
    .local v0, "discNumber":Ljava/lang/String;
    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v2

    if-nez v2, :cond_1

    .line 348
    :try_start_1
    invoke-static {v0}, Ljava/lang/Integer;->parseInt(Ljava/lang/String;)I

    move-result v2

    iput v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDiscNumber:I
    :try_end_1
    .catch Ljava/lang/NumberFormatException; {:try_start_1 .. :try_end_1} :catch_0

    .line 351
    :cond_1
    :goto_1
    return-void

    .line 349
    :catch_0
    move-exception v2

    goto :goto_1

    .line 343
    .end local v0    # "discNumber":Ljava/lang/String;
    :catch_1
    move-exception v2

    goto :goto_0
.end method

.method public updateMeta(Lorg/videolan/libvlc/MediaPlayer;)V
    .locals 2
    .param p1, "mediaPlayer"    # Lorg/videolan/libvlc/MediaPlayer;

    .prologue
    .line 354
    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-nez v1, :cond_0

    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDisplayTitle:Ljava/lang/String;

    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-eqz v1, :cond_0

    .line 355
    iget-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mTitle:Ljava/lang/String;

    iput-object v1, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mDisplayTitle:Ljava/lang/String;

    .line 356
    :cond_0
    invoke-virtual {p1}, Lorg/videolan/libvlc/MediaPlayer;->getMedia()Lorg/videolan/libvlc/Media;

    move-result-object v0

    .line 357
    .local v0, "media":Lorg/videolan/libvlc/Media;
    if-nez v0, :cond_1

    .line 361
    :goto_0
    return-void

    .line 359
    :cond_1
    invoke-virtual {p0, v0}, Lorg/videolan/medialibrary/media/MediaWrapper;->updateMeta(Lorg/videolan/libvlc/Media;)V

    .line 360
    invoke-virtual {v0}, Lorg/videolan/libvlc/Media;->release()V

    goto :goto_0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 4
    .param p1, "dest"    # Landroid/os/Parcel;
    .param p2, "flags"    # I

    .prologue
    .line 659
    invoke-super {p0, p1, p2}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->writeToParcel(Landroid/os/Parcel;I)V

    .line 660
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mUri:Landroid/net/Uri;

    invoke-virtual {p1, v2, p2}, Landroid/os/Parcel;->writeParcelable(Landroid/os/Parcelable;I)V

    .line 661
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTime()J

    move-result-wide v2

    invoke-virtual {p1, v2, v3}, Landroid/os/Parcel;->writeLong(J)V

    .line 662
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getLength()J

    move-result-wide v2

    invoke-virtual {p1, v2, v3}, Landroid/os/Parcel;->writeLong(J)V

    .line 663
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getType()I

    move-result v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeInt(I)V

    .line 664
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getPicture()Landroid/graphics/Bitmap;

    move-result-object v2

    invoke-virtual {p1, v2, p2}, Landroid/os/Parcel;->writeParcelable(Landroid/os/Parcelable;I)V

    .line 665
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTitle()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 666
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getArtist()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 667
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getGenre()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 668
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getAlbum()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 669
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getAlbumArtist()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 670
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getWidth()I

    move-result v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeInt(I)V

    .line 671
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getHeight()I

    move-result v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeInt(I)V

    .line 672
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getArtworkURL()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 673
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getAudioTrack()I

    move-result v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeInt(I)V

    .line 674
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getSpuTrack()I

    move-result v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeInt(I)V

    .line 675
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getTrackNumber()I

    move-result v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeInt(I)V

    .line 676
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getDiscNumber()I

    move-result v2

    invoke-virtual {p1, v2}, Landroid/os/Parcel;->writeInt(I)V

    .line 677
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getLastModified()J

    move-result-wide v2

    invoke-virtual {p1, v2, v3}, Landroid/os/Parcel;->writeLong(J)V

    .line 678
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getSeen()J

    move-result-wide v2

    invoke-virtual {p1, v2, v3}, Landroid/os/Parcel;->writeLong(J)V

    .line 680
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    if-eqz v2, :cond_1

    .line 681
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    array-length v2, v2

    new-array v1, v2, [Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;

    .line 682
    .local v1, "pslaves":[Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;
    const/4 v0, 0x0

    .local v0, "i":I
    :goto_0
    iget-object v2, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    array-length v2, v2

    if-ge v0, v2, :cond_0

    .line 683
    new-instance v2, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;

    iget-object v3, p0, Lorg/videolan/medialibrary/media/MediaWrapper;->mSlaves:[Lorg/videolan/libvlc/Media$Slave;

    aget-object v3, v3, v0

    invoke-direct {v2, v3}, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;-><init>(Lorg/videolan/libvlc/Media$Slave;)V

    aput-object v2, v1, v0

    .line 682
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 685
    :cond_0
    invoke-virtual {p1, v1, p2}, Landroid/os/Parcel;->writeTypedArray([Landroid/os/Parcelable;I)V

    .line 689
    .end local v0    # "i":I
    .end local v1    # "pslaves":[Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;
    :goto_1
    return-void

    .line 688
    :cond_1
    const/4 v2, 0x0

    invoke-virtual {p1, v2, p2}, Landroid/os/Parcel;->writeTypedArray([Landroid/os/Parcelable;I)V

    goto :goto_1
.end method
