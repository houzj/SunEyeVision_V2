
undefined8 FUN_1806ca010(longlong param_1,int param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  ulonglong *puVar4;
  undefined8 auStackX_18 [2];
  
  if (param_2 == 0) {
    return 0;
  }
  uVar3 = func_0x000180745d1e((longlong)param_2);
  puVar4 = (ulonglong *)(param_1 + 0x120);
  puVar1 = *(undefined8 **)(param_1 + 0x128);
  auStackX_18[0] = uVar3;
  if ((auStackX_18 < puVar1) && (puVar2 = (undefined8 *)*puVar4, puVar2 <= auStackX_18)) {
    if (puVar1 == *(undefined8 **)(param_1 + 0x130)) {
      FUN_1806e2370(puVar4,1);
    }
    if (*(undefined8 **)(param_1 + 0x128) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x128) =
           *(undefined8 *)(*puVar4 + ((longlong)auStackX_18 - (longlong)puVar2 >> 3) * 8);
    }
    *(longlong *)(param_1 + 0x128) = *(longlong *)(param_1 + 0x128) + 8;
    return uVar3;
  }
  if (puVar1 == *(undefined8 **)(param_1 + 0x130)) {
    FUN_1806e2370(puVar4,1);
  }
  if (*(undefined8 **)(param_1 + 0x128) != (undefined8 *)0x0) {
    **(undefined8 **)(param_1 + 0x128) = uVar3;
  }
  *(longlong *)(param_1 + 0x128) = *(longlong *)(param_1 + 0x128) + 8;
  return uVar3;
}

