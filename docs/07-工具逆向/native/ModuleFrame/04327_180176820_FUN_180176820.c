
undefined8 FUN_180176820(longlong param_1,undefined8 *param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  ulonglong *puVar3;
  longlong *plVar4;
  longlong local_res8;
  longlong local_28;
  undefined8 *local_20;
  undefined1 local_18 [8];
  char local_10;
  
  local_28 = *param_2;
  if (0xf < *(ulonglong *)(local_28 + 0x18)) {
    local_28 = *(longlong *)local_28;
  }
  local_20 = param_2;
  FUN_180171db0(param_1 + 0x178,local_18,&local_28,DAT_1802b1584);
  if (local_10 == '\0') {
    return 0;
  }
  plVar4 = (longlong *)*param_2;
  if (0xf < (ulonglong)plVar4[3]) {
    plVar4 = (longlong *)*plVar4;
  }
  puVar3 = (ulonglong *)(param_1 + 0x1f8);
  plVar1 = *(longlong **)(param_1 + 0x200);
  local_res8 = (longlong)plVar4;
  if ((&local_res8 < plVar1) && (plVar2 = (longlong *)*puVar3, plVar2 <= &local_res8)) {
    if (plVar1 == *(longlong **)(param_1 + 0x208)) {
      FUN_18018fd00(puVar3,1);
    }
    if (*(undefined8 **)(param_1 + 0x200) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x200) =
           *(undefined8 *)(*puVar3 + ((longlong)&local_res8 - (longlong)plVar2 >> 3) * 8);
      *(longlong *)(param_1 + 0x200) = *(longlong *)(param_1 + 0x200) + 8;
      return 1;
    }
  }
  else {
    if (plVar1 == *(longlong **)(param_1 + 0x208)) {
      FUN_18018fd00(puVar3,1);
    }
    if (*(longlong **)(param_1 + 0x200) != (longlong *)0x0) {
      **(longlong **)(param_1 + 0x200) = (longlong)plVar4;
    }
  }
  *(longlong *)(param_1 + 0x200) = *(longlong *)(param_1 + 0x200) + 8;
  return 1;
}

