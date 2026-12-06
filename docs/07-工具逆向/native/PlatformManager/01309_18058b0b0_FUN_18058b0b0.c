
undefined1 * FUN_18058b0b0(longlong param_1,ulonglong param_2,int param_3,undefined8 *param_4)

{
  undefined1 auVar1 [16];
  uint uVar2;
  uint uVar3;
  longlong lVar4;
  undefined1 *puVar5;
  int iVar6;
  
  puVar5 = (undefined1 *)(param_3 + param_1);
  while (iVar6 = (int)param_2, 99 < param_2) {
    puVar5 = puVar5 + -1;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_2;
    lVar4 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar1,8);
    param_2 = (param_2 - lVar4 >> 1) + lVar4 >> 6;
    uVar3 = (iVar6 + (int)param_2 * -100) * 2;
    *puVar5 = (&UNK_1807c8e60)[uVar3 + 1];
    uVar2 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar2;
    if (uVar2 == (uVar2 / 3) * 3) {
      puVar5 = puVar5 + -param_4[1];
      memmove(puVar5,*param_4,param_4[1]);
    }
    puVar5 = puVar5 + -1;
    *puVar5 = (&UNK_1807c8e60)[uVar3];
    uVar3 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar3;
    if (uVar3 == (uVar3 / 3) * 3) {
      puVar5 = puVar5 + -param_4[1];
      memmove(puVar5,*param_4,param_4[1]);
    }
  }
  if (param_2 < 10) {
    puVar5[-1] = (char)param_2 + '0';
  }
  else {
    uVar3 = iVar6 * 2;
    puVar5 = puVar5 + -1;
    *puVar5 = (&UNK_1807c8e60)[uVar3 + 1];
    uVar2 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar2;
    if (uVar2 == (uVar2 / 3) * 3) {
      puVar5 = puVar5 + -param_4[1];
      memmove(puVar5,*param_4,param_4[1]);
    }
    puVar5[-1] = (&UNK_1807c8e60)[uVar3];
  }
  return (undefined1 *)(param_3 + param_1);
}

