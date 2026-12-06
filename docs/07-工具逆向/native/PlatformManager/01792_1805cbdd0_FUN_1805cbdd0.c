
undefined8 FUN_1805cbdd0(ulonglong param_1,longlong param_2,longlong *param_3)

{
  undefined8 *puVar1;
  code *pcVar2;
  char cVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong *plVar9;
  longlong lVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong lVar16;
  ulonglong uStackX_8;
  ulonglong *puStackX_10;
  undefined8 *puStackX_20;
  longlong in_stack_ffffffffffffff98;
  undefined8 *puStack_50;
  longlong lStack_48;
  
  uVar4 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  uStackX_8 = param_1;
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d3768,&UNK_1807d3790,CONCAT44(uVar4,0xb00));
    }
    uVar5 = 0xe0000001;
  }
  else {
    lVar6 = FUN_1806ac6c0(param_2,&UNK_1807d3518);
    if (lVar6 != 0) {
      lVar16 = 0;
      uStackX_8 = uStackX_8 & 0xffffffff00000000;
      for (plVar9 = *(longlong **)(lVar6 + 0x28); plVar9 != (longlong *)0x0;
          plVar9 = (longlong *)plVar9[9]) {
        lVar6 = (**(code **)(*plVar9 + 0x30))(plVar9);
        if (lVar6 != 0) {
          lVar6 = (**(code **)(*plVar9 + 0x30))(plVar9);
          if (lVar6 != 0) goto code_r0x0001805cbeb2;
          break;
        }
      }
    }
code_r0x0001805cc1e9:
    uVar5 = 0;
  }
  return uVar5;
code_r0x0001805cbeb2:
  uVar4 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  lVar8 = *(longlong *)(lVar6 + 0x88);
  do {
    if (lVar8 == lVar6 + 0x50) {
code_r0x0001805cc1a7:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807d3738,&UNK_1807d3790,CONCAT44(uVar4,0xb18),&UNK_1807d1d64);
      }
      return 0xe0000208;
    }
    lVar10 = lVar16;
    while (lVar11 = lVar10 + 1,
          *(char *)(*(longlong *)(lVar8 + 0x20) + 0x10 + lVar10) == (&UNK_1807d1d64)[lVar10]) {
      lVar10 = lVar11;
      if (lVar11 == 6) {
        if (*(longlong *)(lVar8 + 0x28) == -0x10) goto code_r0x0001805cc1a7;
        uVar4 = atoi();
        uStackX_8 = CONCAT44(uStackX_8._4_4_,uVar4);
        lStack_48 = 0;
        puVar7 = (undefined8 *)FUN_1805a18b0();
        plVar9 = *(longlong **)(lVar6 + 0x28);
        puStack_50 = puVar7;
        goto joined_r0x0001805cbf29;
      }
    }
    lVar8 = *(longlong *)(lVar8 + 0x38);
  } while( true );
joined_r0x0001805cbf29:
  if (plVar9 == (longlong *)0x0) goto code_r0x0001805cc0be;
  lVar8 = (**(code **)(*plVar9 + 0x30))(plVar9);
  if (lVar8 != 0) {
    plVar9 = (longlong *)(**(code **)(*plVar9 + 0x30))(plVar9);
    lVar8 = lVar16;
    if (plVar9 != (longlong *)0x0) goto code_r0x0001805cbf61;
    goto code_r0x0001805cc0be;
  }
  plVar9 = (longlong *)plVar9[9];
  goto joined_r0x0001805cbf29;
code_r0x0001805cbf61:
  uVar4 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  plVar15 = (longlong *)plVar9[0x11];
  do {
    if (plVar15 == plVar9 + 10) {
code_r0x0001805cc13b:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807d3830,&UNK_1807d3790,CONCAT44(uVar4,0xb25),&UNK_1807d1d64);
      }
      puVar1 = (undefined8 *)*puVar7;
      *puVar7 = puVar7;
      puVar7[1] = puVar7;
      while (puVar1 != puVar7) {
        puVar1 = (undefined8 *)*puVar1;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(puVar7);
      return 0xe0000208;
    }
    lVar10 = lVar16;
    while (lVar11 = lVar10 + 1, *(char *)(plVar15[4] + 0x10 + lVar10) == (&UNK_1807d1d64)[lVar10]) {
      lVar10 = lVar11;
      if (lVar11 == 6) {
        if (plVar15[5] == -0x10) goto code_r0x0001805cc13b;
        uVar4 = atoi();
        puStackX_10 = (ulonglong *)CONCAT44(puStackX_10._4_4_,uVar4);
        lVar10 = FUN_1805a2b50();
        if (lVar8 == 0xaaaaaaaaaaaaaa9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar2 = (code *)swi(3);
          uVar5 = (*pcVar2)();
          return uVar5;
        }
        lVar8 = lVar8 + 1;
        puVar7[1] = lVar10;
        **(longlong **)(lVar10 + 8) = lVar10;
        lStack_48 = lVar8;
        goto code_r0x0001805cbfef;
      }
    }
    plVar15 = (longlong *)plVar15[7];
  } while( true );
  while (lVar10 = (**(code **)(*plVar9 + 0x30))(plVar9), lVar10 == 0) {
code_r0x0001805cbfef:
    plVar9 = (longlong *)plVar9[9];
    if (plVar9 == (longlong *)0x0) goto code_r0x0001805cc01b;
  }
  plVar9 = (longlong *)(**(code **)(*plVar9 + 0x30))(plVar9);
  if (plVar9 == (longlong *)0x0) goto code_r0x0001805cc01b;
  goto code_r0x0001805cbf61;
code_r0x0001805cc01b:
  if (lVar8 != 0) {
    puVar1 = (undefined8 *)*param_3;
    cVar3 = *(char *)((longlong)puVar1[1] + 0x19);
    puVar14 = puVar1;
    puVar13 = (undefined8 *)puVar1[1];
    while (cVar3 == '\0') {
      if (*(int *)(puVar13 + 4) < (int)uStackX_8) {
        puVar12 = (undefined8 *)puVar13[2];
        puVar13 = puVar14;
      }
      else {
        puVar12 = (undefined8 *)*puVar13;
      }
      puVar14 = puVar13;
      puVar13 = puVar12;
      cVar3 = *(char *)((longlong)puVar12 + 0x19);
    }
    if ((puVar14 == puVar1) || ((int)uStackX_8 < *(int *)(puVar14 + 4))) {
      puStackX_10 = &uStackX_8;
      in_stack_ffffffffffffff98 = FUN_1805a33a0(param_3,uStackX_8 & 0xffffffff,&puStackX_10);
      FUN_1805a3420(param_3,&puStackX_20,puVar14,in_stack_ffffffffffffff98 + 0x20,
                    in_stack_ffffffffffffff98);
      puVar14 = puStackX_20;
    }
    if ((undefined8 **)(puVar14 + 5) != &puStack_50) {
      FUN_1805a2030(puVar14 + 5,*puVar7,puVar7);
    }
  }
code_r0x0001805cc0be:
  for (plVar9 = *(longlong **)(lVar6 + 0x48); lVar6 = lVar16, plVar9 != (longlong *)0x0;
      plVar9 = (longlong *)plVar9[9]) {
    lVar6 = (**(code **)(*plVar9 + 0x30))(plVar9);
    if (lVar6 != 0) {
      lVar6 = (**(code **)(*plVar9 + 0x30))(plVar9);
      break;
    }
  }
  puVar1 = (undefined8 *)*puVar7;
  *puVar7 = puVar7;
  puVar7[1] = puVar7;
  lStack_48 = 0;
  while (puVar1 != puVar7) {
    puVar1 = (undefined8 *)*puVar1;
    __3_YAXPEAX_Z();
  }
  __3_YAXPEAX_Z(puVar7);
  if (lVar6 == 0) goto code_r0x0001805cc1e9;
  goto code_r0x0001805cbeb2;
}

