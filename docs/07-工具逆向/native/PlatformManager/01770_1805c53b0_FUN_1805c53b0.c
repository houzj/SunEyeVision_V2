
undefined8 FUN_1805c53b0(undefined8 param_1,longlong param_2,undefined4 *param_3)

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
      FUN_18057a4b0(uVar6,4,&UNK_1807d1a30,&UNK_1807d2200,799);
    }
    return 0xe0000001;
  }
  *(undefined1 *)(param_3 + 1) = 0;
  lVar7 = FUN_1806ac6c0(param_2,&UNK_1807d21f0);
  if (lVar7 == 0) {
    return 0;
  }
  plVar2 = *(longlong **)(lVar7 + 0x28);
  do {
    if (plVar2 == (longlong *)0x0) {
code_r0x0001805c5447:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807d21c0,&UNK_1807d2200,0x32e);
      }
      return 0xe0000207;
    }
    lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
    if (lVar7 != 0) {
      lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
      if (lVar7 != 0) {
        lVar1 = lVar7 + 0x50;
        lVar12 = *(longlong *)(lVar7 + 0x88);
        if (lVar12 != lVar1) {
          lVar11 = 0;
          do {
            lVar9 = lVar11;
            while (lVar8 = lVar9 + 1,
                  *(char *)(*(longlong *)(lVar12 + 0x20) + 0x10 + lVar9) == (&UNK_1807d1d64)[lVar9])
            {
              lVar9 = lVar8;
              if (lVar8 == 6) {
                if (*(longlong *)(lVar12 + 0x28) == -0x10) goto code_r0x0001805c55ca;
                uVar4 = atoi();
                *param_3 = uVar4;
                lVar12 = *(longlong *)(lVar7 + 0x88);
                goto joined_r0x0001805c5507;
              }
            }
            lVar12 = *(longlong *)(lVar12 + 0x38);
          } while (lVar12 != lVar1);
        }
code_r0x0001805c55ca:
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 == '\0') {
          return 0xe0000208;
        }
        uVar6 = FUN_18057a310();
        puVar13 = &UNK_1807d1d64;
        uVar4 = 0x335;
        goto code_r0x0001805c55ea;
      }
      goto code_r0x0001805c5447;
    }
    plVar2 = (longlong *)plVar2[9];
  } while( true );
joined_r0x0001805c5507:
  if (lVar12 == lVar1) goto code_r0x0001805c561c;
  lVar9 = lVar11;
  while (lVar8 = lVar9 + 1,
        *(char *)(*(longlong *)(lVar12 + 0x20) + 0x10 + lVar9) == (&UNK_1807d1d64)[lVar9]) {
    lVar9 = lVar8;
    if (lVar8 == 6) {
      if (*(longlong *)(lVar12 + 0x28) == -0x10) goto code_r0x0001805c561c;
      uVar4 = atoi();
      *param_3 = uVar4;
      lVar12 = *(longlong *)(lVar7 + 0x88);
      goto joined_r0x0001805c555e;
    }
  }
  lVar12 = *(longlong *)(lVar12 + 0x38);
  goto joined_r0x0001805c5507;
code_r0x0001805c561c:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') {
    return 0xe0000208;
  }
  uVar6 = FUN_18057a310();
  puVar13 = &UNK_1807d1d64;
  uVar4 = 0x33d;
  goto code_r0x0001805c55ea;
joined_r0x0001805c555e:
  if (lVar12 == lVar1) goto code_r0x0001805c564b;
  lVar9 = lVar11;
  do {
    lVar8 = lVar9 + 1;
    if (*(char *)(*(longlong *)(lVar12 + 0x20) + 0x10 + lVar9) != (&UNK_1807d1d1c)[lVar9])
    goto code_r0x0001805c563e;
    lVar9 = lVar8;
  } while (lVar8 != 5);
  pcVar10 = (char *)(*(longlong *)(lVar12 + 0x28) + 0x10);
  if (pcVar10 == (char *)0x0) goto code_r0x0001805c564b;
  lVar12 = lVar11;
  if (*pcVar10 != '\0') {
    lVar12 = -1;
    do {
      lVar12 = lVar12 + 1;
    } while (pcVar10[lVar12] != '\0');
  }
  FUN_180577de0(param_3 + 2,pcVar10,lVar12);
  lVar7 = *(longlong *)(lVar7 + 0x88);
  do {
    if (lVar7 == lVar1) {
code_r0x0001805c56bd:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807d2188,&UNK_1807d2200,0x34d,&UNK_1807d1d70);
      }
      return 0xe0000208;
    }
    iVar5 = func_0x0001807466d6(*(longlong *)(lVar7 + 0x20) + 0x10,&UNK_1807d1d70);
    if (iVar5 == 0) {
      pcVar10 = (char *)(*(longlong *)(lVar7 + 0x28) + 0x10);
      if (pcVar10 != (char *)0x0) {
        if (*pcVar10 != '\0') {
          lVar11 = -1;
          do {
            lVar11 = lVar11 + 1;
          } while (pcVar10[lVar11] != '\0');
        }
        FUN_180577de0(param_3 + 10,pcVar10,lVar11);
        *(undefined1 *)(param_3 + 1) = 1;
        return 0;
      }
      goto code_r0x0001805c56bd;
    }
    lVar7 = *(longlong *)(lVar7 + 0x38);
  } while( true );
code_r0x0001805c563e:
  lVar12 = *(longlong *)(lVar12 + 0x38);
  goto joined_r0x0001805c555e;
code_r0x0001805c564b:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') {
    return 0xe0000208;
  }
  uVar6 = FUN_18057a310();
  puVar13 = &UNK_1807d1d1c;
  uVar4 = 0x345;
code_r0x0001805c55ea:
  FUN_18057a4b0(uVar6,4,&UNK_1807d2188,&UNK_1807d2200,uVar4,puVar13);
  return 0xe0000208;
}

