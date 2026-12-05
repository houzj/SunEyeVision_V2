
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180588d70(undefined8 param_1,ulonglong param_2,int param_3)

{
  undefined1 auVar1 [16];
  uint uVar2;
  undefined1 *puVar3;
  longlong lVar4;
  int iVar5;
  undefined1 auStack_58 [32];
  undefined1 auStack_38 [32];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  puVar3 = auStack_38 + param_3;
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
  }
  else {
    uVar2 = iVar5 * 2;
    puVar3[-1] = (&UNK_1807c8e60)[uVar2 + 1];
    puVar3[-2] = (&UNK_1807c8e60)[uVar2];
  }
  memmove(param_1,auStack_38,(longlong)(auStack_38 + param_3) - (longlong)auStack_38);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

