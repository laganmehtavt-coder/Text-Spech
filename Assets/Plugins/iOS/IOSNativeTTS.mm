#import <AVFoundation/AVFoundation.h>

extern "C" {
    void _SpeakInIOS(const char* text) {
        NSString *message = [NSString stringWithUTF8String:text];
        
        AVSpeechUtterance *utterance = [AVSpeechUtterance speechUtteranceWithString:message];
        utterance.rate = 0.5; // Normal speed
        utterance.voice = [AVSpeechSynthesisVoice voiceWithLanguage:@"en-US"];
        
        // Static synthesizer taaki memory se delete na ho bolte waqt
        static AVSpeechSynthesizer *synth = nil;
        if (synth == nil) {
            synth = [[AVSpeechSynthesizer alloc] init];
        }
        
        [synth speakUtterance:utterance];
    }
}