.class Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;
.super Lcom/google/android/gms/ads/formats/NativeAd$Image;
.source "AppLovinNativeAdMapper.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/applovin/mediation/AppLovinNativeAdMapper;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "AppLovinNativeAdImage"
.end annotation


# instance fields
.field private final mDrawable:Landroid/graphics/drawable/Drawable;

.field private final mUri:Landroid/net/Uri;


# direct methods
.method constructor <init>(Landroid/net/Uri;Landroid/graphics/drawable/Drawable;)V
    .locals 0
    .param p1, "uri"    # Landroid/net/Uri;
    .param p2, "drawable"    # Landroid/graphics/drawable/Drawable;

    .prologue
    .line 79
    invoke-direct {p0}, Lcom/google/android/gms/ads/formats/NativeAd$Image;-><init>()V

    .line 80
    iput-object p2, p0, Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;->mDrawable:Landroid/graphics/drawable/Drawable;

    .line 81
    iput-object p1, p0, Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;->mUri:Landroid/net/Uri;

    .line 82
    return-void
.end method


# virtual methods
.method public getDrawable()Landroid/graphics/drawable/Drawable;
    .locals 1

    .prologue
    .line 86
    iget-object v0, p0, Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;->mDrawable:Landroid/graphics/drawable/Drawable;

    return-object v0
.end method

.method public getScale()D
    .locals 2

    .prologue
    .line 97
    const-wide/high16 v0, 0x3ff0000000000000L    # 1.0

    return-wide v0
.end method

.method public getUri()Landroid/net/Uri;
    .locals 1

    .prologue
    .line 91
    iget-object v0, p0, Lcom/applovin/mediation/AppLovinNativeAdMapper$AppLovinNativeAdImage;->mUri:Landroid/net/Uri;

    return-object v0
.end method
