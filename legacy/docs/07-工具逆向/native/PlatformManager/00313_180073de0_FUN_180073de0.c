
undefined8 FUN_180073de0(undefined4 param_1,undefined4 param_2,undefined8 param_3)

{
  uint uVar1;
  uint uVar2;
  longlong lVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  
  uVar4 = 0;
  uVar6 = 0;
  if (pcRam000000018085da40 == (code *)0x0) {
    FUN_1800744c0(param_2);
  }
  uVar1 = (*pcRam000000018085da40)(param_1,param_2,param_3);
  lVar3 = 8;
  uVar2 = uVar4;
  do {
    uVar4 = uVar4 + 0x576f2b63;
    iVar5 = (int)uVar6;
    uVar2 = uVar2 + (iVar5 * 0x10 + *(int *)pcRam000000018085da40 ^
                     (int)(uVar6 >> 5) + *(int *)(pcRam000000018085da40 + 4) ^ uVar4 + iVar5);
    uVar6 = (ulonglong)
            (iVar5 + (uVar2 * 0x10 + *(int *)pcRam000000018085da40 ^
                      (uVar2 >> 5) + *(int *)(pcRam000000018085da40 + 4) ^ uVar4 + uVar2));
    lVar3 = lVar3 + -1;
  } while (lVar3 != 0);
  if (uVar1 != uVar2) {
    FUN_1800744c0(param_2);
  }
  return 0;
}

