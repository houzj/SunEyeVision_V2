
undefined8 FUN_1805cbad0(undefined8 param_1,longlong param_2,undefined4 *param_3)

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
  longlong lVar10;
  char *pcVar11;
  longlong lVar12;
  undefined *puVar13;
  
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807d36e8,&UNK_1807d3718,0xacd);
    }
    return 0xe0000001;
  }
  lVar7 = FUN_1806ac6c0(param_2,&UNK_1807d3508);
  if (lVar7 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807d36c8,&UNK_1807d3718,0xad4);
    }
    return 0xe0000207;
  }
  plVar2 = *(longlong **)(lVar7 + 0x28);
  do {
    if (plVar2 == (longlong *)0x0) {
code_r0x0001805cbb98:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807d36a8,&UNK_1807d3718,0xadb);
      }
      return 0xe0000207;
    }
    lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
    if (lVar7 != 0) {
      lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
      if (lVar7 != 0) {
        lVar1 = lVar7 + 0x50;
        lVar10 = *(longlong *)(lVar7 + 0x88);
        if (lVar10 != lVar1) {
          lVar12 = 0;
          do {
            lVar9 = lVar12;
            while (lVar8 = lVar9 + 1,
                  *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar9) == (&UNK_1807d1d64)[lVar9])
            {
              lVar9 = lVar8;
              if (lVar8 == 6) {
                if (*(longlong *)(lVar10 + 0x28) == -0x10) goto code_r0x0001805cbd30;
                uVar4 = atoi();
                *param_3 = uVar4;
                lVar10 = *(longlong *)(lVar7 + 0x88);
                goto joined_r0x0001805cbc5d;
              }
            }
            lVar10 = *(longlong *)(lVar10 + 0x38);
          } while (lVar10 != lVar1);
        }
code_r0x0001805cbd30:
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 == '\0') {
          return 0xe0000208;
        }
        uVar6 = FUN_18057a310();
        puVar13 = &UNK_1807d1d64;
        uVar4 = 0xae2;
        goto code_r0x0001805cbd50;
      }
      goto code_r0x0001805cbb98;
    }
    plVar2 = (longlong *)plVar2[9];
  } while( true );
joined_r0x0001805cbc5d:
  if (lVar10 == lVar1) {
code_r0x0001805cbd92:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puVar13 = &UNK_1807d1de8;
      uVar4 = 0xaeb;
code_r0x0001805cbd50:
      FUN_18057a4b0(uVar6,4,&UNK_1807d37b0,&UNK_1807d3718,uVar4,puVar13);
    }
    return 0xe0000208;
  }
  lVar9 = lVar12;
  do {
    lVar8 = lVar9 + 1;
    if (*(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar9) != (&UNK_1807d1de8)[lVar9])
    goto DAT_1805cbd85;
    lVar9 = lVar8;
  } while (lVar8 != 5);
  pcVar11 = (char *)(*(longlong *)(lVar10 + 0x28) + 0x10);
  if (pcVar11 == (char *)0x0) goto code_r0x0001805cbd92;
  if (*pcVar11 != '\0') {
    lVar12 = -1;
    do {
      lVar12 = lVar12 + 1;
    } while (pcVar11[lVar12] != '\0');
  }
  FUN_180577de0(param_3 + 2,pcVar11,lVar12);
  lVar7 = *(longlong *)(lVar7 + 0x88);
  do {
    if (lVar7 == lVar1) {
code_r0x0001805cbd01:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') {
        return 0xe0000208;
      }
      uVar6 = FUN_18057a310();
      puVar13 = &UNK_1807d3578;
      uVar4 = 0xaf3;
      goto code_r0x0001805cbd50;
    }
    iVar5 = func_0x0001807466d6(*(longlong *)(lVar7 + 0x20) + 0x10,&UNK_1807d3578);
    if (iVar5 == 0) {
      if (*(longlong *)(lVar7 + 0x28) != -0x10) {
        uVar4 = atoi();
        param_3[10] = uVar4;
        return 0;
      }
      goto code_r0x0001805cbd01;
    }
    lVar7 = *(longlong *)(lVar7 + 0x38);
  } while( true );
DAT_1805cbd85:
  lVar10 = *(longlong *)(lVar10 + 0x38);
  goto joined_r0x0001805cbc5d;
}

