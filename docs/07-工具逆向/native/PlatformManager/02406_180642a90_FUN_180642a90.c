
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180642a90(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  undefined1 auStack_b8 [32];
  longlong lStack_98;
  longlong lStack_88;
  undefined8 uStack_78;
  ulonglong uStack_28;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  plVar1 = *(longlong **)(param_1 + 0x30);
  lStack_98 = param_1;
  lStack_88 = param_2;
  for (plVar2 = *(longlong **)(param_1 + 0x28); plVar2 != plVar1; plVar2 = plVar2 + 2) {
    if (*(int *)(*plVar2 + 8) <= *(int *)(param_2 + 0x10)) {
      (**(code **)(*(longlong *)*plVar2 + 8))((longlong *)*plVar2,param_2);
    }
  }
  if ((*(int *)(param_1 + 0x44) <= *(int *)(param_2 + 0x10)) && (*(int *)(param_2 + 0x10) != 6)) {
    FUN_180642b50(param_1);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_b8);
  return;
}

