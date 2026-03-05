//
//  IOHLPushCBaseUser.h
//  OHLPushCSDK
//
//  Created by OHLPushCSDK on 2017/9/5.
//  Copyright © 2017年 ohlpushc. All rights reserved.
//

#import <Foundation/Foundation.h>
#import "OHLPushCDataModel.h"

/**
 基础用户信息
 */
@protocol IOHLPushCBaseUser <IOHLPushCDataModel>

/**
 获取用户ID
 
 @return 用户ID
 */
- (NSString *)uid;

/**
 获取用户头像
 
 @return 头像
 */
- (NSString *)avatar;

/**
 获取用户昵称
 
 @return 昵称
 */
- (NSString *)nickname;

@end
