
int FUN_1805b5fd0(longlong param_1,longlong param_2,int param_3)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  char *pcVar10;
  longlong lVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  undefined8 in_stack_ffffffffffffffa8;
  undefined4 uVar14;
  undefined8 *puStack_40;
  undefined8 *puStack_38;
  undefined8 uStack_30;
  
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  if ((param_2 == 0) || (param_3 < 1)) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807cfb38,&UNK_1807cfb08,0x1de);
    }
    return -0x1fffffff;
  }
  cVar6 = FUN_18057a5b0(1);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,1,&UNK_1807cfa60,&UNK_1807cfb08,0x1e1,param_2);
  }
  plVar13 = (longlong *)(param_1 + 0x10);
  lVar11 = -1;
  if ((longlong *)(param_1 + 0x208) != plVar13) {
    FUN_180577f30(param_1 + 0x208,plVar13,0,0xffffffffffffffff);
  }
  lVar1 = param_1 + 0x30;
  if (param_1 + 0x228 != lVar1) {
    FUN_180577f30(param_1 + 0x228,lVar1,0,0xffffffffffffffff);
  }
  puStack_40 = (undefined8 *)0x0;
  puStack_38 = (undefined8 *)0x0;
  uStack_30 = 0;
  iVar7 = FUN_18058ce70(param_2,param_3,&UNK_1807cc60c,&puStack_40);
  puVar5 = puStack_38;
  puVar4 = puStack_40;
  if ((iVar7 == 0) && (4 < (ulonglong)((longlong)puStack_38 - (longlong)puStack_40 >> 5))) {
    cVar6 = FUN_18057a5b0(2);
    if (cVar6 != '\0') {
      puVar9 = puVar4 + 8;
      if (0xf < (ulonglong)puVar4[0xb]) {
        puVar9 = (undefined8 *)*puVar9;
      }
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar13 = (longlong *)*plVar13;
      }
      puVar12 = puVar4;
      if (0xf < (ulonglong)puVar4[3]) {
        puVar12 = (undefined8 *)*puVar4;
      }
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      FUN_18057a4b0(0x180879360,2,&UNK_1807cfaa0,&UNK_1807cfb08,0x1f6,puVar12,plVar13,puVar9);
    }
    puVar9 = puVar4;
    if (0xf < (ulonglong)puVar4[3]) {
      puVar9 = (undefined8 *)*puVar4;
    }
    iVar7 = atoi(puVar9);
    if (iVar7 == 1) {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      EnterCriticalSection(0x1808f6a18);
      iVar3 = iRam00000001808f6a48;
      LeaveCriticalSection(0x1808f6a18);
      if (iVar3 < 1) {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar8 = FUN_18057a310();
          FUN_18057a4b0(uVar8,4,&UNK_1807cfba8,&UNK_1807cfb08,0x200);
        }
        iVar7 = -0x1ffffcfc;
        for (puVar9 = puVar4; puVar9 != puVar5; puVar9 = puVar9 + 4) {
          if (0xf < (ulonglong)puVar9[3]) {
            __3_YAXPEAX_Z(*puVar9);
          }
          puVar9[3] = 0xf;
          puVar9[2] = 0;
          *(undefined1 *)puVar9 = 0;
        }
        goto code_r0x0001805b63f8;
      }
    }
    *(int *)(param_1 + 0x78) = iVar7;
    pcVar10 = (char *)(puVar4 + 0xc);
    if (0xf < (ulonglong)puVar4[0xf]) {
      pcVar10 = *(char **)pcVar10;
    }
    cVar6 = *pcVar10;
    lVar2 = 0;
    while (cVar6 != '\0') {
      lVar11 = lVar11 + 1;
      lVar2 = lVar11;
      cVar6 = pcVar10[lVar11];
    }
    FUN_180577de0(lVar1,pcVar10,lVar2);
    puVar9 = puVar4 + 0x10;
    if (0xf < (ulonglong)puVar4[0x13]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    iVar7 = atoi(puVar9);
    *(bool *)(param_1 + 0x50) = iVar7 != 0;
    iVar7 = FUN_1805b64a0(param_1,puVar4 + 8,puVar4 + 4);
    puVar9 = puVar4;
    if (iVar7 == 0) {
      for (; puVar9 != puVar5; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
    }
    else {
      for (; puVar9 != puVar5; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807ce8b0,&UNK_1807cfb08,0x1f0,
                    (longlong)puVar5 - (longlong)puVar4 >> 5,CONCAT44(uVar14,5));
    }
    iVar7 = -0x1ffffef7;
    puVar9 = puVar4;
    if (puVar4 == (undefined8 *)0x0) goto code_r0x0001805b6401;
    for (; puVar9 != puVar5; puVar9 = puVar9 + 4) {
      if (0xf < (ulonglong)puVar9[3]) {
        __3_YAXPEAX_Z(*puVar9);
      }
      puVar9[3] = 0xf;
      puVar9[2] = 0;
      *(undefined1 *)puVar9 = 0;
    }
  }
code_r0x0001805b63f8:
  __3_YAXPEAX_Z(puVar4);
code_r0x0001805b6401:
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,2,&UNK_1807cfbe0,&UNK_1807cfb08,0x224);
  }
  return iVar7;
}

