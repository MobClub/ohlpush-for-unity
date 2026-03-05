//
//  OHLPushCSDKDef.h
//  OHLPushCSDK
//
//  Created by OHLPushC on 2018/8/22.
//  Copyright © 2024年 OHLPushC. All rights reserved.
//

#ifndef OHLPushCSDKDef_h
#define OHLPushCSDKDef_h
#import <Foundation/Foundation.h>

/**
 *  国际域名类型
 */
typedef NS_ENUM(NSUInteger, OHLPushCSDKDomainType){
    /**
     *  默认（大陆域名）
     */
    OHLPushCSDKDomainTypeDefault  = 0,
    /**
     *  美国
     */
    OHLPushCSDKDomainTypeUS = 1,
    /**
     *  日本
     */
    OHLPushCSDKDomainTypeJapan = 2,
};


/**
 *  网络类型
 */
typedef NS_ENUM(NSUInteger, OHLPushCNetworkType)
{
    /**
     *  无网咯
     */
    OHLPushCNetworkTypeNone         = 0,
    /**
     *  蜂窝网络
     */
    OHLPushCNetworkTypeCellular     = 2,
    /**
     *  WIFI
     */
    OHLPushCNetworkTypeWifi         = 1,
    /**
     *  2G网络
     */
    OHLPushCNetworkTypeCellular2G   = 3,
    /**
     *  3G网络
     */
    OHLPushCNetworkTypeCellular3G   = 4,
    /**
     *  4G网络
     */
    OHLPushCNetworkTypeCellular4G   = 5,
    /**
     *  5G网络
     */
    OHLPushCNetworkTypeCellular5G   = 6,
};


/**
 IP版本

 - OHLPushCIPVersion4: IPv4
 - OHLPushCIPVersion6: IPv6
 */
typedef NS_ENUM(NSUInteger, OHLPushCIPVersion)
{
    OHLPushCIPVersion4 = 0,
    OHLPushCIPVersion6 = 1,
    OHLPushCIPVersionAuto = 2
};

/**
 网络类型

 - OHLPushCNetTypeAuto: 自动
 - OHLPushCNetTypeWifi: wifi
 - OHLPushCNetTypeCell: 蜂窝
 */
typedef NS_ENUM(NSUInteger, OHLPushCNetType)
{
    OHLPushCNetTypeWifi = 0,
    OHLPushCNetTypeCell = 1,
    OHLPushCNetTypeAuto = 2
};


#endif /* OHLPushCSDKDef_h */
