
undefined8 * FUN_1806f67c0(longlong *param_1,undefined4 param_2)

{
  ulonglong *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined4 *puVar4;
  undefined4 *puVar5;
  undefined8 *puVar6;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined8 uStack_10;
  
  uStack_14 = 3;
  uStack_18 = param_2;
  puVar2 = (undefined8 *)func_0x000180745d1e(0x20);
  puVar3 = (undefined8 *)0x0;
  puVar6 = puVar3;
  if (puVar2 != (undefined8 *)0x0) {
    puVar2[3] = 0xf;
    puVar2[2] = 0;
    *(undefined1 *)puVar2 = 0;
    puVar6 = puVar2;
  }
  uStack_10 = puVar6;
  if (*param_1 == 0) {
    puVar2 = (undefined8 *)func_0x000180745d1e(0x18);
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = 0;
      puVar2[1] = 0;
      puVar2[2] = 0;
      puVar3 = puVar2;
    }
    *param_1 = (longlong)puVar3;
  }
  puVar1 = (ulonglong *)*param_1;
  puVar4 = (undefined4 *)puVar1[1];
  if ((&uStack_18 < puVar4) && (puVar5 = (undefined4 *)*puVar1, puVar5 <= &uStack_18)) {
    if (puVar4 == (undefined4 *)puVar1[2]) {
      FUN_1806f7310(puVar1,1);
    }
    puVar4 = (undefined4 *)puVar1[1];
    puVar5 = (undefined4 *)
             (((longlong)&uStack_18 - (longlong)puVar5 & 0xfffffffffffffff0U) + *puVar1);
    if (puVar4 == (undefined4 *)0x0) goto code_r0x0001806f68a4;
    uStack_18 = *puVar5;
    uStack_14 = puVar5[1];
    uStack_10._0_4_ = puVar5[2];
    uStack_10._4_4_ = puVar5[3];
  }
  else {
    if (puVar4 == (undefined4 *)puVar1[2]) {
      FUN_1806f7310(puVar1,1);
    }
    puVar4 = (undefined4 *)puVar1[1];
    if (puVar4 == (undefined4 *)0x0) goto code_r0x0001806f68a4;
  }
  *puVar4 = uStack_18;
  puVar4[1] = uStack_14;
  puVar4[2] = (undefined4)uStack_10;
  puVar4[3] = uStack_10._4_4_;
code_r0x0001806f68a4:
  puVar1[1] = puVar1[1] + 0x10;
  return puVar6;
}

