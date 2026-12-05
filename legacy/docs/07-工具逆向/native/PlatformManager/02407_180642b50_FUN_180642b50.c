
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180642b50(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 auStack_68 [32];
  longlong lStack_48;
  undefined8 uStack_40;
  ulonglong uStack_10;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  lStack_48 = param_1;
  for (puVar2 = *(undefined8 **)(param_1 + 0x28); puVar2 != puVar1; puVar2 = puVar2 + 2) {
    (**(code **)(*(longlong *)*puVar2 + 0x10))();
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

