
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001a600(longlong *param_1)

{
  uint *puVar1;
  longlong lVar2;
  undefined1 uVar3;
  ulonglong uVar4;
  uint uVar5;
  int iVar6;
  ulonglong uVar7;
  undefined1 auStack_a8 [32];
  undefined8 local_88;
  uint uStack_80;
  undefined4 uStack_7c;
  undefined4 local_78;
  undefined8 local_70;
  uint local_68;
  longlong *local_60;
  ulonglong uStack_58;
  ulonglong local_50;
  longlong *local_48;
  ulonglong uStack_40;
  undefined1 local_38;
  ulonglong local_30;
  undefined4 local_28;
  undefined4 uStack_24;
  uint uStack_20;
  undefined4 uStack_1c;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  uVar7 = 0;
  uVar4 = param_1[2] | 1;
  local_78 = 0;
  lVar2 = 0x3f;
  if (uVar4 != 0) {
    for (; uVar4 >> lVar2 == 0; lVar2 = lVar2 + -1) {
    }
  }
  uVar5 = (uint)(((int)lVar2 + 1) * 0x4d1) >> 0xc;
  iVar6 = uVar5 - ((ulonglong)param_1[2] < *(ulonglong *)(&DAT_18021ce40 + (ulonglong)uVar5 * 8));
  uVar3 = FUN_18001ca10(*(undefined8 *)(*param_1 + 8));
  uStack_58 = (ulonglong)*(uint *)((longlong)param_1 + 0x1c);
  uStack_7c = CONCAT31(uStack_7c._1_3_,uVar3);
  lVar2 = param_1[2];
  local_60 = param_1 + 3;
  puVar1 = (uint *)param_1[1];
  local_68 = puVar1[2];
  local_38 = (undefined1)puVar1[1];
  uStack_80 = iVar6 / 3 + iVar6 + 1;
  local_50 = uStack_80 + uStack_58;
  if (local_68 == 4) {
    uVar5 = *puVar1;
    if (local_50 < uVar5) {
      uVar7 = uVar5 - local_50;
      local_50 = (ulonglong)uVar5;
    }
  }
  else {
    uVar5 = puVar1[3];
    if ((int)uStack_80 < (int)uVar5) {
      local_50 = uStack_58 + uVar5;
      local_38 = 0x30;
      uVar7 = (ulonglong)(uVar5 - uStack_80);
    }
  }
  local_70 = *(undefined8 *)puVar1;
  if (local_68 == 0) {
    local_68 = 2;
  }
  local_88._0_4_ = (undefined4)lVar2;
  local_88._4_4_ = (undefined4)((ulonglong)lVar2 >> 0x20);
  local_28 = (undefined4)local_88;
  uStack_24 = local_88._4_4_;
  uStack_1c = uStack_7c;
  local_88 = lVar2;
  local_48 = local_60;
  uStack_40 = uStack_58;
  local_30 = uVar7;
  uStack_20 = uStack_80;
  FUN_18001a470(*param_1,&local_70,&local_50);
  return;
}

