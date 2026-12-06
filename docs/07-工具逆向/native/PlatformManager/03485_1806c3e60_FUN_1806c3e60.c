
longlong * FUN_1806c3e60(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 param_4)

{
  char cVar1;
  char cVar2;
  ulonglong uVar3;
  char *pcVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  code *pcVar7;
  ulonglong uVar8;
  char *pcVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  longlong lVar14;
  longlong lVar15;
  
  uVar3 = param_1[5];
  uVar8 = FUN_1806bada0(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  uVar8 = uVar8 & uVar3;
  if ((ulonglong)param_1[6] <= uVar8) {
    uVar8 = uVar8 + (-1 - (uVar3 >> 1));
  }
  plVar11 = (longlong *)*param_1;
  lVar15 = uVar8 * 0x10;
  lVar14 = param_1[2];
  plVar13 = plVar11;
  if (*(longlong **)(lVar14 + lVar15) != plVar11) {
    plVar13 = (longlong *)**(undefined8 **)(lVar14 + 8 + lVar15);
  }
  if (plVar13 != *(longlong **)(lVar14 + lVar15)) {
    pcVar4 = (char *)*param_3;
    do {
      plVar13 = (longlong *)plVar13[1];
      pcVar9 = pcVar4;
      do {
        cVar1 = *pcVar9;
        cVar2 = pcVar9[plVar13[2] - (longlong)pcVar4];
        if (cVar1 != cVar2) break;
        pcVar9 = pcVar9 + 1;
      } while (cVar2 != '\0');
      if (cVar1 == cVar2) {
        pcVar9 = (char *)plVar13[2];
        lVar14 = (longlong)pcVar4 - (longlong)pcVar9;
        goto code_r0x0001806c3f20;
      }
    } while (plVar13 != *(longlong **)(lVar14 + uVar8 * 0x10));
  }
  goto code_r0x0001806c3f4f;
  while (pcVar9 = pcVar9 + 1, cVar2 != '\0') {
code_r0x0001806c3f20:
    cVar1 = *pcVar9;
    cVar2 = pcVar9[lVar14];
    if (cVar1 != cVar2) break;
  }
  if (cVar1 == cVar2) {
    *param_2 = (longlong)plVar13;
    *(undefined1 *)(param_2 + 1) = 0;
    return param_2;
  }
  plVar13 = (longlong *)*plVar13;
code_r0x0001806c3f4f:
  lVar14 = *plVar11;
  lVar10 = FUN_1806c25a0(param_1,lVar14,*(undefined8 *)(lVar14 + 8),param_3);
  if (param_1[1] != 0x666666666666665) {
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar14 + 8) = lVar10;
    **(longlong **)(lVar10 + 8) = lVar10;
    puVar5 = *(undefined8 **)*param_1;
    plVar11 = (longlong *)*puVar5;
    if (plVar13 != plVar11) {
      *(longlong **)puVar5[1] = plVar11;
      *(longlong **)plVar11[1] = plVar13;
      *(undefined8 **)plVar13[1] = puVar5;
      lVar14 = plVar13[1];
      plVar13[1] = plVar11[1];
      plVar11[1] = puVar5[1];
      puVar5[1] = lVar14;
    }
    puVar12 = (undefined8 *)(param_1[2] + lVar15);
    if ((longlong *)*puVar12 == (longlong *)*param_1) {
      *puVar12 = puVar5;
      *(undefined8 **)(param_1[2] + 8 + lVar15) = puVar5;
    }
    else if ((longlong *)*puVar12 == plVar13) {
      *puVar12 = puVar5;
    }
    else {
      puVar6 = *(undefined8 **)puVar12[1];
      puVar12[1] = puVar6;
      if (puVar6 != puVar5) {
        *(undefined8 *)(param_1[2] + 8 + lVar15) =
             *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar15) + 8);
      }
    }
    FUN_1806def30(param_1);
    *param_2 = (longlong)puVar5;
    *(undefined1 *)(param_2 + 1) = 1;
    return param_2;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
  pcVar7 = (code *)swi(3);
  plVar11 = (longlong *)(*pcVar7)();
  return plVar11;
}

