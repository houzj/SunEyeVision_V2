
longlong FUN_18002de40(longlong param_1,char *param_2)

{
  char cVar1;
  char cVar2;
  longlong lVar3;
  char *pcVar4;
  longlong lVar5;
  ulonglong uVar6;
  longlong lVar7;
  
  lVar5 = *(longlong *)(param_1 + 0x690) - *(longlong *)(param_1 + 0x688);
  uVar6 = 0;
  lVar3 = lVar5 >> 0x3f;
  lVar5 = lVar5 / 0x38 + lVar3;
  if (lVar5 != lVar3) {
    lVar7 = 0;
    do {
      if ((*(byte *)(lVar7 + 0x68 + *(longlong *)(param_1 + 0x4f8)) & 1) == 0) {
        pcVar4 = param_2;
        do {
          cVar1 = *pcVar4;
          cVar2 = pcVar4[*(longlong *)(lVar7 + 0x60 + *(longlong *)(param_1 + 0x4f8)) -
                         (longlong)param_2];
          if (cVar1 != cVar2) break;
          pcVar4 = pcVar4 + 1;
        } while (cVar2 != '\0');
        if (cVar1 == cVar2) {
          return uVar6 * 0x38 + *(longlong *)(param_1 + 0x688);
        }
      }
      uVar6 = uVar6 + 1;
      lVar7 = lVar7 + 0x70;
    } while (uVar6 < (ulonglong)(lVar5 - lVar3));
  }
  return 0;
}

