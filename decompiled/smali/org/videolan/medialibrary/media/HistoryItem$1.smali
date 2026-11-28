.class final Lorg/videolan/medialibrary/media/HistoryItem$1;
.super Ljava/lang/Object;
.source "HistoryItem.java"

# interfaces
.implements Landroid/os/Parcelable$Creator;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lorg/videolan/medialibrary/media/HistoryItem;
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
        "Lorg/videolan/medialibrary/media/HistoryItem;",
        ">;"
    }
.end annotation


# direct methods
.method constructor <init>()V
    .locals 0

    .prologue
    .line 67
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public bridge synthetic createFromParcel(Landroid/os/Parcel;)Ljava/lang/Object;
    .locals 1

    .prologue
    .line 67
    invoke-virtual {p0, p1}, Lorg/videolan/medialibrary/media/HistoryItem$1;->createFromParcel(Landroid/os/Parcel;)Lorg/videolan/medialibrary/media/HistoryItem;

    move-result-object v0

    return-object v0
.end method

.method public createFromParcel(Landroid/os/Parcel;)Lorg/videolan/medialibrary/media/HistoryItem;
    .locals 2
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 69
    new-instance v0, Lorg/videolan/medialibrary/media/HistoryItem;

    const/4 v1, 0x0

    invoke-direct {v0, p1, v1}, Lorg/videolan/medialibrary/media/HistoryItem;-><init>(Landroid/os/Parcel;Lorg/videolan/medialibrary/media/HistoryItem$1;)V

    return-object v0
.end method

.method public bridge synthetic newArray(I)[Ljava/lang/Object;
    .locals 1

    .prologue
    .line 67
    invoke-virtual {p0, p1}, Lorg/videolan/medialibrary/media/HistoryItem$1;->newArray(I)[Lorg/videolan/medialibrary/media/HistoryItem;

    move-result-object v0

    return-object v0
.end method

.method public newArray(I)[Lorg/videolan/medialibrary/media/HistoryItem;
    .locals 1
    .param p1, "size"    # I

    .prologue
    .line 73
    new-array v0, p1, [Lorg/videolan/medialibrary/media/HistoryItem;

    return-object v0
.end method
