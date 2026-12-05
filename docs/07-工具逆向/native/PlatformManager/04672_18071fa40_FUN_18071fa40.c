
undefined8 *
FUN_18071fa40(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  puVar3 = (undefined8 *)0x0;
  *param_1 = 0;
  *(undefined2 *)(param_1 + 1) = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  uVar1 = FUN_1807273e0(param_1 + 4);
  param_1[4] = uVar1;
  puVar2 = (undefined8 *)func_0x000180745d1e(8);
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = &UNK_1807703f0;
    puVar3 = puVar2;
  }
  puVar2 = (undefined8 *)param_1[3];
  if (puVar3 != puVar2) {
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1,param_3,param_4,uVar4);
    }
    param_1[3] = puVar3;
  }
  return param_1;
}

