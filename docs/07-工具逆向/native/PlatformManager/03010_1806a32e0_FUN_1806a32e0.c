
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a32e0(longlong *param_1,int param_2,undefined8 param_3,undefined4 param_4,
                  undefined4 param_5,undefined4 param_6,undefined4 param_7)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  int iStack_50;
  undefined4 auStack_48 [2];
  undefined8 uStack_40;
  undefined8 uStack_38;
  ulonglong uStack_30;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  *(undefined4 *)(param_1 + 0x44) = param_5;
  *(undefined4 *)((longlong)param_1 + 0x2a4) = param_6;
  *(undefined4 *)(param_1 + 0x4c) = param_4;
  *(undefined4 *)(param_1 + 0x55) = param_7;
  (**(code **)(*param_1 + 0xe8))();
  uStack_40 = 0;
  uStack_38 = 0;
  _snprintf(&uStack_40,0xf,&UNK_1807c90b0);
  auStack_48[0] = 3;
  (**(code **)(*param_1 + 0x70))(param_1,auStack_48,&uStack_40);
  if (param_2 < 0) {
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar4 = plRam0000000180879370;
    lVar5 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar5 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      if (iVar3 < 5) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        uStack_58 = 0x30;
        iStack_50 = param_2;
        FUN_18057a4b0(0x180879360,4,&UNK_1807e58e8,&UNK_1807e58d0);
      }
    }
    (**(code **)(*param_1 + 0x48))(param_1);
  }
  else {
    *(int *)(param_1 + 10) = param_2;
    lVar5 = func_0x000180577f10(param_3);
    lVar6 = -1;
    do {
      lVar6 = lVar6 + 1;
    } while (*(char *)(lVar5 + lVar6) != '\0');
    (**(code **)(*param_1 + 0xf8))(param_1,lVar5,lVar6);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_78);
  return;
}

