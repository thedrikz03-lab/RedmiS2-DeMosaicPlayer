.class public Lorg/videolan/medialibrary/media/HistoryItem;
.super Lorg/videolan/medialibrary/media/MediaLibraryItem;
.source "HistoryItem.java"


# static fields
.field public static CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lorg/videolan/medialibrary/media/HistoryItem;",
            ">;"
        }
    .end annotation
.end field


# instance fields
.field private favorite:Z

.field private insertionDate:J

.field private mrl:Ljava/lang/String;

.field private title:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 66
    new-instance v0, Lorg/videolan/medialibrary/media/HistoryItem$1;

    invoke-direct {v0}, Lorg/videolan/medialibrary/media/HistoryItem$1;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/media/HistoryItem;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method private constructor <init>(Landroid/os/Parcel;)V
    .locals 2
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 78
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(Landroid/os/Parcel;)V

    .line 79
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->mrl:Ljava/lang/String;

    .line 80
    invoke-virtual {p1}, Landroid/os/Parcel;->readByte()B

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    iput-boolean v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->favorite:Z

    .line 81
    invoke-virtual {p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v0

    iput-wide v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->insertionDate:J

    .line 82
    return-void

    .line 80
    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method synthetic constructor <init>(Landroid/os/Parcel;Lorg/videolan/medialibrary/media/HistoryItem$1;)V
    .locals 0
    .param p1, "x0"    # Landroid/os/Parcel;
    .param p2, "x1"    # Lorg/videolan/medialibrary/media/HistoryItem$1;

    .prologue
    .line 10
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/HistoryItem;-><init>(Landroid/os/Parcel;)V

    return-void
.end method

.method public constructor <init>(Ljava/lang/String;Ljava/lang/String;JZ)V
    .locals 1
    .param p1, "mrl"    # Ljava/lang/String;
    .param p2, "title"    # Ljava/lang/String;
    .param p3, "insertionDate"    # J
    .param p5, "favorite"    # Z

    .prologue
    .line 15
    invoke-direct {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>()V

    .line 16
    iput-object p1, p0, Lorg/videolan/medialibrary/media/HistoryItem;->mrl:Ljava/lang/String;

    .line 17
    iput-object p2, p0, Lorg/videolan/medialibrary/media/HistoryItem;->title:Ljava/lang/String;

    .line 18
    iput-boolean p5, p0, Lorg/videolan/medialibrary/media/HistoryItem;->favorite:Z

    .line 19
    iput-wide p3, p0, Lorg/videolan/medialibrary/media/HistoryItem;->insertionDate:J

    .line 20
    return-void
.end method


# virtual methods
.method public getDate()Ljava/util/Date;
    .locals 4

    .prologue
    .line 55
    new-instance v0, Ljava/util/Date;

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/HistoryItem;->insertionDate:J

    invoke-direct {v0, v2, v3}, Ljava/util/Date;-><init>(J)V

    return-object v0
.end method

.method public getInsertionDate()J
    .locals 2

    .prologue
    .line 51
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->insertionDate:J

    return-wide v0
.end method

.method public getItemType()I
    .locals 1

    .prologue
    .line 35
    const/16 v0, 0x200

    return v0
.end method

.method public getMedia()Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 2

    .prologue
    .line 23
    new-instance v0, Lorg/videolan/medialibrary/media/MediaWrapper;

    iget-object v1, p0, Lorg/videolan/medialibrary/media/HistoryItem;->mrl:Ljava/lang/String;

    invoke-static {v1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v1

    invoke-direct {v0, v1}, Lorg/videolan/medialibrary/media/MediaWrapper;-><init>(Landroid/net/Uri;)V

    .line 24
    .local v0, "mw":Lorg/videolan/medialibrary/media/MediaWrapper;
    iget-object v1, p0, Lorg/videolan/medialibrary/media/HistoryItem;->title:Ljava/lang/String;

    invoke-virtual {v0, v1}, Lorg/videolan/medialibrary/media/MediaWrapper;->setTitle(Ljava/lang/String;)V

    .line 25
    const/4 v1, 0x6

    invoke-virtual {v0, v1}, Lorg/videolan/medialibrary/media/MediaWrapper;->setType(I)V

    .line 26
    return-object v0
.end method

.method public getMrl()Ljava/lang/String;
    .locals 1

    .prologue
    .line 39
    iget-object v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->mrl:Ljava/lang/String;

    return-object v0
.end method

.method public getTitle()Ljava/lang/String;
    .locals 1

    .prologue
    .line 43
    iget-object v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->title:Ljava/lang/String;

    return-object v0
.end method

.method public getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 3

    .prologue
    .line 30
    const/4 v0, 0x1

    new-array v0, v0, [Lorg/videolan/medialibrary/media/MediaWrapper;

    const/4 v1, 0x0

    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/HistoryItem;->getMedia()Lorg/videolan/medialibrary/media/MediaWrapper;

    move-result-object v2

    aput-object v2, v0, v1

    return-object v0
.end method

.method public isFavorite()Z
    .locals 1

    .prologue
    .line 47
    iget-boolean v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->favorite:Z

    return v0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 2
    .param p1, "parcel"    # Landroid/os/Parcel;
    .param p2, "i"    # I

    .prologue
    .line 60
    invoke-super {p0, p1, p2}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->writeToParcel(Landroid/os/Parcel;I)V

    .line 61
    iget-object v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->mrl:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 62
    iget-boolean v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->favorite:Z

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    int-to-byte v0, v0

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeByte(B)V

    .line 63
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/HistoryItem;->insertionDate:J

    invoke-virtual {p1, v0, v1}, Landroid/os/Parcel;->writeLong(J)V

    .line 64
    return-void

    .line 62
    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method
