//
//  UIView+OHLPushCWebCache.h
//  OHLPushCSDK
//
//  Created by wukx on 2018/6/6.
//  Copyright © 2024年 OHLPushC. All rights reserved.
//

#import <UIKit/UIKit.h>

typedef void(^OHLPushCSetImageBlock)(UIImage * _Nullable image, NSError * _Nullable error);

@interface UIView (OHLPushCWebCache)

- (void)ohlpushc_internalSetImageWithURL:(nullable NSURL *)url
                       setImageBlock:(nullable OHLPushCSetImageBlock)setImageBlock;

@end
