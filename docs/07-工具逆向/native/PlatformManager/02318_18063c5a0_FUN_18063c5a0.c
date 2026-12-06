
undefined1 * FUN_18063c5a0(longlong param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  uint uVar2;
  undefined1 *puVar3;
  longlong lVar4;
  int iVar5;
  
  puVar3 = (undefined1 *)(param_1 + 0x15);
  while (iVar5 = (int)param_2, 99 < param_2) {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_2;
    lVar4 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar1,8);
    param_2 = (param_2 - lVar4 >> 1) + lVar4 >> 6;
    uVar2 = (iVar5 + (int)param_2 * -100) * 2;
    puVar3[-1] = (&UNK_1807c8e60)[uVar2 + 1];
    puVar3[-2] = (&UNK_1807c8e60)[uVar2];
    puVar3 = puVar3 + -2;
  }
  if (param_2 < 10) {
    puVar3[-1] = (char)param_2 + '0';
    return puVar3 + -1;
  }
  uVar2 = iVar5 * 2;
  puVar3[-1] = (&UNK_1807c8e60)[uVar2 + 1];
  puVar3[-2] = (&UNK_1807c8e60)[uVar2];
  return puVar3 + -2;
}

