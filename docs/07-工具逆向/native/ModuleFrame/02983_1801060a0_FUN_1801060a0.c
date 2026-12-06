
undefined8 * FUN_1801060a0(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong lVar6;
  
  if (*(longlong *)(param_1 + 0x68) == 0) {
    puVar2 = operator_new(0xfd8);
    if (puVar2 == (void *)0x0) {
      puVar2 = (undefined8 *)0x0;
    }
    else {
      memset(puVar2,0,0xfd8);
    }
    FUN_180106160(param_1 + 8,puVar2);
    iVar4 = 1;
    lVar6 = 0x26;
    puVar5 = puVar2;
    do {
      lVar3 = (longlong)iVar4;
      iVar4 = iVar4 + 1;
      *puVar5 = puVar2 + lVar3 * 0xd;
      lVar6 = lVar6 + -1;
      puVar5 = puVar5 + 0xd;
    } while (lVar6 != 0);
    puVar2[0x1ee] = 0;
    *(undefined8 **)(param_1 + 0x68) = puVar2;
  }
  puVar2 = *(undefined8 **)(param_1 + 0x68);
  uVar1 = *puVar2;
  *(int *)(param_1 + 0x70) = *(int *)(param_1 + 0x70) + 1;
  *(undefined8 *)(param_1 + 0x68) = uVar1;
  if (*(int *)(param_1 + 0x78) < *(int *)(param_1 + 0x70)) {
    *(int *)(param_1 + 0x78) = *(int *)(param_1 + 0x70);
  }
  *(int *)(param_1 + 0x74) = *(int *)(param_1 + 0x74) + 1;
  *(int *)(param_1 + 0x7c) = *(int *)(param_1 + 0x7c) + 1;
  return puVar2;
}

