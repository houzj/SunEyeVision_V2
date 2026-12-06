
undefined8 FUN_1805cddb0(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  char *pcVar10;
  longlong lVar11;
  longlong lVar12;
  undefined *puVar13;
  
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807d36e8,&UNK_1807d3a98,0xe11);
    }
    return 0xe0000001;
  }
  lVar7 = FUN_1806ac6c0(param_2,&UNK_1807d3858);
  if (lVar7 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807d36c8,&UNK_1807d3a98,0xe18);
    }
    return 0xe0000207;
  }
  plVar2 = *(longlong **)(lVar7 + 0x28);
  do {
    if (plVar2 == (longlong *)0x0) {
code_r0x0001805cde7a:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807d36a8,&UNK_1807d3a98,0xe1f);
      }
      return 0xe0000207;
    }
    lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
    if (lVar7 != 0) {
      lVar7 = (**(code **)(*plVar2 + 0x30))();
      if (lVar7 != 0) {
        lVar1 = lVar7 + 0x50;
        lVar11 = *(longlong *)(lVar7 + 0x88);
        do {
          if (lVar11 == lVar1) {
code_r0x0001805cdfc3:
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 != '\0') {
              uVar6 = FUN_18057a310();
              FUN_18057a4b0(uVar6,4,&UNK_1807d37b0,&UNK_1807d3a98,0xe26,&UNK_1807d1d64);
            }
            return 0xe0000208;
          }
          lVar12 = 0;
          while (lVar8 = lVar12 + 1,
                *(char *)(*(longlong *)(lVar11 + 0x20) + 0x10 + lVar12) == (&UNK_1807d1d64)[lVar12])
          {
            lVar12 = lVar8;
            if (lVar8 == 6) {
              if (*(longlong *)(lVar11 + 0x28) == -0x10) goto code_r0x0001805cdfc3;
              uVar4 = atoi();
              *param_3 = uVar4;
              lVar11 = *(longlong *)(lVar7 + 0x88);
              goto joined_r0x0001805cdf43;
            }
          }
          lVar11 = *(longlong *)(lVar11 + 0x38);
        } while( true );
      }
      goto code_r0x0001805cde7a;
    }
    plVar2 = (longlong *)plVar2[9];
  } while( true );
joined_r0x0001805cdf43:
  if (lVar11 == lVar1) {
code_r0x0001805cdf71:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807d37b0,&UNK_1807d3a98,0xe2f,&UNK_1807d1d70);
    }
    return 0xe0000208;
  }
  iVar5 = func_0x0001807466d6(*(longlong *)(lVar11 + 0x20) + 0x10,&UNK_1807d1d70);
  if (iVar5 != 0) {
    lVar11 = *(longlong *)(lVar11 + 0x38);
    goto joined_r0x0001805cdf43;
  }
  pcVar10 = (char *)(*(longlong *)(lVar11 + 0x28) + 0x10);
  if (pcVar10 == (char *)0x0) goto code_r0x0001805cdf71;
  lVar11 = -1;
  if (*pcVar10 == '\0') {
    lVar12 = 0;
  }
  else {
    lVar12 = -1;
    do {
      lVar12 = lVar12 + 1;
    } while (pcVar10[lVar12] != '\0');
  }
  FUN_180577de0(param_3 + 6,pcVar10,lVar12);
  lVar12 = *(longlong *)(lVar7 + 0x88);
  do {
    if (lVar12 == lVar1) {
code_r0x0001805ce08d:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') {
        return 0xe0000208;
      }
      uVar6 = FUN_18057a310();
      puVar13 = &UNK_1807d2030;
      uVar4 = 0xe37;
code_r0x0001805ce0ad:
      FUN_18057a4b0(uVar6,4,&UNK_1807d37b0,&UNK_1807d3a98,uVar4,puVar13);
      return 0xe0000208;
    }
    iVar5 = func_0x0001807466d6(*(longlong *)(lVar12 + 0x20) + 0x10,&UNK_1807d2030);
    if (iVar5 == 0) {
      if (*(longlong *)(lVar12 + 0x28) != -0x10) {
        uVar4 = atoi();
        param_3[1] = uVar4;
        lVar12 = *(longlong *)(lVar7 + 0x88);
        break;
      }
      goto code_r0x0001805ce08d;
    }
    lVar12 = *(longlong *)(lVar12 + 0x38);
  } while( true );
joined_r0x0001805ce10a:
  if (lVar12 == lVar1) {
code_r0x0001805ce12d:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') {
      return 0xe0000208;
    }
    uVar6 = FUN_18057a310();
    puVar13 = &UNK_1807d2170;
    uVar4 = 0xe3f;
    goto code_r0x0001805ce0ad;
  }
  iVar5 = func_0x0001807466d6(*(longlong *)(lVar12 + 0x20) + 0x10,&UNK_1807d2170);
  if (iVar5 == 0) {
    if (*(longlong *)(lVar12 + 0x28) != -0x10) {
      uVar4 = atoi();
      param_3[2] = uVar4;
      lVar12 = *(longlong *)(lVar7 + 0x88);
      goto joined_r0x0001805ce174;
    }
    goto code_r0x0001805ce12d;
  }
  lVar12 = *(longlong *)(lVar12 + 0x38);
  goto joined_r0x0001805ce10a;
joined_r0x0001805ce174:
  if (lVar12 == lVar1) {
code_r0x0001805ce1c1:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') {
      return 0xe0000208;
    }
    uVar6 = FUN_18057a310();
    puVar13 = &UNK_1807d1de8;
    uVar4 = 0xe47;
    goto code_r0x0001805ce0ad;
  }
  lVar8 = 0;
  do {
    lVar9 = lVar8 + 1;
    if (*(char *)(*(longlong *)(lVar12 + 0x20) + 0x10 + lVar8) != (&UNK_1807d1de8)[lVar8])
    goto code_r0x0001805ce1b8;
    lVar8 = lVar9;
  } while (lVar9 != 5);
  pcVar10 = (char *)(*(longlong *)(lVar12 + 0x28) + 0x10);
  if (pcVar10 == (char *)0x0) goto code_r0x0001805ce1c1;
  if (*pcVar10 == '\0') {
    lVar11 = 0;
  }
  else {
    do {
      lVar11 = lVar11 + 1;
    } while (pcVar10[lVar11] != '\0');
  }
  FUN_180577de0(param_3 + 0xe,pcVar10,lVar11);
  for (lVar11 = *(longlong *)(lVar7 + 0x88); lVar11 != lVar1; lVar11 = *(longlong *)(lVar11 + 0x38))
  {
    iVar5 = func_0x0001807466d6(*(longlong *)(lVar11 + 0x20) + 0x10,&UNK_1807d2160);
    if (iVar5 == 0) {
      if (*(longlong *)(lVar11 + 0x28) == -0x10) break;
      uVar4 = atoi();
      param_3[3] = uVar4;
      goto code_r0x0001805ce239;
    }
  }
  param_3[3] = 0;
code_r0x0001805ce239:
  lVar7 = *(longlong *)(lVar7 + 0x88);
  do {
    if (lVar7 == lVar1) {
code_r0x0001805ce271:
      param_3[4] = 0;
      return 0;
    }
    iVar5 = func_0x0001807466d6(*(longlong *)(lVar7 + 0x20) + 0x10,&UNK_1807d2150);
    if (iVar5 == 0) {
      if (*(longlong *)(lVar7 + 0x28) != -0x10) {
        uVar4 = atoi();
        param_3[4] = uVar4;
        return 0;
      }
      goto code_r0x0001805ce271;
    }
    lVar7 = *(longlong *)(lVar7 + 0x38);
  } while( true );
code_r0x0001805ce1b8:
  lVar12 = *(longlong *)(lVar12 + 0x38);
  goto joined_r0x0001805ce174;
}

