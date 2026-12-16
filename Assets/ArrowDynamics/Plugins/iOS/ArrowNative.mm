// Small native bridge for iOS: Taptic Engine feedback and the system share sheet.
#import <UIKit/UIKit.h>

extern UIViewController* UnityGetGLViewController();

extern "C" {

// style: 0 light, 1 medium, 2 heavy, 3 success, 4 failure (matches Game.Haptic).
void _ArrowHaptic(int style)
{
    dispatch_async(dispatch_get_main_queue(), ^{
        if (style == 3 || style == 4) {
            UINotificationFeedbackGenerator* g = [[UINotificationFeedbackGenerator alloc] init];
            [g prepare];
            [g notificationOccurred:(style == 3 ? UINotificationFeedbackTypeSuccess : UINotificationFeedbackTypeError)];
            return;
        }
        UIImpactFeedbackStyle s = style == 0 ? UIImpactFeedbackStyleLight : (style == 1 ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleHeavy);
        UIImpactFeedbackGenerator* g = [[UIImpactFeedbackGenerator alloc] initWithStyle:s];
        [g prepare];
        [g impactOccurred];
    });
}

void _ArrowShare(const char* path, const char* text)
{
    NSString* p = [NSString stringWithUTF8String:path];
    NSString* t = [NSString stringWithUTF8String:text];
    dispatch_async(dispatch_get_main_queue(), ^{
        NSURL* url = [NSURL fileURLWithPath:p];
        UIActivityViewController* vc = [[UIActivityViewController alloc] initWithActivityItems:@[t, url] applicationActivities:nil];
        UIViewController* root = UnityGetGLViewController();
        // iPad presents the sheet as a popover, which needs an anchor.
        vc.popoverPresentationController.sourceView = root.view;
        vc.popoverPresentationController.sourceRect = CGRectMake(root.view.bounds.size.width / 2, root.view.bounds.size.height / 2, 1, 1);
        vc.popoverPresentationController.permittedArrowDirections = 0;
        [root presentViewController:vc animated:YES completion:nil];
    });
}

}
