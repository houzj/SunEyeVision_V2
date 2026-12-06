
undefined8 FUN_180177870(longlong param_1,undefined8 *param_2,undefined4 *param_3)

{
  undefined8 **ppuVar1;
  undefined8 **ppuVar2;
  ulonglong *puVar3;
  undefined8 *local_res8;
  undefined1 local_38 [8];
  char local_30;
  undefined8 *local_28;
  undefined4 local_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  
  local_28 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    local_28 = (undefined8 *)*param_2;
  }
  local_20 = *param_3;
  uStack_1c = param_3[1];
  uStack_18 = param_3[2];
  uStack_14 = param_3[3];
  FUN_180171fa0(param_1 + 0x138,local_38,&local_28,DAT_1802b1584);
  if (local_30 == '\0') {
    return 0;
  }
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  puVar3 = (ulonglong *)(param_1 + 0x1e0);
  ppuVar1 = *(undefined8 ***)(param_1 + 0x1e8);
  local_res8 = param_2;
  if ((&local_res8 < ppuVar1) && (ppuVar2 = (undefined8 **)*puVar3, ppuVar2 <= &local_res8)) {
    if (ppuVar1 == *(undefined8 ***)(param_1 + 0x1f0)) {
      FUN_18018fd00(puVar3,1);
    }
    if (*(undefined8 **)(param_1 + 0x1e8) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x1e8) =
           *(undefined8 *)(*puVar3 + ((longlong)&local_res8 - (longlong)ppuVar2 >> 3) * 8);
      *(longlong *)(param_1 + 0x1e8) = *(longlong *)(param_1 + 0x1e8) + 8;
      return 1;
    }
  }
  else {
    if (ppuVar1 == *(undefined8 ***)(param_1 + 0x1f0)) {
      FUN_18018fd00(puVar3,1);
    }
    if (*(undefined8 **)(param_1 + 0x1e8) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x1e8) = param_2;
    }
  }
  *(longlong *)(param_1 + 0x1e8) = *(longlong *)(param_1 + 0x1e8) + 8;
  return 1;
}

