
undefined1 * FUN_18058b230(longlong param_1,uint param_2,int param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  uint uVar3;
  uint uVar4;
  undefined1 *puVar5;
  
  puVar5 = (undefined1 *)(param_3 + param_1);
  uVar2 = (ulonglong)param_2;
  while (99 < param_2) {
    puVar5 = puVar5 + -1;
    uVar1 = uVar2 / 100;
    param_2 = (uint)uVar1;
    uVar4 = ((int)uVar2 + param_2 * -100) * 2;
    *puVar5 = (&UNK_1807c8e60)[uVar4 + 1];
    uVar3 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar3;
    if (uVar3 == (uVar3 / 3) * 3) {
      puVar5 = puVar5 + -param_4[1];
      memmove(puVar5,*param_4,param_4[1]);
    }
    puVar5 = puVar5 + -1;
    *puVar5 = (&UNK_1807c8e60)[uVar4];
    uVar4 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar4;
    uVar2 = uVar1;
    if (uVar4 == (uVar4 / 3) * 3) {
      puVar5 = puVar5 + -param_4[1];
      memmove(puVar5,*param_4,param_4[1]);
    }
  }
  if (param_2 < 10) {
    puVar5[-1] = (char)param_2 + '0';
  }
  else {
    puVar5 = puVar5 + -1;
    *puVar5 = (&UNK_1807c8e60)[param_2 * 2 + 1];
    uVar4 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar4;
    if (uVar4 == (uVar4 / 3) * 3) {
      puVar5 = puVar5 + -param_4[1];
      memmove(puVar5,*param_4,param_4[1]);
    }
    puVar5[-1] = (&UNK_1807c8e60)[param_2 * 2];
  }
  return (undefined1 *)(param_3 + param_1);
}

