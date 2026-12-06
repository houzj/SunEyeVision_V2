
ulonglong FUN_18002e430(longlong param_1,char *param_2,char *param_3)

{
  char cVar1;
  char cVar2;
  char *pcVar3;
  longlong lVar4;
  char *pcVar5;
  longlong lVar6;
  longlong lVar7;
  char *pcVar8;
  char *pcVar9;
  
  lVar7 = *(longlong *)(param_1 + 0x690) - *(longlong *)(param_1 + 0x688);
  pcVar9 = (char *)0x0;
  lVar6 = lVar7 >> 0x3f;
  lVar7 = lVar7 / 0x38 + lVar6;
  pcVar3 = (char *)-lVar6;
  pcVar5 = pcVar3 + lVar7;
  if (lVar7 != lVar6) {
    lVar6 = *(longlong *)(param_1 + 0x4f8);
    lVar7 = 0;
    do {
      if ((*(byte *)(lVar7 + 0x68 + lVar6) & 1) == 0) {
        pcVar3 = param_2;
        do {
          cVar1 = *pcVar3;
          cVar2 = pcVar3[*(longlong *)(lVar7 + 0x60 + lVar6) - (longlong)param_2];
          if (cVar1 != cVar2) break;
          pcVar3 = pcVar3 + 1;
        } while (cVar2 != '\0');
        if (cVar1 == cVar2) {
          pcVar8 = (char *)0x0;
          lVar7 = 0;
          goto LAB_18002e4e0;
        }
      }
      pcVar9 = pcVar9 + 1;
      lVar7 = lVar7 + 0x70;
    } while (pcVar9 < pcVar5);
  }
LAB_18002e4c3:
  return (ulonglong)pcVar3 & 0xffffffffffffff00;
LAB_18002e4e0:
  if ((*(byte *)(lVar7 + 0x68 + lVar6) & 1) == 0) {
    pcVar3 = param_3;
    do {
      cVar1 = *pcVar3;
      cVar2 = pcVar3[*(longlong *)(lVar7 + 0x60 + lVar6) - (longlong)param_3];
      if (cVar1 != cVar2) break;
      pcVar3 = pcVar3 + 1;
    } while (cVar2 != '\0');
    if (cVar1 == cVar2) goto LAB_18002e4c3;
  }
  pcVar8 = pcVar8 + 1;
  lVar7 = lVar7 + 0x70;
  if (pcVar5 <= pcVar8) {
    lVar6 = (longlong)pcVar9 * 0x70 + lVar6;
    *(undefined1 *)(lVar6 + 0x68) = 0;
    if (*(void **)(lVar6 + 0x60) != (void *)0x0) {
      operator_delete__(*(void **)(lVar6 + 0x60));
      *(undefined8 *)(lVar6 + 0x60) = 0;
    }
    if (*(void **)(lVar6 + 0x58) != (void *)0x0) {
      operator_delete__(*(void **)(lVar6 + 0x58));
      *(undefined8 *)(lVar6 + 0x58) = 0;
    }
    lVar7 = -1;
    do {
      lVar4 = lVar7;
      lVar7 = lVar4 + 1;
    } while (param_3[lVar7] != '\0');
    pcVar3 = operator_new(lVar4 + 2);
    *(char **)(lVar6 + 0x60) = pcVar3;
    do {
      cVar1 = *param_3;
      pcVar5 = pcVar3 + 1;
      param_3 = param_3 + 1;
      *pcVar3 = cVar1;
      pcVar3 = pcVar5;
    } while (cVar1 != '\0');
    return CONCAT71((int7)((ulonglong)pcVar5 >> 8),1);
  }
  goto LAB_18002e4e0;
}

