
void FUN_180019830(undefined8 *param_1)

{
  ulonglong uVar1;
  uint *puVar2;
  longlong lVar3;
  uint uVar4;
  undefined8 local_78;
  uint local_70;
  undefined8 *local_68;
  ulonglong uStack_60;
  undefined8 local_58;
  uint uStack_50;
  ulonglong local_48;
  undefined8 *local_40;
  ulonglong uStack_38;
  undefined1 local_30;
  ulonglong local_28;
  undefined4 local_20;
  undefined4 uStack_1c;
  uint uStack_18;
  
  uVar1 = param_1[2];
  local_28 = 0;
  lVar3 = 0x3f;
  if ((uVar1 | 1) != 0) {
    for (; (uVar1 | 1) >> lVar3 == 0; lVar3 = lVar3 + -1) {
    }
  }
  local_68 = param_1 + 3;
  uVar4 = (uint)(((int)lVar3 + 1) * 0x4d1) >> 0xc;
  uStack_60 = (ulonglong)*(uint *)((longlong)param_1 + 0x1c);
  puVar2 = (uint *)param_1[1];
  local_30 = (undefined1)puVar2[1];
  uStack_50 = (uVar4 - (uVar1 < *(ulonglong *)(&DAT_18021ce40 + (ulonglong)uVar4 * 8))) + 1;
  local_48 = uStack_50 + uStack_60;
  if (puVar2[2] == 4) {
    uVar4 = *puVar2;
    if (local_48 < uVar4) {
      local_28 = uVar4 - local_48;
      local_48 = (ulonglong)uVar4;
    }
  }
  else {
    uVar4 = puVar2[3];
    if ((int)uStack_50 < (int)uVar4) {
      local_48 = uStack_60 + uVar4;
      local_30 = 0x30;
      local_28 = (ulonglong)(uVar4 - uStack_50);
    }
  }
  local_78 = *(undefined8 *)puVar2;
  local_70 = puVar2[2];
  if (local_70 == 0) {
    local_70 = 2;
  }
  local_58._0_4_ = (undefined4)uVar1;
  local_58._4_4_ = (undefined4)(uVar1 >> 0x20);
  local_20 = (undefined4)local_58;
  uStack_1c = local_58._4_4_;
  local_58 = uVar1;
  local_40 = local_68;
  uStack_38 = uStack_60;
  uStack_18 = uStack_50;
  FUN_180019670(*param_1,&local_78,&local_48);
  return;
}

