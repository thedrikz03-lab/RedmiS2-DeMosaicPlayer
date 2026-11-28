.class final Lorg/videolan/medialibrary/media/MediaWrapper$PSlave$1;
.super Ljava/lang/Object;
.source "MediaWrapper.java"

# interfaces
.implements Landroid/os/Parcelable$Creator;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Landroid/os/Parcelable$Creator",
        "<",
        "Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;",
        ">;"
    }
.end annotation


# direct methods
.method constructor <init>()V
    .locals 0

    .prologue
    .line 710
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public bridge synthetic createFromParcel(Landroid/os/Parcel;)Ljava/lang/Object;
    .locals 1

    .prologue
    .line 710
    invoke-virtual {p0, p1}, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave$1;->createFromParcel(Landroid/os/Parcel;)Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;

    move-result-object v0

    return-object v0
.end method

.method public createFromParcel(Landroid/os/Parcel;)Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;
    .locals 1
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 713
    new-instance v0, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;

    invoke-direct {v0, p1}, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;-><init>(Landroid/os/Parcel;)V

    return-object v0
.end method

.method public bridge synthetic newArray(I)[Ljava/lang/Object;
    .locals 1

    .prologue
    .line 710
    invoke-virtual {p0, p1}, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave$1;->newArray(I)[Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;

    move-result-object v0

    return-object v0
.end method

.method public newArray(I)[Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;
    .locals 1
    .param p1, "size"    # I

    .prologue
    .line 718
    new-array v0, p1, [Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;

    return-object v0
.end method
