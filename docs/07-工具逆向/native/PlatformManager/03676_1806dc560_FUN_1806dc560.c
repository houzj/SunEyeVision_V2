
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dc560(longlong param_1,longlong param_2,undefined4 param_3)

{
  char cVar1;
  longlong *plVar2;
  undefined1 auStack_148 [32];
  longlong lStack_128;
  undefined8 *puStack_120;
  undefined8 uStack_118;
  undefined1 auStack_108 [24];
  undefined8 *puStack_f0;
  ulonglong uStack_28;
  
  uStack_118 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  if (*(longlong *)(param_1 + 8) != 0) {
    FUN_180706c70(auStack_108);
    cVar1 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))
                      (*(longlong **)(param_1 + 8),*(undefined8 *)(param_2 + 8),param_3,auStack_108)
    ;
    if (cVar1 != '\0') {
      if (0xf < (ulonglong)puStack_f0[3]) {
        puStack_f0 = (undefined8 *)*puStack_f0;
      }
      plVar2 = (longlong *)(*(longlong *)(param_1 + 0x20) + 0x178);
      puStack_120 = puStack_f0;
      FUN_1806e3900(plVar2,&lStack_128,&puStack_120);
      if ((lStack_128 == *plVar2) || (*(longlong *)(lStack_128 + 0x18) == 0)) {
        FUN_1806cbcc0(param_1,auStack_108);
      }
    }
    FUN_1807070b0(auStack_108);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_148);
  return;
}

