
undefined8 FUN_1806c8ae0(longlong param_1,undefined8 *param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  ulonglong *puVar3;
  longlong *plVar4;
  longlong lStackX_8;
  longlong lStack_28;
  undefined8 *puStack_20;
  undefined1 auStack_18 [8];
  char cStack_10;
  
  lStack_28 = *param_2;
  if (0xf < *(ulonglong *)(lStack_28 + 0x18)) {
    lStack_28 = *(longlong *)lStack_28;
  }
  puStack_20 = param_2;
  FUN_1806c3c70(param_1 + 0x178,auStack_18,&lStack_28,uRam000000018085cdcc);
  if (cStack_10 == '\0') {
    return 0;
  }
  plVar4 = (longlong *)*param_2;
  if (0xf < (ulonglong)plVar4[3]) {
    plVar4 = (longlong *)*plVar4;
  }
  puVar3 = (ulonglong *)(param_1 + 0x1f8);
  plVar1 = *(longlong **)(param_1 + 0x200);
  lStackX_8 = (longlong)plVar4;
  if ((&lStackX_8 < plVar1) && (plVar2 = (longlong *)*puVar3, plVar2 <= &lStackX_8)) {
    if (plVar1 == *(longlong **)(param_1 + 0x208)) {
      FUN_1806e2400(puVar3,1);
    }
    if (*(undefined8 **)(param_1 + 0x200) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x200) =
           *(undefined8 *)(*puVar3 + ((longlong)&lStackX_8 - (longlong)plVar2 >> 3) * 8);
      *(longlong *)(param_1 + 0x200) = *(longlong *)(param_1 + 0x200) + 8;
      return 1;
    }
  }
  else {
    if (plVar1 == *(longlong **)(param_1 + 0x208)) {
      FUN_1806e2400(puVar3,1);
    }
    if (*(longlong **)(param_1 + 0x200) != (longlong *)0x0) {
      **(longlong **)(param_1 + 0x200) = (longlong)plVar4;
    }
  }
  *(longlong *)(param_1 + 0x200) = *(longlong *)(param_1 + 0x200) + 8;
  return 1;
}

