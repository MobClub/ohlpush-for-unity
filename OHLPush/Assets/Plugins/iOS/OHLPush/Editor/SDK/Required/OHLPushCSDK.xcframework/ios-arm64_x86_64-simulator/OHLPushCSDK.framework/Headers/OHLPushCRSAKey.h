//
//  OHLPushCRSAKey.h
//  OHLPushCSDK
//
//  Created by fenghj on 15/7/29.
//  Copyright (c) 2015年 OHLPushC. All rights reserved.
//

#import <Foundation/Foundation.h>

@class OHLPushCBigInteger;

@interface OHLPushCRSAKey : NSObject

/**
 *  bits in key
 */
@property (nonatomic) int bits;

/**
 *  modulus
 */
@property (nonatomic, strong) OHLPushCBigInteger *n;

/**
 *  public exponent
 */
@property (nonatomic, strong) OHLPushCBigInteger *e;

/**
 *  private exponent
 */
@property (nonatomic, strong) OHLPushCBigInteger *d;

@end
