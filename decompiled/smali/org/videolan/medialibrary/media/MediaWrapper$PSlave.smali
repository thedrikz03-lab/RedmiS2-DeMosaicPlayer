.class Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;
.super Lorg/videolan/libvlc/Media$Slave;
.source "MediaWrapper.java"

# interfaces
.implements Landroid/os/Parcelable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lorg/videolan/medialibrary/media/MediaWrapper;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "PSlave"
.end annotation


# static fields
.field public static final CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator",
            "<",
            "Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 710
    new-instance v0, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave$1;

    invoke-direct {v0}, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave$1;-><init>()V

    sput-object v0, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method protected constructor <init>(Landroid/os/Parcel;)V
    .locals 3
    .param p1, "in"    # Landroid/os/Parcel;

    .prologue
    .line 707
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v0

    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v1

    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v2

    invoke-direct {p0, v0, v1, v2}, Lorg/videolan/libvlc/Media$Slave;-><init>(IILjava/lang/String;)V

    .line 708
    return-void
.end method

.method protected constructor <init>(Lorg/videolan/libvlc/Media$Slave;)V
    .locals 3
    .param p1, "slave"    # Lorg/videolan/libvlc/Media$Slave;

    .prologue
    .line 703
    iget v0, p1, Lorg/videolan/libvlc/Media$Slave;->type:I

    iget v1, p1, Lorg/videolan/libvlc/Media$Slave;->priority:I

    iget-object v2, p1, Lorg/videolan/libvlc/Media$Slave;->uri:Ljava/lang/String;

    invoke-direct {p0, v0, v1, v2}, Lorg/videolan/libvlc/Media$Slave;-><init>(IILjava/lang/String;)V

    .line 704
    return-void
.end method


# virtual methods
.method public describeContents()I
    .locals 1

    .prologue
    .line 724
    const/4 v0, 0x0

    return v0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .locals 1
    .param p1, "parcel"    # Landroid/os/Parcel;
    .param p2, "flags"    # I

    .prologue
    .line 729
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;->type:I

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 730
    iget v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;->priority:I

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeInt(I)V

    .line 731
    iget-object v0, p0, Lorg/videolan/medialibrary/media/MediaWrapper$PSlave;->uri:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    .line 732
    return-void
.end method
