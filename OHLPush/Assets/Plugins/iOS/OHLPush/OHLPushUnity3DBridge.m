//
//  OHLPushUnity3DBridge.m
//  OHLPush
//
//  Created by LeeJay on 2018/5/10.
//  Copyright © 2018年 com.mob. All rights reserved.
//

#import "OHLPushUnity3DBridge.h"
#import <OHLPush/OHLPush.h>
#import <OHLPush/OHLPush+Test.h>
#import "OHLPushUnityCallback.h"
#import <OHLPushCSDK/OHLPushC.h>
#import <OHLPush/OHLPushMessage.h>
#import <OHLPushCSDK/OHLPushCJson.h>
#import <OHLPushCSDK/OHLPushCDevice.h>
#import <OHLPushCSDK/OHLPushCSDK+Privacy.h>
#import <OHLPush/OHLPushNotificationConfiguration.h>

#if defined (__cplusplus)
extern "C" {
#endif
    
    extern void __iosOHLPushSetupDataNode();
    
    extern void __iosOHLPushSetAPNsForProduction(bool iosPro);
    
    extern void __iosOHLAddPushReceiver(void *observer);
    
    extern void __iosOHLPushSetupNotification(void *notification);
    
    extern void __iosOHLPushAddLocalNotification(void *message);
    
    extern void __iosOHLPushGetTags(void *observer);
    
    extern void __iosOHLPushAddTags(void *tags, void *observer);
    
    extern void __iosOHLPushDeleteTags(void *tags, void *observer);
    
    extern void __iosOHLPushCleanAllTags(void *observer);
    
    extern void __iosOHLPushGetAlias(void *observer);
    
    extern void __iosOHLPushSetAlias(void *alias, void *observer);
    
    extern void __iosOHLPushDeleteAlias(void *observer);
    
    extern void __iosOHLPushGetRegistrationID(void *observer);
    
    extern void __iosOHLPushSetBadge(int badge);
    
    extern void __iosOHLPushClearBadge();
    
    extern void __iosOHLPushBindPhoneNum(void *phoneNum, void *observer);
    
    extern void __iosOHLPushStopPush();
    
    extern void __iosOHLPushRestartPush();
    
    extern void __iosOHLPushIsPushStopped(void *observer);
    
    extern void __iosOHLPushSendMessage(int type, void *content, int space, void *extras, void *observer);
    
    extern void __iosOHLPushInitPushSDK(void *appKey, void *appScrect);
    
    extern void __iosOHLPushDeleteLocalNotification(void *ids);
    
    extern void __iosOHLPushSetAppForegroundHidden(bool hidden);
    
    extern void __iosUpdatePrivacyPermissionStatus(bool agree);
    
    extern void __iosGetPrivacyPolicy(void *type, void*language, void *observer);
    
    extern void __iosOHLPushSetupUserLan(void *lan, void *observer);
    
    BOOL _iosPro;
    
    OHLPushNotificationConfiguration *__parseNotiConfigHashtable (void *notificationInfo);
    OHLPushNotificationRequest *__parseMessageHashtable (void *messageInfo);
    
    void __iosOHLPushSetAppForegroundHidden(bool hidden)
    {
        if (hidden)
        {
            [OHLPush setAPNsShowForegroundType:OHLPushAuthorizationOptionsNone];
        }
        else
        {
            [OHLPush setAPNsShowForegroundType:OHLPushAuthorizationOptionsSound | OHLPushAuthorizationOptionsAlert | OHLPushAuthorizationOptionsBadge];
        }
    }
    
    void __iosUpdatePrivacyPermissionStatus(bool agree)
    {
        [OHLPushC agreePrivacy:YES onResult:^(BOOL success) {
            if (success)
            {
                NSLog(@"[OHLPush_Plugin]:隐私协议许可状态上传成功");
            }else{
                NSLog(@"[OHLPush_Plugin]:隐私协议许可状态上传失败");
            }
        }];
    }
    
    void __iosOHLPushDeleteLocalNotification (void *ids)
    {
        if (ids)
        {
            NSString *theParamsStr = [NSString stringWithCString:ids encoding:NSUTF8StringEncoding];
            NSArray *idParams = nil;
            
            if (theParamsStr)
            {
                idParams = [theParamsStr componentsSeparatedByString:@","];
            }
            [OHLPush removeNotificationWithIdentifiers:idParams];
        }
        else
        {
            [OHLPush removeNotificationWithIdentifiers:nil];
        }
    }
    
    void __iosOHLPushInitPushSDK (void *appKey, void *appScrect)
    {
        NSString *appKeyStr = nil, *appScrectStr = nil;
        if (appKey)
        {
            appKeyStr = [NSString stringWithCString:appKey encoding:NSUTF8StringEncoding];
        }
        
        if (appScrect)
        {
            appScrectStr = [NSString stringWithCString:appScrect encoding:NSUTF8StringEncoding];
        }
        
        [OHLPushC initKey:appKeyStr secret:appScrectStr];
    }
    
    void __iosOHLPushBindPhoneNum(void *phoneNum, void *observer)
    {
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        NSString *phoneNumStr = nil;
        if (phoneNum)
        {
            phoneNumStr = [NSString stringWithCString:phoneNum encoding:NSUTF8StringEncoding];
        }
        [OHLPush bindPhoneNum:phoneNumStr result:^(NSError *error) {
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            
            if (error)
            {
                resultDict[@"result"] = @"0";
            }
            else
            {
                resultDict[@"result"] = @"1";
            }
            
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            
            UnitySendMessage([observerStr UTF8String], "_OHLPushBindPhoneNumCallback", [resultStr UTF8String]);
        }];
    }
    
    void __iosOHLPushStopPush ()
    {
        [OHLPush stopPush];
    }
    
    void __iosOHLPushRestartPush ()
    {
        [OHLPush restartPush];
    }
    
    void __iosOHLPushIsPushStopped(void *observer)
    {
        NSDictionary *dict = @{
            @"isStopped": @([OHLPush isPushStopped])
        };
        // 转成 json 字符串
        NSString *resultStr = [OHLPushCJson jsonStringFromObject:dict];
        UnitySendMessage(observer, "_OHLPushIsPushStoppedCallback", [resultStr UTF8String]);
    }
    
    void __iosOHLPushSetBadge (int badge)
    {
        [UIApplication sharedApplication].applicationIconBadgeNumber = badge;
        [OHLPush setBadge:(NSInteger)badge];
    }
    
    void __iosOHLPushClearBadge ()
    {
        [OHLPush clearBadge];
    }
    
    void __iosOHLPushSetAPNsForProduction (bool iosPro)
    {
        _iosPro = iosPro == true ? YES : NO;
        [OHLPush setAPNsForProduction:_iosPro];
        
        NSLog(@"[OHLPush_Plugin]: %@", [OHLPushC version]);
    }
    
    void __iosOHLAddPushReceiver(void *observer)
    {
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        [[OHLPushUnityCallback defaultCallBack] addPushObserver:observerStr];
    }
    
    void __iosOHLPushSetupNotification (void *notification)
    {
        OHLPushNotificationConfiguration *config = __parseNotiConfigHashtable(notification);
        [OHLPush setupNotification:config];
    }
    
    extern void __iosOHLPushAddLocalNotification (void *messageInfo)
    {
        OHLPushNotificationRequest *request = __parseMessageHashtable(messageInfo);
        [OHLPush addLocalNotification:request result:^(id result, NSError *error) {
#if DEBUG
            if (result && !error) NSLog(@"Add localNotification success.");
#endif
        }];
    }
    
    extern void __iosOHLPushGetTags (void *observer)
    {
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        [OHLPush getTagsWithResult:^(NSArray *tags, NSError *error) {
            
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            // action = 3 ，操作 tag
            [resultDict setObject:@3 forKey:@"action"];
            // operation = 0 获取
            [resultDict setObject:@0 forKey:@"operation"];
            if (error)
            {
                [resultDict setObject:@(error.code) forKey:@"errorCode"];
            }
            else
            {
                if (tags.count)
                {
                    NSString *tagStr = [tags componentsJoinedByString:@","];
                    
                    [resultDict setObject:tagStr forKey:@"tags"];
                }
                [resultDict setObject:@(0) forKey:@"errorCode"];
            }
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            UnitySendMessage([observerStr UTF8String], "_OHLPushCallback", [resultStr UTF8String]);
        }];
    }
    
    extern void __iosOHLPushAddTags (void *tags, void *observer)
    {
        NSString *theParamsStr = [NSString stringWithCString:tags encoding:NSUTF8StringEncoding];
        NSArray *tagParams = nil;
        
        if (theParamsStr)
        {
            tagParams = [theParamsStr componentsSeparatedByString:@","];
        }
        
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        [OHLPush addTags:tagParams result:^(NSError *error) {
            
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            // action = 3 ，操作 tag
            [resultDict setObject:@3 forKey:@"action"];
            // operation = 1 设置
            [resultDict setObject:@1 forKey:@"operation"];
            if (error)
            {
                [resultDict setObject:@(error.code) forKey:@"errorCode"];
            }
            else
            {
                [resultDict setObject:@(0) forKey:@"errorCode"];
            }
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            UnitySendMessage([observerStr UTF8String], "_OHLPushCallback", [resultStr UTF8String]);
            
        }];
    }
    
    extern void __iosOHLPushDeleteTags (void *tags, void *observer)
    {
        NSString *theParamsStr = [NSString stringWithCString:tags encoding:NSUTF8StringEncoding];
        NSArray *tagParams = nil;
        
        if (theParamsStr)
        {
            tagParams = [theParamsStr componentsSeparatedByString:@","];
        }
        
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        [OHLPush deleteTags:tagParams result:^(NSError *error) {
            
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            // action = 3 ，操作 tag
            [resultDict setObject:@3 forKey:@"action"];
            // operation = 2 删除
            [resultDict setObject:@2 forKey:@"operation"];
            if (error)
            {
                [resultDict setObject:@(error.code) forKey:@"errorCode"];
            }
            else
            {
                [resultDict setObject:@(0) forKey:@"errorCode"];
            }
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            UnitySendMessage([observerStr UTF8String], "_OHLPushCallback", [resultStr UTF8String]);
            
        }];
    }
    
    extern void __iosOHLPushCleanAllTags (void *observer)
    {
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        [OHLPush cleanAllTags:^(NSError *error) {
            
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            // action = 3 ，操作 tag
            [resultDict setObject:@3 forKey:@"action"];
            // operation = 3 清空
            [resultDict setObject:@3 forKey:@"operation"];
            if (error)
            {
                [resultDict setObject:@(error.code) forKey:@"errorCode"];
            }
            else
            {
                [resultDict setObject:@(0) forKey:@"errorCode"];
            }
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            UnitySendMessage([observerStr UTF8String], "_OHLPushCallback", [resultStr UTF8String]);
        }];
    }
    
    extern void __iosOHLPushGetAlias (void *observer)
    {
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        [OHLPush getAliasWithResult:^(NSString *alias, NSError *error) {
            
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            // action = 4 ，操作 alias
            [resultDict setObject:@4 forKey:@"action"];
            // operation = 0 获取
            [resultDict setObject:@0 forKey:@"operation"];
            if (error)
            {
                [resultDict setObject:@(error.code) forKey:@"errorCode"];
            }
            else
            {
                if (alias)
                {
                    [resultDict setObject:alias forKey:@"alias"];
                }
                [resultDict setObject:@(0) forKey:@"errorCode"];
            }
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            UnitySendMessage([observerStr UTF8String], "_OHLPushCallback", [resultStr UTF8String]);
        }];
    }
    
    extern void __iosOHLPushSetAlias (void *alias, void *observer)
    {
        NSString *aliasParam = [NSString stringWithCString:alias encoding:NSUTF8StringEncoding];
        
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        [OHLPush setAlias:aliasParam result:^(NSError *error) {
            
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            // action = 4 ，操作 alias
            [resultDict setObject:@4 forKey:@"action"];
            // operation = 1 设置
            [resultDict setObject:@1 forKey:@"operation"];
            if (error)
            {
                [resultDict setObject:@(error.code) forKey:@"errorCode"];
            }
            else
            {
                [resultDict setObject:@(0) forKey:@"errorCode"];
            }
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            UnitySendMessage([observerStr UTF8String], "_OHLPushCallback", [resultStr UTF8String]);
        }];
    }
    
    extern void __iosOHLPushDeleteAlias (void *observer)
    {
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        [OHLPush deleteAlias:^(NSError *error) {
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            // action = 4 ，操作 alias
            [resultDict setObject:@4 forKey:@"action"];
            // operation = 2 删除
            [resultDict setObject:@2 forKey:@"operation"];
            if (error)
            {
                [resultDict setObject:@(error.code) forKey:@"errorCode"];
            }
            else
            {
                [resultDict setObject:@(0) forKey:@"errorCode"];
            }
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            UnitySendMessage([observerStr UTF8String], "_OHLPushCallback", [resultStr UTF8String]);
        }];
    }
    
    extern void __iosOHLPushGetRegistrationID (void *observer)
    {
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        [OHLPush getRegistrationID:^(NSString *registrationID, NSError *error) {
            if (registrationID)
            {
                UnitySendMessage([observerStr UTF8String], "_OHLPushRegIdCallback", [registrationID UTF8String]);
            }
        }];
    }
    
    extern void __iosOHLPushSendMessage (int type, void *content, int space, void *extras, void *observer)
    {
        NSString *contentParam = [NSString stringWithCString:content encoding:NSUTF8StringEncoding];
        
        NSDictionary *extrasDict = nil;
        if (extras)
        {
            NSString *theParam = [NSString stringWithCString:extras encoding:NSUTF8StringEncoding];
            extrasDict = [OHLPushCJson objectFromJSONString:theParam];
        }
        
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        [OHLPush sendMessageWithMessageType:type
                                    content:contentParam
                                      space:@(space)
                                      sound:nil
                    isProductionEnvironment:_iosPro
                                     extras:extrasDict
                                 linkScheme:@""
                                   linkData:@""
                                    coverId:nil
                                     result:^(NSString *workId, NSError *error) {
            
            NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
            
            if (error)
            {
                [resultDict setObject:@(0) forKey:@"action"];
            }
            else
            {
                [resultDict setObject:@(1) forKey:@"action"];
            }
            // 转成 json 字符串
            NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
            UnitySendMessage([observerStr UTF8String], "_OHLPushDemoCallback", [resultStr UTF8String]);
            
        }];
    }
    
    extern void __iosOHLPushSetupUserLan(void *lan, void *observer)
    {
        NSString *userLan = nil;
        if (lan) {
            userLan = [NSString stringWithCString:lan encoding:NSUTF8StringEncoding];
        }
        
        if (userLan && [userLan length]) {
            [OHLPush setUserLanguage:userLan];
        }
    }
    
    OHLPushNotificationConfiguration *__parseNotiConfigHashtable (void *notificationInfo)
    {
        NSString *theParamsStr = [NSString stringWithCString:notificationInfo encoding:NSUTF8StringEncoding];
        NSDictionary *eventParams = [OHLPushCJson objectFromJSONString:theParamsStr];
        
        OHLPushNotificationConfiguration *config = [[OHLPushNotificationConfiguration alloc] init];
        config.types = (OHLPushAuthorizationOptions)[eventParams[@"type"] integerValue];
        return config;
    }
    
    OHLPushNotificationRequest *__parseMessageHashtable (void *messageInfo)
    {
        // 数据转换
        NSString *theParamsStr = [NSString stringWithCString:messageInfo encoding:NSUTF8StringEncoding];
        NSDictionary *eventParams = [OHLPushCJson objectFromJSONString:theParamsStr];
        
        OHLPushNotificationRequest *request = [[OHLPushNotificationRequest alloc] init];
        request.requestIdentifier = eventParams[@"id"];
        
        OHLPushNotification *content = [[OHLPushNotification alloc] init];
        content.title = eventParams[@"title"];
        content.sound = eventParams[@"sound"];
        content.body = eventParams[@"content"];
        content.subTitle = eventParams[@"subTitle"];
        content.badge = [eventParams[@"badge"] integerValue];
        content.userInfo = [OHLPushCJson objectFromJSONString:eventParams[@"extras"]];
        
        request.content = content;
        
        if ([eventParams objectForKey:@"timeStamp"]
            && [eventParams[@"timeStamp"] respondsToSelector:@selector(doubleValue)]) {
            NSTimeInterval time = [eventParams[@"timeStamp"] doubleValue];
            OHLPushNotificationTrigger *trigger = [[OHLPushNotificationTrigger alloc] init];
            if ([OHLPushCDevice versionCompare:@"10.0"] == NSOrderedAscending) {
                NSTimeInterval targetTS = [[NSDate date] timeIntervalSince1970] * 1000 + time;
                trigger.fireDate = [NSDate dateWithTimeIntervalSince1970:targetTS];
            } else {
                trigger.timeInterval = time / 1000.0;
            }
            request.trigger = trigger;
        }
        
        return request;
    }
    
    extern void __iosGetPrivacyPolicy(void *type, void *language, void *observer)
    {
        NSString *observerStr = nil;
        if (observer)
        {
            observerStr = [NSString stringWithCString:observer encoding:NSUTF8StringEncoding];
        }
        
        NSString *typeParam = [NSString stringWithCString:type encoding:NSUTF8StringEncoding];
        NSString *languageParam = [NSString stringWithCString:language encoding:NSUTF8StringEncoding];
        
        [OHLPushC getPrivacyPolicy:typeParam language:languageParam compeletion:^(NSDictionary * _Nullable data, NSError * _Nullable error) {
            if (error == nil)
            {
                NSMutableDictionary *resultDict = [NSMutableDictionary dictionary];
                // action = 5 ，获取隐私协议
                // [resultDict setObject:@5 forKey:@"action"];
                if (error)
                {
                    [resultDict setObject:@(error.code) forKey:@"errorCode"];
                }
                else
                {
                    [resultDict setObject:@(0) forKey:@"errorCode"];
                }
                
                if (data)
                {
                    // 转成 json 字符串
                    NSString *dataStr = [OHLPushCJson jsonStringFromObject:data];
                    [resultDict setObject:dataStr forKey:@"data"];
                }
                // 转成 json 字符串
                NSString *resultStr = [OHLPushCJson jsonStringFromObject:resultDict];
                UnitySendMessage([observerStr UTF8String], "_OHLPushPrivacyPolicyCallback", [resultStr UTF8String]);
            }
        }];
    }
    
    extern void __iosOHLPushSetupDataNode()
    {
        [OHLPush setDataNode:Singapore];
    }
    
#if defined (__cplusplus)
}
#endif

@implementation OHLPushUnity3DBridge

@end
