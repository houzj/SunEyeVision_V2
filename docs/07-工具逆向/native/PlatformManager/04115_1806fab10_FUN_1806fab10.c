
undefined8 *
FUN_1806fab10(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  
  if (*param_1 == 0) {
    puVar3 = (undefined8 *)func_0x000180745d1e(0x20);
    puVar4 = (undefined8 *)0x0;
    if (puVar3 != (undefined8 *)0x0) {
      *(undefined4 *)(puVar3 + 1) = 0;
      FUN_1806fa900(puVar3,param_2);
      puVar3[2] = 0;
      *(undefined4 *)(puVar3 + 3) = 0;
      puVar4 = puVar3;
    }
  }
  else {
    puVar4 = (undefined8 *)FUN_1806f8e70(*param_1,0x20,param_3,param_4,0xfffffffffffffffe);
    lVar1 = *param_1;
    if (puVar4 != (undefined8 *)0x0) {
      *(undefined4 *)(puVar4 + 1) = 0;
    }
    func_0x0001806f90a0(lVar1,puVar4);
    lVar1 = *param_1;
    if (puVar4 + 2 != (undefined8 *)0x0) {
      puVar4[2] = 0;
      *(undefined4 *)(puVar4 + 3) = 0;
    }
    func_0x0001806f90c0(lVar1);
    uVar2 = param_2[1];
    *puVar4 = *param_2;
    puVar4[1] = uVar2;
  }
  return puVar4;
}

