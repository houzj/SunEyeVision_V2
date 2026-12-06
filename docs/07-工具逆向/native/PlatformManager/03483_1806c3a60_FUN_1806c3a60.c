
longlong * FUN_1806c3a60(longlong *param_1,longlong *param_2,longlong *param_3,undefined8 param_4)

{
  char cVar1;
  char cVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  code *pcVar6;
  ulonglong uVar7;
  char *pcVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong lVar12;
  longlong lVar13;
  longlong lVar14;
  
  uVar3 = param_1[5];
  uVar7 = FUN_1806c83c0(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  uVar7 = uVar7 & uVar3;
  if ((ulonglong)param_1[6] <= uVar7) {
    uVar7 = uVar7 + (-1 - (uVar3 >> 1));
  }
  plVar9 = (longlong *)*param_1;
  lVar14 = uVar7 * 0x10;
  lVar13 = param_1[2];
  plVar11 = plVar9;
  if (*(longlong **)(lVar13 + lVar14) != plVar9) {
    plVar11 = (longlong *)**(undefined8 **)(lVar13 + 8 + lVar14);
  }
  if (plVar11 != *(longlong **)(lVar13 + lVar14)) {
    do {
      plVar11 = (longlong *)plVar11[1];
      if (*param_3 == plVar11[2]) {
        pcVar8 = (char *)param_3[1];
        lVar12 = plVar11[3] - (longlong)pcVar8;
        do {
          cVar1 = *pcVar8;
          cVar2 = pcVar8[lVar12];
          if (cVar1 != cVar2) break;
          pcVar8 = pcVar8 + 1;
        } while (cVar2 != '\0');
        if (cVar1 == cVar2) {
          if (plVar11[2] != *param_3) goto code_r0x0001806c3b57;
          pcVar8 = (char *)plVar11[3];
          lVar13 = param_3[1] - (longlong)pcVar8;
          goto code_r0x0001806c3b30;
        }
      }
    } while (plVar11 != *(longlong **)(lVar13 + uVar7 * 0x10));
  }
  goto code_r0x0001806c3b62;
  while (pcVar8 = pcVar8 + 1, cVar2 != '\0') {
code_r0x0001806c3b30:
    cVar1 = *pcVar8;
    cVar2 = pcVar8[lVar13];
    if (cVar1 != cVar2) break;
  }
  if (cVar1 == cVar2) {
    *param_2 = (longlong)plVar11;
    *(undefined1 *)(param_2 + 1) = 0;
    return param_2;
  }
code_r0x0001806c3b57:
  plVar11 = (longlong *)*plVar11;
code_r0x0001806c3b62:
  lVar13 = *plVar9;
  lVar12 = FUN_1806c2520(param_1,lVar13,*(undefined8 *)(lVar13 + 8),param_3);
  if (param_1[1] != 0x555555555555554) {
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar13 + 8) = lVar12;
    **(longlong **)(lVar12 + 8) = lVar12;
    puVar4 = *(undefined8 **)*param_1;
    plVar9 = (longlong *)*puVar4;
    if (plVar11 != plVar9) {
      *(longlong **)puVar4[1] = plVar9;
      *(longlong **)plVar9[1] = plVar11;
      *(undefined8 **)plVar11[1] = puVar4;
      lVar13 = plVar11[1];
      plVar11[1] = plVar9[1];
      plVar9[1] = puVar4[1];
      puVar4[1] = lVar13;
    }
    puVar10 = (undefined8 *)(param_1[2] + lVar14);
    if ((longlong *)*puVar10 == (longlong *)*param_1) {
      *puVar10 = puVar4;
      *(undefined8 **)(param_1[2] + 8 + lVar14) = puVar4;
    }
    else if ((longlong *)*puVar10 == plVar11) {
      *puVar10 = puVar4;
    }
    else {
      puVar5 = *(undefined8 **)puVar10[1];
      puVar10[1] = puVar5;
      if (puVar5 != puVar4) {
        *(undefined8 *)(param_1[2] + 8 + lVar14) =
             *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar14) + 8);
      }
    }
    FUN_1806df230(param_1);
    *param_2 = (longlong)puVar4;
    *(undefined1 *)(param_2 + 1) = 1;
    return param_2;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
  pcVar6 = (code *)swi(3);
  plVar9 = (longlong *)(*pcVar6)();
  return plVar9;
}

