
undefined1 *
FUN_1805973c0(undefined1 *param_1,undefined1 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  puVar1 = (undefined8 *)(param_1 + 0x20);
  *puVar1 = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  uVar3 = FUN_180596c10(param_1,0,0,param_4,0xfffffffffffffffe);
  *puVar1 = uVar3;
  if (param_2 != param_1) {
    FUN_180577f30(param_1,param_2,0,0xffffffffffffffff);
    if (puVar1 != (undefined8 *)(param_2 + 0x20)) {
      puVar2 = *(undefined8 **)(param_2 + 0x20);
      FUN_1805a2570(puVar1,*puVar2,puVar2);
    }
  }
  return param_1;
}

