
void FUN_18002c090(longlong *param_1)

{
  ushort *puVar1;
  longlong lVar2;
  ushort *puVar3;
  longlong lVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  
  FUN_180026020();
  param_1[0xb] = param_1[10];
  FUN_180032740(param_1 + 10,param_1[5]);
  lVar4 = (longlong)(int)param_1[5];
  puVar1 = (ushort *)param_1[10];
  if (0 < lVar4) {
    puVar3 = puVar1;
    do {
      *puVar3 = 0;
      uVar5 = 0;
      uVar6 = 0;
      do {
        lVar2 = uVar5 - (longlong)puVar1;
        uVar5 = uVar5 + 1;
        *puVar3 = *puVar3 | (ushort)*(byte *)((longlong)puVar3 + param_1[2] + lVar2) <<
                            ((byte)uVar6 & 0x1f);
        uVar6 = (ulonglong)((int)uVar6 + 8);
      } while ((longlong)uVar5 < 2);
      puVar3 = puVar3 + 1;
      lVar4 = lVar4 + -1;
    } while (lVar4 != 0);
  }
                    /* WARNING: Could not recover jumptable at 0x00018002c126. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

