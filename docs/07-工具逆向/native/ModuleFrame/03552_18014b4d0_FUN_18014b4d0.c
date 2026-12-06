
void FUN_18014b4d0(undefined8 *param_1)

{
  uint uVar1;
  uint uVar2;
  uint *puVar3;
  int iVar4;
  uint uVar5;
  undefined8 local_58;
  uint local_50;
  longlong local_48;
  ulonglong uStack_40;
  ulonglong local_38;
  longlong local_30;
  uint uStack_28;
  undefined4 uStack_24;
  undefined2 local_20;
  ulonglong local_18;
  undefined8 local_10;
  
  uVar1 = *(uint *)(param_1 + 2);
  local_18 = 0;
  iVar4 = 0x1f;
  if ((uVar1 | 1) != 0) {
    for (; (uVar1 | 1) >> iVar4 == 0; iVar4 = iVar4 + -1) {
    }
  }
  local_48 = (longlong)param_1 + 0x14;
  uVar5 = (uint)((iVar4 + 1) * 0x4d1) >> 0xc;
  uStack_28 = *(uint *)(param_1 + 3);
  uStack_40 = (ulonglong)uStack_28;
  puVar3 = (uint *)param_1[1];
  local_50 = puVar3[2];
  local_20 = (undefined2)puVar3[1];
  uVar5 = (uVar5 - (uVar1 < *(uint *)(&DAT_18021cd88 + (ulonglong)uVar5 * 4))) + 1;
  local_38 = uVar5 + uStack_40;
  if (local_50 == 4) {
    uVar2 = *puVar3;
    if (local_38 < uVar2) {
      local_18 = uVar2 - local_38;
      local_38 = (ulonglong)uVar2;
    }
  }
  else {
    uVar2 = puVar3[3];
    if ((int)uVar5 < (int)uVar2) {
      local_38 = uStack_40 + uVar2;
      local_20 = 0x30;
      local_18 = (ulonglong)(uVar2 - uVar5);
    }
  }
  local_58 = *(undefined8 *)puVar3;
  if (local_50 == 0) {
    local_50 = 2;
  }
  local_10 = CONCAT44(uVar5,uVar1);
  uStack_24 = 0;
  local_30 = local_48;
  FUN_18014b320(*param_1,&local_58,&local_38);
  return;
}

