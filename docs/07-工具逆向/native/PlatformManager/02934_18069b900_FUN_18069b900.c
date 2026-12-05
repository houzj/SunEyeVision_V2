
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069b900(undefined8 param_1,undefined8 *param_2,byte *param_3,int param_4)

{
  bool bVar1;
  byte bVar2;
  int iVar3;
  int iVar4;
  byte *pbVar5;
  int iVar6;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined8 uStack_50;
  undefined1 uStack_48;
  undefined7 uStack_47;
  longlong lStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  iVar3 = 0;
  uStack_58 = 0;
  uStack_30 = 0xf;
  lStack_38 = 0;
  uStack_48 = 0;
  FUN_180577de0(&uStack_48,&UNK_1807c90ad,0);
  if ((param_3 != (byte *)0x0) && (0 < param_4)) {
    bVar1 = false;
    bVar2 = *param_3;
    if (bVar2 != 0) {
      pbVar5 = param_3;
      iVar4 = iVar3;
      iVar6 = iVar3;
      do {
        if ((bVar2 & 0xc0) != 0x80) {
          if (bVar1) break;
          iVar3 = iVar4 + 1;
          iVar4 = iVar3;
          bVar1 = false;
          if (iVar3 == param_4) {
            bVar1 = true;
          }
        }
        iVar6 = iVar6 + 1;
        pbVar5 = pbVar5 + 1;
        bVar2 = *pbVar5;
      } while (bVar2 != 0);
      if (0 < iVar3) {
        FUN_180577de0(&uStack_48,param_3,(longlong)iVar6);
        param_2[3] = 0xf;
        param_2[2] = 0;
        *(undefined1 *)param_2 = 0;
        if (uStack_30 < 0x10) {
          if (lStack_38 != -1) {
            memmove(param_2,&uStack_48);
          }
        }
        else {
          *param_2 = CONCAT71(uStack_47,uStack_48);
        }
        param_2[2] = lStack_38;
        param_2[3] = uStack_30;
        goto code_r0x00018069ba60;
      }
    }
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  if (uStack_30 < 0x10) {
    if (lStack_38 != -1) {
      memmove(param_2,&uStack_48);
    }
  }
  else {
    *param_2 = CONCAT71(uStack_47,uStack_48);
  }
  param_2[2] = lStack_38;
  param_2[3] = uStack_30;
code_r0x00018069ba60:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  return;
}

