
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180741380(undefined8 param_1,undefined4 *param_2,longlong *param_3,undefined8 param_4)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_228 [32];
  undefined4 uStack_208;
  int iStack_1f8;
  uint auStack_1f4 [3];
  undefined4 uStack_1e8;
  undefined8 uStack_1e4;
  undefined4 uStack_1dc;
  undefined4 uStack_1d8;
  undefined4 uStack_1d4;
  undefined4 uStack_1d0;
  undefined4 uStack_1cc;
  undefined4 uStack_1c8;
  undefined1 uStack_48;
  undefined8 uStack_47;
  undefined4 uStack_3f;
  undefined2 uStack_3b;
  undefined1 uStack_39;
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_228;
  iStack_1f8 = 0;
  func_0x000180746610(&uStack_1e4,0,0x19c);
  uStack_1d4 = *param_2;
  uStack_1d0 = param_2[1];
  uStack_1cc = param_2[2];
  uStack_1c8 = param_2[3];
  uStack_1e8 = 0x1a0;
  uStack_1e4 = 200000000;
  uStack_1dc = 0;
  uStack_1d8 = 8;
  iVar1 = FUN_18024a660(&uStack_1e8,3,&iStack_1f8,0);
  if (iVar1 == 0) {
    auStack_1f4[0] = 0;
    iVar1 = FUN_18026e7d0(iStack_1f8,1,auStack_1f4);
    if (iVar1 == 0) {
      if (0xf < auStack_1f4[0]) {
        uStack_48 = 0;
        uStack_47 = 0;
        uStack_3f = 0;
        uStack_3b = 0;
        uStack_39 = 0;
        uStack_208 = 0x10;
        iVar1 = FUN_1802712b0(iStack_1f8,1,&uStack_48,0);
        if (iVar1 == 0) {
          iVar1 = FUN_18026d5f0(iStack_1f8,&uStack_48,param_3,0x10);
          if (iVar1 == 0) {
            lVar2 = *param_3 - lRam00000001808521e8;
            if (lVar2 == 0) {
              lVar2 = param_3[1] - lRam00000001808521f0;
            }
            *(bool *)param_4 = lVar2 == 0;
          }
          else {
            FUN_180740a70(param_1,iVar1);
          }
        }
        else {
          FUN_180740a70(param_1,iVar1);
        }
      }
    }
    else {
      FUN_180740a70(param_1,iVar1);
    }
  }
  else {
    FUN_180740a70(param_1,iVar1);
  }
  if (iStack_1f8 != 0) {
    FUN_180266d00();
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_228);
  return;
}

