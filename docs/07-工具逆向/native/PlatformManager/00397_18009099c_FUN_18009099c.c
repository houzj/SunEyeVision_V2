
uint FUN_18009099c(undefined1 *param_1,uint param_2)

{
  undefined1 uVar1;
  uint uVar2;
  undefined4 uVar3;
  undefined1 *puVar4;
  longlong lVar5;
  ulonglong uVar6;
  uint uVar7;
  
  uVar2 = param_2 & 0x80000003;
  if ((int)uVar2 < 0) {
    uVar2 = (uVar2 - 1 | 0xfffffffc) + 1;
  }
  uVar7 = 0;
  if (0 < (int)uVar2) {
    uVar6 = (ulonglong)uVar2;
    puVar4 = param_1;
    do {
      uVar1 = FUN_180090944();
      *puVar4 = uVar1;
      puVar4 = puVar4 + 1;
      uVar6 = uVar6 - 1;
      uVar7 = uVar2;
    } while (uVar6 != 0);
  }
  lVar5 = (longlong)(int)uVar7;
  if (lVar5 < (int)param_2) {
    uVar7 = uVar7 + 4 + ((param_2 - uVar7) - 1 & 0xfffffffc);
    do {
      uVar3 = FUN_180090944();
      *(undefined4 *)(param_1 + lVar5) = uVar3;
      lVar5 = lVar5 + 4;
    } while (lVar5 < (int)param_2);
  }
  return uVar7;
}

