//
//  UIImageView+OHLPushCWebCache.h
//  OHLPushCSDK
//
//  Created by wukx on 2018/6/6.
//  Copyright © 2024年 OHLPushC. All rights reserved.
//

#import <UIKit/UIKit.h>

@interface UIImageView (OHLPushCWebCache)

- (void)ohlpushc_setImageWithURL:(nullable NSURL *)url;

- (void)ohlpushc_setImageWithURL:(nullable NSURL *)url
            placeholderImage:(nullable UIImage *)placeholder;

@end
