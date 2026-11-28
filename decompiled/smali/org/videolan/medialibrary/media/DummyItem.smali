.class public Lorg/videolan/medialibrary/media/DummyItem;
.super Lorg/videolan/medialibrary/media/MediaLibraryItem;
.source "DummyItem.java"


# static fields
.field public static CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lorg/videolan/medialibrary/media/DummyItem;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 30
    new-instance v0, Lorg/videolan/medialibrary/media/DummyItem$1;

    invoke-direct {v0}, Lorg/videolan/medialibrary/media/DummyItem$1;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/media/DummyItem;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method public constructor <init>(Landroid/os/Parcel;)V
    .locals 0
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 42
    invoke-direct {p0, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(Landroid/os/Parcel;)V

    .line 43
    return-void
.end method

.method public constructor <init>(Ljava/lang/String;)V
    .locals 2
    .param p1, "title"    # Ljava/lang/String;

    .prologue
    .line 12
    const-wide/16 v0, 0x0

    invoke-direct {p0, v0, v1, p1}, Lorg/videolan/medialibrary/media/MediaLibraryItem;-><init>(JLjava/lang/String;)V

    .line 13
    return-void
.end method


# virtual methods
.method public equals(Ljava/lang/Object;)Z
    .locals 2
    .param p1, "obj"    # Ljava/lang/Object;

    .prologue
    .line 47
    instance-of v0, p1, Lorg/videolan/medialibrary/media/DummyItem;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lorg/videolan/medialibrary/media/DummyItem;->mTitle:Ljava/lang/String;

    check-cast p1, Lorg/videolan/medialibrary/media/DummyItem;

    .end local p1    # "obj":Ljava/lang/Object;
    invoke-virtual {p1}, Lorg/videolan/medialibrary/media/DummyItem;->getTitle()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/text/TextUtils;->equals(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getItemType()I
    .locals 1

    .prologue
    .line 22
    const/16 v0, 0x40

    return v0
.end method

.method public getTracks()[Lorg/videolan/medialibrary/media/MediaWrapper;
    .locals 1

    .prologue
    .line 17
    sget-object v0, Lorg/videolan/medialibrary/Medialibrary;->EMPTY_COLLECTION:[Lorg/videolan/medialibrary/media/MediaWrapper;

    return-object v0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 0
    .param p1, "parcel"    # Landroid/os/Parcel;
    .param p2, "i"    # I

    .prologue
    .line 27
    invoke-super {p0, p1, p2}, Lorg/videolan/medialibrary/media/MediaLibraryItem;->writeToParcel(Landroid/os/Parcel;I)V

    .line 28
    return-void
.end method
