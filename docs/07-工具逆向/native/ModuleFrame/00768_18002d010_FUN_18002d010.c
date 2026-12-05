
void FUN_18002d010(longlong *param_1)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined8 *puVar4;
  
  FUN_18002a440(param_1 + 6);
  lVar3 = param_1[3];
  if (lVar3 != 0) {
    lVar1 = param_1[4];
    for (; lVar3 != lVar1; lVar3 = lVar3 + 0x578) {
      FUN_18002c780(lVar3);
    }
    operator_delete((void *)param_1[3]);
    param_1[3] = 0;
    param_1[4] = 0;
    param_1[5] = 0;
  }
  puVar4 = (undefined8 *)*param_1;
  if (puVar4 != (undefined8 *)0x0) {
    puVar2 = (undefined8 *)param_1[1];
    for (; puVar4 != puVar2; puVar4 = puVar4 + 0xc) {
      (**(code **)*puVar4)(puVar4,0);
    }
    operator_delete((void *)*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

