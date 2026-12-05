
undefined8 FUN_1805ee970(longlong param_1,int *param_2)

{
  int *piVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined8 **ppuVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  int iVar14;
  undefined8 *puStackX_8;
  undefined8 *puStackX_18;
  longlong lStackX_20;
  undefined8 uVar15;
  
  uVar15 = 0xfffffffffffffffe;
  iVar14 = 10000;
  lVar2 = param_1 + 0x7d3c0;
  lStackX_20 = lVar2;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  puVar5 = *(undefined8 **)(param_1 + 0x7d3e8);
  cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
  puVar7 = puVar5;
  puVar13 = (undefined8 *)puVar5[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar13 + 4) < 10000) {
      puVar12 = (undefined8 *)puVar13[2];
      puVar13 = puVar7;
    }
    else {
      puVar12 = (undefined8 *)*puVar13;
    }
    puVar7 = puVar13;
    puVar13 = puVar12;
    cVar3 = *(char *)((longlong)puVar12 + 0x19);
  }
  if ((puVar7 == puVar5) || (10000 < *(int *)(puVar7 + 4))) {
    puStackX_18 = puVar5;
    ppuVar10 = &puStackX_18;
  }
  else {
    puStackX_8 = puVar7;
    ppuVar10 = &puStackX_8;
  }
  plVar11 = *ppuVar10;
  if (plVar11 != *(longlong **)(param_1 + 0x7d3e8)) {
    do {
      if (iVar14 != (int)plVar11[4]) break;
      if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
        plVar6 = (longlong *)plVar11[2];
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          cVar3 = *(char *)(*plVar6 + 0x19);
          plVar11 = plVar6;
          plVar6 = (longlong *)*plVar6;
          while (cVar3 == '\0') {
            cVar3 = *(char *)(*plVar6 + 0x19);
            plVar11 = plVar6;
            plVar6 = (longlong *)*plVar6;
          }
        }
        else {
          cVar3 = *(char *)(plVar11[1] + 0x19);
          plVar9 = (longlong *)plVar11[1];
          plVar6 = plVar11;
          while ((plVar11 = plVar9, cVar3 == '\0' && (plVar6 == (longlong *)plVar11[2]))) {
            cVar3 = *(char *)(plVar11[1] + 0x19);
            plVar9 = (longlong *)plVar11[1];
            plVar6 = plVar11;
          }
        }
      }
      iVar14 = iVar14 + 1;
    } while (plVar11 != *(longlong **)(param_1 + 0x7d3e8));
    if (0x2af5 < iVar14) {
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
      plVar11 = plRam0000000180879370;
      lVar8 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar8 == 0) {
        if (plVar11 != (longlong *)0x0) {
          LOCK();
          plVar6 = plVar11 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 == 0) {
            (**(code **)*plVar11)(plVar11);
            LOCK();
            piVar1 = (int *)((longlong)plVar11 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar11 + 8))(plVar11);
            }
          }
        }
      }
      else {
        iVar4 = *(int *)(lVar8 + 0x40);
        if (plVar11 != (longlong *)0x0) {
          LOCK();
          plVar6 = plVar11 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 == 0) {
            (**(code **)*plVar11)(plVar11);
            LOCK();
            piVar1 = (int *)((longlong)plVar11 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar11 + 8))(plVar11);
            }
          }
        }
        if (iVar4 < 5) {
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
          FUN_18057a4b0(0x180879360,4,&UNK_1807daea8,&UNK_1807daee8,0x1e62,iVar14,uVar15);
        }
      }
      uVar15 = 0xe0000326;
      goto code_r0x0001805eebe1;
    }
  }
  *param_2 = iVar14;
  uVar15 = 0;
code_r0x0001805eebe1:
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  return uVar15;
}

