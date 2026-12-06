
void FUN_1806f6500(longlong *param_1,undefined4 param_2,undefined4 param_3)

{
  ulonglong *puVar1;
  undefined4 *puVar2;
  undefined4 *puVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  uStack_14 = 1;
  uStack_18 = param_2;
  uStack_10 = param_3;
  if (*param_1 == 0) {
    puVar5 = (undefined8 *)func_0x000180745d1e();
    puVar6 = (undefined8 *)0x0;
    if (puVar5 != (undefined8 *)0x0) {
      *puVar5 = 0;
      puVar5[1] = 0;
      puVar5[2] = 0;
      puVar6 = puVar5;
    }
    *param_1 = (longlong)puVar6;
  }
  puVar1 = (ulonglong *)*param_1;
  puVar2 = (undefined4 *)puVar1[1];
  if ((&uStack_18 < puVar2) && (puVar3 = (undefined4 *)*puVar1, puVar3 <= &uStack_18)) {
    if (puVar2 == (undefined4 *)puVar1[2]) {
      FUN_1806f7310(puVar1,1);
    }
    puVar6 = (undefined8 *)puVar1[1];
    puVar5 = (undefined8 *)
             (((longlong)&uStack_18 - (longlong)puVar3 & 0xfffffffffffffff0U) + *puVar1);
    if (puVar6 != (undefined8 *)0x0) {
      uVar4 = puVar5[1];
      *puVar6 = *puVar5;
      puVar6[1] = uVar4;
    }
    puVar1[1] = puVar1[1] + 0x10;
    return;
  }
  if (puVar2 == (undefined4 *)puVar1[2]) {
    FUN_1806f7310(puVar1,1);
  }
  puVar6 = (undefined8 *)puVar1[1];
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = CONCAT44(uStack_14,uStack_18);
    puVar6[1] = CONCAT44(uStack_c,uStack_10);
  }
  puVar1[1] = puVar1[1] + 0x10;
  return;
}

