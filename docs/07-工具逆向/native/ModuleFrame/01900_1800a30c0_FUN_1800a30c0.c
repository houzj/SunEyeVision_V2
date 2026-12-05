
undefined8 FUN_1800a30c0(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  if (*(longlong *)(param_1 + 0x1a8) == 0) {
    puVar1 = operator_new(0x18);
    puVar2 = (undefined8 *)0x0;
    if (puVar1 != (undefined8 *)0x0) {
      *(undefined4 *)puVar1 = 0xffffffff;
      *(undefined8 *)((longlong)puVar1 + 4) = 0;
      puVar1[2] = 0;
      puVar2 = puVar1;
    }
    *(undefined8 **)(param_1 + 0x1a8) = puVar2;
    *puVar2 = 0;
    puVar2[1] = 0;
    puVar2[2] = 0;
    **(undefined4 **)(param_1 + 0x1a8) = *(undefined4 *)(param_1 + 0x2c);
    *(undefined8 *)(*(longlong *)(param_1 + 0x1a8) + 0x10) = *(undefined8 *)(param_1 + 0xf8);
    uVar3 = *(undefined8 *)(param_1 + 0x1a8);
  }
  else {
    uVar3 = *(undefined8 *)(param_1 + 0x1a8);
  }
  return uVar3;
}

