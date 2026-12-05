
void FUN_1800186d0(undefined8 *param_1)

{
  uint *puVar1;
  uint uVar2;
  uint uVar3;
  undefined8 local_78;
  uint local_70;
  longlong local_68;
  ulonglong uStack_60;
  undefined8 local_58;
  uint uStack_50;
  ulonglong local_48;
  longlong local_40;
  ulonglong uStack_38;
  undefined1 local_30;
  ulonglong local_28;
  undefined4 local_20;
  undefined4 uStack_1c;
  uint uStack_18;
  
  if ((*(byte *)(param_1[1] + 0x10) & 8) != 0) {
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) = 0x30;
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) =
         *(undefined1 *)(param_1[1] + 0x11);
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
  }
  local_28 = 0;
  local_48 = local_28;
  uVar3 = *(uint *)(param_1 + 2);
  do {
    uStack_50 = (int)local_48 + 1;
    local_48 = (ulonglong)uStack_50;
    uVar2 = uVar3 >> 4;
    uVar3 = uVar3 >> 4;
  } while (uVar2 != 0);
  puVar1 = (uint *)param_1[1];
  uStack_60 = (ulonglong)*(uint *)(param_1 + 3);
  local_30 = (undefined1)puVar1[1];
  local_68 = (longlong)param_1 + 0x14;
  local_48 = local_48 + uStack_60;
  if (puVar1[2] == 4) {
    uVar3 = *puVar1;
    if (local_48 < uVar3) {
      local_28 = uVar3 - local_48;
      local_48 = (ulonglong)uVar3;
    }
  }
  else {
    uVar3 = puVar1[3];
    if ((int)uStack_50 < (int)uVar3) {
      local_48 = uStack_60 + uVar3;
      local_30 = 0x30;
      local_28 = (ulonglong)(uVar3 - uStack_50);
    }
  }
  local_78 = *(undefined8 *)puVar1;
  local_70 = puVar1[2];
  if (local_70 == 0) {
    local_70 = 2;
  }
  local_58._0_4_ = SUB84(param_1,0);
  local_58._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
  local_20 = (undefined4)local_58;
  uStack_1c = local_58._4_4_;
  local_58 = param_1;
  local_40 = local_68;
  uStack_38 = uStack_60;
  uStack_18 = uStack_50;
  FUN_180018570(*param_1,&local_78,&local_48);
  return;
}

