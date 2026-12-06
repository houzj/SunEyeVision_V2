
ulonglong FUN_180074444(undefined1 *param_1,uint param_2)

{
  undefined1 uVar1;
  uint uVar2;
  undefined4 uVar3;
  undefined1 *puVar4;
  longlong lVar5;
  int iVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  
  uVar7 = 0;
  uVar2 = param_2 & 0x80000003;
  if ((int)uVar2 < 0) {
    uVar2 = (uVar2 - 1 | 0xfffffffc) + 1;
  }
  if (0 < (int)uVar2) {
    uVar7 = (ulonglong)uVar2;
    uVar8 = (ulonglong)uVar2;
    puVar4 = param_1;
    do {
      uVar1 = func_0x0001800743f8();
      *puVar4 = uVar1;
      puVar4 = puVar4 + 1;
      uVar8 = uVar8 - 1;
    } while (uVar8 != 0);
  }
  iVar6 = (int)uVar7;
  lVar5 = (longlong)iVar6;
  if (lVar5 < (int)param_2) {
    uVar7 = (ulonglong)(iVar6 + 4 + ((param_2 - iVar6) - 1 & 0xfffffffc));
    do {
      uVar3 = func_0x0001800743f8();
      *(undefined4 *)(param_1 + lVar5) = uVar3;
      lVar5 = lVar5 + 4;
    } while (lVar5 < (int)param_2);
  }
  return uVar7 & 0xffffffff;
}

