
undefined8 FUN_1805d20c0(undefined8 param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  char *pcVar10;
  longlong lVar11;
  undefined4 uVar12;
  undefined *puVar13;
  
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d3bc0,&UNK_1807d4338,0x12af);
    }
    return 0xe0000001;
  }
  lVar6 = FUN_1806ac6c0(param_2,&UNK_1807d42d0);
  if (lVar6 == 0) {
    return 0;
  }
  plVar2 = *(longlong **)(lVar6 + 0x28);
  do {
    if (plVar2 == (longlong *)0x0) {
code_r0x0001805d2157:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807d4310,&UNK_1807d4338,0x12bd);
      }
      return 0xe0000207;
    }
    lVar6 = (**(code **)(*plVar2 + 0x30))(plVar2);
    if (lVar6 != 0) {
      lVar6 = (**(code **)(*plVar2 + 0x30))(plVar2);
      if (lVar6 != 0) {
        lVar1 = lVar6 + 0x50;
        lVar8 = *(longlong *)(lVar6 + 0x88);
        if (lVar8 != lVar1) {
          lVar11 = 0;
          do {
            lVar9 = lVar11;
            while (lVar7 = lVar9 + 1,
                  *(char *)(*(longlong *)(lVar8 + 0x20) + 0x10 + lVar9) == (&UNK_1807d435c)[lVar9])
            {
              lVar9 = lVar7;
              if (lVar7 == 7) {
                if (*(longlong *)(lVar8 + 0x28) == -0x10) goto code_r0x0001805d22a9;
                iVar4 = atoi();
                *(bool *)param_3 = iVar4 != 0;
                lVar6 = *(longlong *)(lVar6 + 0x88);
                goto joined_r0x0001805d2222;
              }
            }
            lVar8 = *(longlong *)(lVar8 + 0x38);
          } while (lVar8 != lVar1);
        }
code_r0x0001805d22a9:
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 == '\0') {
          return 0xe0000208;
        }
        uVar5 = FUN_18057a310();
        puVar13 = &UNK_1807d435c;
        uVar12 = 0x12c4;
        goto code_r0x0001805d22c9;
      }
      goto code_r0x0001805d2157;
    }
    plVar2 = (longlong *)plVar2[9];
  } while( true );
joined_r0x0001805d2222:
  if (lVar6 == lVar1) {
code_r0x0001805d22f8:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      puVar13 = &UNK_1807d308c;
      uVar12 = 0x12cd;
code_r0x0001805d22c9:
      FUN_18057a4b0(uVar5,4,&UNK_1807d37b0,&UNK_1807d4338,uVar12,puVar13);
    }
    return 0xe0000208;
  }
  lVar8 = lVar11;
  while (lVar9 = lVar8 + 1,
        *(char *)(*(longlong *)(lVar6 + 0x20) + 0x10 + lVar8) == (&UNK_1807d308c)[lVar8]) {
    lVar8 = lVar9;
    if (lVar9 == 5) {
      pcVar10 = (char *)(*(longlong *)(lVar6 + 0x28) + 0x10);
      if (pcVar10 != (char *)0x0) {
        if (*pcVar10 != '\0') {
          lVar11 = -1;
          do {
            lVar11 = lVar11 + 1;
          } while (pcVar10[lVar11] != '\0');
        }
        FUN_180577de0(param_3 + 8,pcVar10,lVar11);
        return 0;
      }
      goto code_r0x0001805d22f8;
    }
  }
  lVar6 = *(longlong *)(lVar6 + 0x38);
  goto joined_r0x0001805d2222;
}

