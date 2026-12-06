
undefined8 *
FUN_1801a9170(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  
  if (*param_1 == 0) {
    puVar3 = operator_new(0x20);
    puVar4 = (undefined8 *)0x0;
    if (puVar3 != (undefined8 *)0x0) {
      *(undefined4 *)(puVar3 + 1) = 0;
      FUN_1801a8f60(puVar3,param_2);
      puVar3[2] = 0;
      *(undefined4 *)(puVar3 + 3) = 0;
      puVar4 = puVar3;
    }
  }
  else {
    puVar4 = (undefined8 *)FUN_1801a7550(*param_1,0x20,param_3,param_4,0xfffffffffffffffe);
    lVar1 = *param_1;
    if (puVar4 != (undefined8 *)0x0) {
      *(undefined4 *)(puVar4 + 1) = 0;
    }
    FUN_1801a7780(lVar1,puVar4);
    lVar1 = *param_1;
    if (puVar4 + 2 != (undefined8 *)0x0) {
      puVar4[2] = 0;
      *(undefined4 *)(puVar4 + 3) = 0;
    }
    FUN_1801a77a0(lVar1);
    uVar2 = param_2[1];
    *puVar4 = *param_2;
    puVar4[1] = uVar2;
  }
  return puVar4;
}

