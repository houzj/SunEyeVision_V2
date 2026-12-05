
longlong *
FUN_1806b7b70(longlong *param_1,undefined4 *param_2,undefined8 param_3,undefined4 param_4)

{
  int *piVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  char cVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  uint uVar9;
  longlong lVar10;
  undefined8 uVar11;
  longlong *plVar12;
  longlong *plVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong *plVar16;
  
  if (param_1 != (longlong *)0x0) {
    *(undefined1 *)(param_1 + 9) = 1;
    EnterCriticalSection(param_1 + 4);
  }
  lVar10 = (**(code **)(*param_1 + 0x28))(param_1);
  if (lVar10 == 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar11 = FUN_18057a310();
      FUN_18057a4b0(uVar11,4,&UNK_1807ed5d0,&UNK_1807edb30,0x2d7);
    }
    plVar16 = (longlong *)0xe0000003;
  }
  else {
    plVar16 = (longlong *)0x0;
    uVar7 = htonl(0x66553322);
    uVar8 = htonl(1);
    *param_2 = uVar7;
    param_2[1] = uVar8;
    uVar7 = htonl(param_4);
    param_2[2] = uVar7;
    param_2 = param_2 + 3;
    plVar15 = plVar16;
    if (*(longlong *)(lVar10 + 0x28) != 0) {
      plVar15 = (longlong *)(*(longlong *)(lVar10 + 0x28) + 8);
    }
    while( true ) {
      plVar12 = (longlong *)(*(longlong *)(lVar10 + 0x28) + 8);
      if (*(longlong *)(lVar10 + 0x28) == 0) {
        plVar12 = plVar16;
      }
      if (plVar15 == plVar12 + *(int *)(lVar10 + 0x20)) break;
      uVar7 = htonl(*(undefined4 *)(*(longlong *)(*plVar15 + 0x18) + 0x10));
      *param_2 = uVar7;
      plVar13 = *(longlong **)(*plVar15 + 0x18);
      plVar12 = plVar13 + 2;
      if (0xf < (ulonglong)plVar13[3]) {
        plVar13 = (longlong *)*plVar13;
      }
      func_0x000180746604(param_2 + 1,plVar13,*plVar12);
      param_2 = (undefined4 *)
                ((longlong)(param_2 + 1) + *(longlong *)(*(longlong *)(*plVar15 + 0x18) + 0x10));
      uVar7 = htonl(*(undefined4 *)(*(longlong *)(*plVar15 + 0x20) + 0x10));
      *param_2 = uVar7;
      param_2 = param_2 + 1;
      plVar13 = *(longlong **)(*plVar15 + 0x20);
      plVar12 = plVar13 + 2;
      if (0xf < (ulonglong)plVar13[3]) {
        plVar13 = (longlong *)*plVar13;
      }
      func_0x000180746604(param_2,plVar13,*plVar12);
      param_2 = (undefined4 *)
                ((longlong)param_2 + *(longlong *)(*(longlong *)(*plVar15 + 0x20) + 0x10));
      plVar15 = plVar15 + 1;
    }
    puVar3 = (undefined8 *)param_1[2];
    puVar4 = (undefined8 *)*puVar3;
    while (puVar4 != puVar3) {
      uVar7 = htonl(*(undefined4 *)(puVar4 + 6));
      *param_2 = uVar7;
      if ((ulonglong)puVar4[7] < 0x10) {
        puVar14 = puVar4 + 4;
      }
      else {
        puVar14 = (undefined8 *)puVar4[4];
      }
      func_0x000180746604(param_2 + 1,puVar14,puVar4[6]);
      param_2 = (undefined4 *)((longlong)(param_2 + 1) + puVar4[6]);
      uVar7 = htonl(*(undefined4 *)(puVar4[8] + 0x38));
      *param_2 = uVar7;
      param_2 = param_2 + 1;
      lVar10 = *(longlong *)(puVar4[8] + 0x38);
      uVar9 = FUN_1806aab30(puVar4[8],param_2,lVar10);
      plVar16 = (longlong *)(ulonglong)uVar9;
      if (uVar9 != 0) {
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
        plVar15 = plRam0000000180879370;
        lVar10 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          if (plVar15 != (longlong *)0x0) {
            LOCK();
            plVar12 = plVar15 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)*plVar12 == 0) {
              (**(code **)*plVar15)(plVar15);
              LOCK();
              piVar1 = (int *)((longlong)plVar15 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar15 + 8))(plVar15);
              }
            }
          }
        }
        else {
          iVar2 = *(int *)(lVar10 + 0x40);
          if (plVar15 != (longlong *)0x0) {
            LOCK();
            plVar12 = plVar15 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)*plVar12 == 0) {
              (**(code **)*plVar15)(plVar15);
              LOCK();
              piVar1 = (int *)((longlong)plVar15 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar15 + 8))(plVar15);
              }
            }
          }
          if (iVar2 < 5) {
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
            FUN_18057a4b0(0x180879360,4,&UNK_1807ec228,&UNK_1807edb30,0x312);
          }
        }
        break;
      }
      param_2 = (undefined4 *)((longlong)param_2 + lVar10);
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        puVar14 = (undefined8 *)puVar4[2];
        if (*(char *)((longlong)puVar14 + 0x19) == '\0') {
          cVar6 = *(char *)((longlong)*puVar14 + 0x19);
          puVar4 = puVar14;
          puVar14 = (undefined8 *)*puVar14;
          while (cVar6 == '\0') {
            cVar6 = *(char *)((longlong)*puVar14 + 0x19);
            puVar4 = puVar14;
            puVar14 = (undefined8 *)*puVar14;
          }
        }
        else {
          cVar6 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar5 = (undefined8 *)puVar4[1];
          puVar14 = puVar4;
          while ((puVar4 = puVar5, cVar6 == '\0' && (puVar14 == (undefined8 *)puVar4[2]))) {
            cVar6 = *(char *)((longlong)puVar4[1] + 0x19);
            puVar5 = (undefined8 *)puVar4[1];
            puVar14 = puVar4;
          }
        }
      }
    }
  }
  LeaveCriticalSection(param_1 + 4);
  *(undefined1 *)(param_1 + 9) = 0;
  return plVar16;
}

