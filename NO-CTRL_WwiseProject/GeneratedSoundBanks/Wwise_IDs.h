/////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Audiokinetic Wwise generated include file. Do not edit.
//
/////////////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __WWISE_IDS_H__
#define __WWISE_IDS_H__

#include <AK/SoundEngine/Common/AkTypes.h>

namespace AK
{
    namespace EVENTS
    {
        static const AkUniqueID JUMP = 3833651337U;
        static const AkUniqueID PLAY_AMBIENCE = 278617630U;
        static const AkUniqueID PLAY_BOX_BREAK = 3331416737U;
        static const AkUniqueID PLAY_ELECTRICFENCE_HIT = 2794716800U;
        static const AkUniqueID PLAY_ELECTRICFENCE_LOOP = 595894711U;
        static const AkUniqueID PLAY_MUSIC = 2932040671U;
        static const AkUniqueID PLAY_ROBOT_DASH = 4067620897U;
        static const AkUniqueID PLAY_ROBOT_JUMP = 1663612553U;
        static const AkUniqueID PLAY_ROBOT_SLIDE = 1039287616U;
        static const AkUniqueID PLAY_ROBOT_SPARKS = 741549631U;
        static const AkUniqueID PLAY_ROBOT_STEP = 2746036767U;
        static const AkUniqueID PLAY_TRAIN_APPROACH = 3010725655U;
        static const AkUniqueID PLAY_TRAIN_HIT = 237193498U;
        static const AkUniqueID PLAY_UI_CONTROLSCHANGE = 913931305U;
        static const AkUniqueID PLAY_UI_NEGATIVE = 2519795238U;
        static const AkUniqueID PLAY_UI_POSITIVE = 1098125654U;
        static const AkUniqueID PLAY_VISOR_BROKEN = 3847966365U;
        static const AkUniqueID STOP_AMBIENCE = 2477713992U;
        static const AkUniqueID STOP_MUSIC = 2837384057U;
    } // namespace EVENTS

    namespace STATES
    {
        namespace GAMESTATE
        {
            static const AkUniqueID GROUP = 4091656514U;

            namespace STATE
            {
                static const AkUniqueID GAMEOVER = 4158285989U;
                static const AkUniqueID GAMEPLAY = 89505537U;
                static const AkUniqueID MENU = 2607556080U;
                static const AkUniqueID NONE = 748895195U;
                static const AkUniqueID PAUSED = 319258907U;
                static const AkUniqueID VICTORY = 2716678721U;
            } // namespace STATE
        } // namespace GAMESTATE

        namespace HACK
        {
            static const AkUniqueID GROUP = 3885081030U;

            namespace STATE
            {
                static const AkUniqueID NONE = 748895195U;
                static const AkUniqueID NORMAL = 1160234136U;
                static const AkUniqueID QTE = 963973023U;
            } // namespace STATE
        } // namespace HACK

        namespace LEVEL
        {
            static const AkUniqueID GROUP = 2782712965U;

            namespace STATE
            {
                static const AkUniqueID NIVEL1 = 409685056U;
                static const AkUniqueID NIVEL2 = 409685059U;
                static const AkUniqueID NIVEL3 = 409685058U;
                static const AkUniqueID NONE = 748895195U;
            } // namespace STATE
        } // namespace LEVEL

    } // namespace STATES

    namespace BUSSES
    {
        static const AkUniqueID AMBIENCE = 85412153U;
        static const AkUniqueID MAIN_AUDIO_BUS = 2246998526U;
        static const AkUniqueID MUSIC = 3991942870U;
        static const AkUniqueID SFX = 393239870U;
        static const AkUniqueID UI = 1551306167U;
    } // namespace BUSSES

    namespace AUX_BUSSES
    {
        static const AkUniqueID AUX_REVERB_AMB = 3704616357U;
        static const AkUniqueID AUX_REVERB_MUSIC = 1911540104U;
    } // namespace AUX_BUSSES

    namespace AUDIO_DEVICES
    {
        static const AkUniqueID NO_OUTPUT = 2317455096U;
        static const AkUniqueID SYSTEM = 3859886410U;
    } // namespace AUDIO_DEVICES

}// namespace AK

#endif // __WWISE_IDS_H__
