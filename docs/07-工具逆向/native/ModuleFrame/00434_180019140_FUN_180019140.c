
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180019140(longlong *param_1)

{
  uint *puVar1;
  undefined1 uVar2;
  uint uVar3;
  int iVar4;
  ulonglong uVar5;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  uint uStack_84;
  undefined4 local_80;
  undefined8 local_78;
  uint local_70;
  undefined4 local_68;
  longlong local_60;
  ulonglong uStack_58;
  ulonglong local_50;
  longlong local_48;
  ulonglong uStack_40;
  undefined1 local_38;
  ulonglong local_30;
  undefined8 local_28;
  undefined4 local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  uVar5 = 0;
  uVar3 = *(uint *)(param_1 + 2) | 1;
  local_68 = 0;
  iVar4 = 0x1f;
  if (uVar3 != 0) {
    for (; uVar3 >> iVar4 == 0; iVar4 = iVar4 + -1) {
    }
  }
  uVar3 = (uint)((iVar4 + 1) * 0x4d1) >> 0xc;
  iVar4 = uVar3 - (*(uint *)(param_1 + 2) < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar3 * 4));
  uVar2 = FUN_18001ca10(*(undefined8 *)(*param_1 + 8));
  uStack_58 = (ulonglong)*(uint *)(param_1 + 3);
  local_80 = CONCAT31(local_80._1_3_,uVar2);
  local_88 = (undefined4)param_1[2];
  local_60 = (longlong)param_1 + 0x14;
  puVar1 = (uint *)param_1[1];
  local_70 = puVar1[2];
  local_38 = (undefined1)puVar1[1];
  uStack_84 = iVar4 / 3 + iVar4 + 1;
  local_50 = uStack_84 + uStack_58;
  if (local_70 == 4) {
    uVar3 = *puVar1;
    if (local_50 < uVar3) {
      uVar5 = uVar3 - local_50;
      local_50 = (ulonglong)uVar3;
    }
  }
  else {
    uVar3 = puVar1[3];
    if ((int)uStack_84 < (int)uVar3) {
      local_50 = uStack_58 + uVar3;
      local_38 = 0x30;
      uVar5 = (ulonglong)(uVar3 - uStack_84);
    }
  }
  local_78 = *(undefined8 *)puVar1;
  if (local_70 == 0) {
    local_70 = 2;
  }
  local_28 = CONCAT44(uStack_84,local_88);
  local_20 = local_80;
  local_48 = local_60;
  uStack_40 = uStack_58;
  local_30 = uVar5;
  FUN_180018fb0(*param_1,&local_78,&local_50);
  return;
}

