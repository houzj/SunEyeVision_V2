
short * FUN_180650cd0(longlong param_1,ulonglong param_2,int param_3,undefined8 *param_4)

{
  short *psVar1;
  undefined1 auVar2 [16];
  uint uVar3;
  uint uVar4;
  longlong lVar5;
  short *psVar6;
  int iVar7;
  
  psVar1 = (short *)(param_1 + (longlong)param_3 * 2);
  psVar6 = psVar1;
  while (iVar7 = (int)param_2, 99 < param_2) {
    psVar6 = psVar6 + -1;
    auVar2._8_8_ = 0;
    auVar2._0_8_ = param_2;
    lVar5 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar2,8);
    param_2 = (param_2 - lVar5 >> 1) + lVar5 >> 6;
    uVar4 = (iVar7 + (int)param_2 * -100) * 2;
    *psVar6 = (short)(char)(&UNK_1807c8e60)[uVar4 + 1];
    uVar3 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar3;
    if (uVar3 == (uVar3 / 3) * 3) {
      psVar6 = psVar6 + -param_4[1];
      memmove(psVar6,*param_4,(param_4[1] * 2 >> 1) * 2);
    }
    psVar6 = psVar6 + -1;
    *psVar6 = (short)(char)(&UNK_1807c8e60)[uVar4];
    uVar4 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar4;
    if (uVar4 == (uVar4 / 3) * 3) {
      psVar6 = psVar6 + -param_4[1];
      memmove(psVar6,*param_4,(param_4[1] * 2 >> 1) * 2);
    }
  }
  if (param_2 < 10) {
    psVar6[-1] = (short)param_2 + 0x30;
  }
  else {
    uVar4 = iVar7 * 2;
    psVar6 = psVar6 + -1;
    *psVar6 = (short)(char)(&UNK_1807c8e60)[uVar4 + 1];
    uVar3 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar3;
    if (uVar3 == (uVar3 / 3) * 3) {
      psVar6 = psVar6 + -param_4[1];
      memmove(psVar6,*param_4,(param_4[1] * 2 >> 1) * 2);
    }
    psVar6[-1] = (short)(char)(&UNK_1807c8e60)[uVar4];
  }
  return psVar1;
}

