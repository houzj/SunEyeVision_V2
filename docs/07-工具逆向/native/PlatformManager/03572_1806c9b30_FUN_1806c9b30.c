
undefined8 FUN_1806c9b30(longlong param_1,undefined8 *param_2,undefined4 *param_3)

{
  undefined8 **ppuVar1;
  undefined8 **ppuVar2;
  ulonglong *puVar3;
  undefined8 *puStackX_8;
  undefined1 auStack_38 [8];
  char cStack_30;
  undefined8 *puStack_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  
  puStack_28 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puStack_28 = (undefined8 *)*param_2;
  }
  uStack_20 = *param_3;
  uStack_1c = param_3[1];
  uStack_18 = param_3[2];
  uStack_14 = param_3[3];
  FUN_1806c3e60(param_1 + 0x138,auStack_38,&puStack_28,uRam000000018085cdcc);
  if (cStack_30 == '\0') {
    return 0;
  }
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  puVar3 = (ulonglong *)(param_1 + 0x1e0);
  ppuVar1 = *(undefined8 ***)(param_1 + 0x1e8);
  puStackX_8 = param_2;
  if ((&puStackX_8 < ppuVar1) && (ppuVar2 = (undefined8 **)*puVar3, ppuVar2 <= &puStackX_8)) {
    if (ppuVar1 == *(undefined8 ***)(param_1 + 0x1f0)) {
      FUN_1806e2400(puVar3,1);
    }
    if (*(undefined8 **)(param_1 + 0x1e8) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x1e8) =
           *(undefined8 *)(*puVar3 + ((longlong)&puStackX_8 - (longlong)ppuVar2 >> 3) * 8);
      *(longlong *)(param_1 + 0x1e8) = *(longlong *)(param_1 + 0x1e8) + 8;
      return 1;
    }
  }
  else {
    if (ppuVar1 == *(undefined8 ***)(param_1 + 0x1f0)) {
      FUN_1806e2400(puVar3,1);
    }
    if (*(undefined8 **)(param_1 + 0x1e8) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x1e8) = param_2;
    }
  }
  *(longlong *)(param_1 + 0x1e8) = *(longlong *)(param_1 + 0x1e8) + 8;
  return 1;
}

