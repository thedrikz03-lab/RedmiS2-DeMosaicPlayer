.class public abstract Lorg/videolan/medialibrary/media/MediaLibraryItem;
.super Ljava/lang/Object;
.source "MediaLibraryItem.java"

# interfaces
.implements Landroid/os/Parcelable;


# static fields
.field public static final FLAG_NONE:I = 0x0

.field public static final FLAG_SELECTED:I = 0x1

.field public static final TYPE_ALBUM:I = 0x2

.field public static final TYPE_ARTIST:I = 0x4

.field public static final TYPE_DUMMY:I = 0x40

.field public static final TYPE_GENRE:I = 0x8

.field public static final TYPE_HISTORY:I = 0x200

.field public static final TYPE_MEDIA:I = 0x20

.field public static final TYPE_PLAYLIST:I = 0x10

.field public static final TYPE_STORAGE:I = 0x80


# instance fields
.field mDescription:Ljava/lang/String;

.field private mFlags:I

.field mId:J

.field protected mTitle:Ljava/lang/String;


# direct methods
.method protected constructor <init>()V
    .locals 0

    .prologue
    .line 30
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method protected constructor <init>(JLjava/lang/String;)V
    .locals 1
    .param p1, "id"    # J
    .param p3, "name"    # Ljava/lang/String;

    .prologue
    .line 32
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 33
    iput-wide p1, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mId:J

    .line 34
    iput-object p3, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mTitle:Ljava/lang/String;

    .line 35
    return-void
.end method

.method protected constructor <init>(Landroid/os/Parcel;)V
    .locals 2
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 96
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 97
    invoke-virtual {p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v0

    iput-wide v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mId:J

    .line 98
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mTitle:Ljava/lang/String;

    .line 99
    return-void
.end method


# virtual methods
.method public addStateFlags(I)V
    .locals 1
    .param p1, "flags"    # I

    .prologue
    .line 72
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mFlags:I

    or-int/2addr v0, p1

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mFlags:I

    .line 73
    return-void
.end method

.method public describeContents()I
    .locals 1

    .prologue
    .line 55
    const/4 v0, 0x0

    return v0
.end method

.method public equals(Ljava/lang/Object;)Z
    .locals 4
    .param p1, "obj"    # Ljava/lang/Object;

    .prologue
    .line 103
    if-eq p0, p1, :cond_0

    instance-of v0, p1, Lorg/videolan/medialibrary/media/MediaLibraryItem;

    if-eqz v0, :cond_1

    iget-wide v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mId:J

    check-cast p1, Lorg/videolan/medialibrary/media/MediaLibraryItem;

    .end local p1    # "obj":Ljava/lang/Object;
    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getId()J

    move-result-wide v2

    cmp-long v0, v0, v2

    if-nez v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public equals(Lorg/videolan/medialibrary/media/MediaLibraryItem;)Z
    .locals 6
    .param p1, "other"    # Lorg/videolan/medialibrary/media/MediaLibraryItem;

    .prologue
    const/4 v0, 0x1

    const/4 v1, 0x0

    .line 107
    if-ne p0, p1, :cond_1

    move v1, v0

    .line 116
    .end local p0    # "this":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    .end local p1    # "other":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    :cond_0
    :goto_0
    return v1

    .line 108
    .restart local p0    # "this":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    .restart local p1    # "other":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    :cond_1
    if-eqz p1, :cond_0

    .line 109
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getItemType()I

    move-result v2

    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getItemType()I

    move-result v3

    if-ne v2, v3, :cond_0

    .line 110
    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mId:J

    const-wide/16 v4, 0x0

    cmp-long v2, v2, v4

    if-eqz v2, :cond_3

    iget-wide v2, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mId:J

    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getId()J

    move-result-wide v4

    cmp-long v2, v2, v4

    if-nez v2, :cond_2

    :goto_1
    move v1, v0

    goto :goto_0

    :cond_2
    move v0, v1

    goto :goto_1

    .line 111
    :cond_3
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getItemType()I

    move-result v0

    const/16 v2, 0x40

    if-ne v0, v2, :cond_4

    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getTitle()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getTitle()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/text/TextUtils;->equals(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Z

    move-result v1

    goto :goto_0

    .line 112
    :cond_4
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getItemType()I

    move-result v0

    const/16 v2, 0x20

    if-ne v0, v2, :cond_5

    .line 113
    check-cast p0, Lorg/videolan/medialibrary/media/MediaWrapper;

    .end local p0    # "this":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaWrapper;->getLocation()Ljava/lang/String;

    move-result-object v0

    check-cast p1, Lorg/videolan/medialibrary/media/MediaWrapper;

    .end local p1    # "other":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/MediaWrapper;->getLocation()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/text/TextUtils;->equals(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Z

    move-result v1

    goto :goto_0

    .line 114
    .restart local p0    # "this":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    .restart local p1    # "other":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    :cond_5
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->getItemType()I

    move-result v0

    const/16 v2, 0x80

    if-ne v0, v2, :cond_0

    .line 115
    check-cast p0, Lorg/videolan/medialibrary/media/Storage;

    .end local p0    # "this":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    invoke-virtual {p0}, Lorg/videolan/medialibrary/media/Storage;->getName()Ljava/lang/String;

    move-result-object v0

    check-cast p1, Lorg/videolan/medialibrary/media/Storage;

    .end local p1    # "other":Lorg/videolan/medialibrary/media/MediaLibraryItem;
    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/Storage;->getName()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/text/TextUtils;->equals(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Z

    move-result v1

    goto :goto_0
.end method

.method public getArtworkMrl()Ljava/lang/String;
    .locals 1

    .prologue
    .line 50
    const/4 v0, 0x0

    return-object v0
.end method

.method public getDescription()Ljava/lang/String;
    .locals 1

    .prologue
    .line 59
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mDescription:Ljava/lang/String;

    return-object v0
.end method

.method public getId()J
    .locals 2

    .prologue
    .line 38
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mId:J

    return-wide v0
.end method

.method public abstract getItemType()I
.end method

.method public getTitle()Ljava/lang/String;
    .locals 1

    .prologue
    .line 42
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mTitle:Ljava/lang/String;

    return-object v0
.end method

.method public abstract getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
.end method

.method public hasStateFlags(I)Z
    .locals 1
    .param p1, "flags"    # I

    .prologue
    .line 76
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mFlags:I

    and-int/2addr v0, p1

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public removeStateFlags(I)V
    .locals 2
    .param p1, "flags"    # I

    .prologue
    .line 87
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mFlags:I

    xor-int/lit8 v1, p1, -0x1

    and-int/2addr v0, v1

    iput v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mFlags:I

    .line 88
    return-void
.end method

.method public setDescription(Ljava/lang/String;)V
    .locals 0
    .param p1, "description"    # Ljava/lang/String;

    .prologue
    .line 64
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mDescription:Ljava/lang/String;

    .line 65
    return-void
.end method

.method public setStateFlags(I)V
    .locals 0
    .param p1, "flags"    # I

    .prologue
    .line 68
    iput p1, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mFlags:I

    .line 69
    return-void
.end method

.method public setTitle(Ljava/lang/String;)V
    .locals 0
    .param p1, "title"    # Ljava/lang/String;

    .prologue
    .line 46
    iput-object p1, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mTitle:Ljava/lang/String;

    .line 47
    return-void
.end method

.method public toggleStateFlag(I)V
    .locals 1
    .param p1, "flag"    # I

    .prologue
    .line 80
    invoke-virtual {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->hasStateFlags(I)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 81
    invoke-virtual {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->removeStateFlags(I)V

    .line 84
    :goto_0
    return-void

    .line 83
    :cond_0
    invoke-virtual {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->addStateFlags(I)V

    goto :goto_0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 2
    .param p1, "parcel"    # Landroid/os/Parcel;
    .param p2, "i"    # I

    .prologue
    .line 92
    iget-wide v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mId:J

    invoke-virtual {p1, v0, v1}, Landroid/os/Parcel;->writeLong(J)V

    .line 93
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaLibraryItem;->mTitle:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 94
    return-void
.end method
