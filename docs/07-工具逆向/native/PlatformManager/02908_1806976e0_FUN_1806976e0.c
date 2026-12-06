
undefined8 FUN_1806976e0(longlong param_1,int param_2,int *param_3)

{
  longlong lVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined8 **ppuVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 uVar13;
  int iVar14;
  int iVar15;
  undefined8 *puStackX_8;
  undefined8 *puStackX_20;
  
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (param_2 == 2) {
    iVar14 = 20000;
    iVar15 = 20999;
  }
  else if (param_2 == 3) {
    iVar14 = *(int *)(param_1 + 0x54);
    iVar15 = *(int *)(param_1 + 0x58);
  }
  else if (param_2 == 5) {
    iVar14 = *(int *)(param_1 + 0x5c);
    iVar15 = *(int *)(param_1 + 0x60);
  }
  else if (param_2 == 7) {
    iVar14 = *(int *)(param_1 + 100);
    iVar15 = *(int *)(param_1 + 0x68);
  }
  else if (param_2 == 8) {
    iVar14 = *(int *)(param_1 + 0x6c);
    iVar15 = *(int *)(param_1 + 0x70);
  }
  else if (param_2 == 0x14) {
    iVar14 = *(int *)(param_1 + 0x4c);
    iVar15 = *(int *)(param_1 + 0x50);
  }
  else {
    iVar14 = *(int *)(param_1 + 0x44);
    iVar15 = *(int *)(param_1 + 0x48);
  }
  puVar4 = *(undefined8 **)(param_1 + 0x30);
  cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar6 = puVar4;
  puVar12 = (undefined8 *)puVar4[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar12 + 4) < iVar14) {
      puVar11 = (undefined8 *)puVar12[2];
      puVar12 = puVar6;
    }
    else {
      puVar11 = (undefined8 *)*puVar12;
    }
    puVar6 = puVar12;
    puVar12 = puVar11;
    cVar3 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar6 == puVar4) || (iVar14 < *(int *)(puVar6 + 4))) {
    puStackX_20 = puVar4;
    ppuVar9 = &puStackX_20;
  }
  else {
    puStackX_8 = puVar6;
    ppuVar9 = &puStackX_8;
  }
  plVar10 = *ppuVar9;
  for (; (plVar10 != *(longlong **)(param_1 + 0x30) && (iVar14 == (int)plVar10[4]));
      iVar14 = iVar14 + 1) {
    if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
      plVar5 = (longlong *)plVar10[2];
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        cVar3 = *(char *)(*plVar5 + 0x19);
        plVar10 = plVar5;
        plVar5 = (longlong *)*plVar5;
        while (cVar3 == '\0') {
          cVar3 = *(char *)(*plVar5 + 0x19);
          plVar10 = plVar5;
          plVar5 = (longlong *)*plVar5;
        }
      }
      else {
        cVar3 = *(char *)(plVar10[1] + 0x19);
        plVar8 = (longlong *)plVar10[1];
        plVar5 = plVar10;
        while ((plVar10 = plVar8, cVar3 == '\0' && (plVar5 == (longlong *)plVar10[2]))) {
          cVar3 = *(char *)(plVar10[1] + 0x19);
          plVar8 = (longlong *)plVar10[1];
          plVar5 = plVar10;
        }
      }
    }
  }
  uVar13 = 0;
  if (iVar14 < iVar15) {
    *param_3 = iVar14;
  }
  else {
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar10 = plRam0000000180879370;
    lVar7 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar7 == 0) {
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar10 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar10)(plVar10);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar10 + 8))(plVar10);
          }
        }
      }
    }
    else {
      iVar15 = *(int *)(lVar7 + 0x40);
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar10 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar10)(plVar10);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar10 + 8))(plVar10);
          }
        }
      }
      if (iVar15 < 5) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        FUN_18057a4b0(0x180879360,4,&UNK_1807e9970,&UNK_1807e9918,100,param_2,iVar14);
      }
    }
    uVar13 = 0xe0000301;
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar13;
}

