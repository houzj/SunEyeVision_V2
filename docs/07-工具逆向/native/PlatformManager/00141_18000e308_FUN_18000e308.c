
ulonglong FUN_18000e308(undefined8 param_1,int param_2,int *param_3,longlong param_4)

{
  byte bVar1;
  uint uVar2;
  ulonglong uVar3;
  uint *puVar4;
  int iVar5;
  uint uVar6;
  undefined1 auStack_28 [32];
  
  if (param_2 < 1) {
    uVar2 = FUN_18000dce4(param_1,param_3);
    uVar3 = (ulonglong)uVar2;
    if (param_4 != 0) {
      func_0x000180012004(param_4);
    }
  }
  else {
    uVar3 = FUN_18000f16c(auStack_28);
    if ((int)uVar3 == 0) {
      if (param_4 != 0) {
        uVar2 = FUN_18000fe00(param_1,param_2,auStack_28);
        if (uVar2 != 0) {
          FUN_18000db54(auStack_28);
          return (ulonglong)uVar2;
        }
      }
      uVar2 = FUN_18000dce4(param_1,param_3);
      uVar3 = (ulonglong)uVar2;
      if (uVar2 == 0) {
        if (0x1b < param_2) {
          func_0x000180010e14(param_3,param_2 / 0x1c);
        }
        if (param_2 % 0x1c != 0) {
          bVar1 = (byte)(param_2 % 0x1c);
          uVar2 = 0;
          iVar5 = *param_3 + -1;
          puVar4 = (uint *)(*(longlong *)(param_3 + 4) + (longlong)iVar5 * 4);
          for (; -1 < iVar5; iVar5 = iVar5 + -1) {
            uVar6 = uVar2 << (0x1c - bVar1 & 0x1f);
            uVar2 = *puVar4 & (1 << (bVar1 & 0x1f)) - 1U;
            *puVar4 = *puVar4 >> (bVar1 & 0x1f) | uVar6;
            puVar4 = puVar4 + -1;
          }
        }
        func_0x00018000db28(param_3);
        if (param_4 != 0) {
          func_0x00018000e82c(auStack_28,param_4);
        }
        uVar3 = 0;
      }
      FUN_18000db54(auStack_28);
    }
  }
  return uVar3;
}

