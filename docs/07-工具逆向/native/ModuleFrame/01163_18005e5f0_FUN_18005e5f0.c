
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8
FUN_18005e5f0(undefined8 param_1,u_long *param_2,longlong param_3,undefined8 param_4,
             undefined8 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  u_long *puVar3;
  int iVar4;
  void *_Src;
  u_long uVar5;
  u_long uVar6;
  longlong *plVar7;
  char cVar8;
  u_long uVar9;
  u_long uVar10;
  undefined8 uVar11;
  u_long *puVar12;
  u_long *puVar13;
  longlong lVar14;
  longlong lVar15;
  undefined8 *puVar16;
  u_long *puVar17;
  u_long *puVar18;
  u_long *puVar19;
  int iVar20;
  u_long *in_stack_ffffffffffffffc8;
  undefined4 uVar21;
  
  iVar20 = 0;
  uVar9 = htonl(*param_2);
  *(u_long *)(param_3 + 0x10) = uVar9;
  puVar18 = (u_long *)(param_3 + 0x14);
  cVar8 = FUN_18001dbc0(2);
  if (cVar8 != '\0') {
    puVar16 = param_5;
    if (0xf < (ulonglong)param_5[3]) {
      puVar16 = (undefined8 *)*param_5;
    }
    uVar11 = FUN_18001db50();
    FUN_180015b40(uVar11,2,"[%s@%d] %s Totally parameter count: %d",
                  "CControlDelegate::ExportModuleDataToMem",0x165f,puVar16,*param_2);
  }
  if (0 < (int)*param_2) {
    puVar17 = param_2 + 1;
    do {
      lVar14 = 2;
      puVar19 = puVar17;
      puVar12 = puVar18;
      do {
        uVar11 = *(undefined8 *)(puVar19 + 2);
        puVar13 = puVar12 + 0x20;
        puVar3 = puVar19 + 0x20;
        *(undefined8 *)puVar12 = *(undefined8 *)puVar19;
        *(undefined8 *)(puVar12 + 2) = uVar11;
        uVar11 = *(undefined8 *)(puVar19 + 6);
        *(undefined8 *)(puVar12 + 4) = *(undefined8 *)(puVar19 + 4);
        *(undefined8 *)(puVar12 + 6) = uVar11;
        uVar11 = *(undefined8 *)(puVar19 + 10);
        *(undefined8 *)(puVar12 + 8) = *(undefined8 *)(puVar19 + 8);
        *(undefined8 *)(puVar12 + 10) = uVar11;
        uVar11 = *(undefined8 *)(puVar19 + 0xe);
        *(undefined8 *)(puVar12 + 0xc) = *(undefined8 *)(puVar19 + 0xc);
        *(undefined8 *)(puVar12 + 0xe) = uVar11;
        uVar11 = *(undefined8 *)(puVar19 + 0x12);
        *(undefined8 *)(puVar12 + 0x10) = *(undefined8 *)(puVar19 + 0x10);
        *(undefined8 *)(puVar12 + 0x12) = uVar11;
        uVar11 = *(undefined8 *)(puVar19 + 0x16);
        *(undefined8 *)(puVar12 + 0x14) = *(undefined8 *)(puVar19 + 0x14);
        *(undefined8 *)(puVar12 + 0x16) = uVar11;
        uVar11 = *(undefined8 *)(puVar19 + 0x1a);
        *(undefined8 *)(puVar12 + 0x18) = *(undefined8 *)(puVar19 + 0x18);
        *(undefined8 *)(puVar12 + 0x1a) = uVar11;
        uVar11 = *(undefined8 *)(puVar19 + 0x1e);
        *(undefined8 *)(puVar12 + 0x1c) = *(undefined8 *)(puVar19 + 0x1c);
        *(undefined8 *)(puVar12 + 0x1e) = uVar11;
        lVar14 = lVar14 + -1;
        puVar19 = puVar3;
        puVar12 = puVar13;
      } while (lVar14 != 0);
      puVar19 = puVar17 + 0x41;
      lVar14 = 8;
      *puVar13 = *puVar3;
      puVar12 = puVar18 + 0x41;
      puVar13 = puVar19;
      do {
        uVar11 = *(undefined8 *)(puVar13 + 2);
        *(undefined8 *)puVar12 = *(undefined8 *)puVar13;
        *(undefined8 *)(puVar12 + 2) = uVar11;
        uVar11 = *(undefined8 *)(puVar13 + 6);
        *(undefined8 *)(puVar12 + 4) = *(undefined8 *)(puVar13 + 4);
        *(undefined8 *)(puVar12 + 6) = uVar11;
        uVar11 = *(undefined8 *)(puVar13 + 10);
        *(undefined8 *)(puVar12 + 8) = *(undefined8 *)(puVar13 + 8);
        *(undefined8 *)(puVar12 + 10) = uVar11;
        uVar11 = *(undefined8 *)(puVar13 + 0xe);
        *(undefined8 *)(puVar12 + 0xc) = *(undefined8 *)(puVar13 + 0xc);
        *(undefined8 *)(puVar12 + 0xe) = uVar11;
        uVar11 = *(undefined8 *)(puVar13 + 0x12);
        *(undefined8 *)(puVar12 + 0x10) = *(undefined8 *)(puVar13 + 0x10);
        *(undefined8 *)(puVar12 + 0x12) = uVar11;
        uVar11 = *(undefined8 *)(puVar13 + 0x16);
        *(undefined8 *)(puVar12 + 0x14) = *(undefined8 *)(puVar13 + 0x14);
        *(undefined8 *)(puVar12 + 0x16) = uVar11;
        uVar9 = puVar13[0x19];
        uVar10 = puVar13[0x1a];
        uVar5 = puVar13[0x1b];
        puVar12[0x18] = puVar13[0x18];
        puVar12[0x19] = uVar9;
        puVar12[0x1a] = uVar10;
        puVar12[0x1b] = uVar5;
        uVar11 = *(undefined8 *)(puVar13 + 0x1e);
        *(undefined8 *)(puVar12 + 0x1c) = *(undefined8 *)(puVar13 + 0x1c);
        *(undefined8 *)(puVar12 + 0x1e) = uVar11;
        lVar14 = lVar14 + -1;
        puVar12 = puVar12 + 0x20;
        puVar13 = puVar13 + 0x20;
      } while (lVar14 != 0);
      puVar18 = puVar18 + 0x141;
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      plVar7 = DAT_1802b2240;
      lVar14 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar14 == 0) {
        if (plVar7 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar7 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar7)(plVar7);
            LOCK();
            piVar2 = (int *)((longlong)plVar7 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
      }
      else {
        iVar4 = *(int *)(lVar14 + 0x40);
        if (plVar7 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar7 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar7)(plVar7);
            LOCK();
            piVar2 = (int *)((longlong)plVar7 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
        if (iVar4 < 3) {
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = (longlong *)0x0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          uVar11 = FUN_180006450(param_5);
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Write key->value[%d]: %s --> %s",
                        "CControlDelegate::ExportModuleDataToMem",0x166c,uVar11,iVar20,puVar17,
                        puVar19);
          in_stack_ffffffffffffffc8 = puVar19;
        }
      }
      iVar20 = iVar20 + 1;
      puVar17 = puVar17 + 0x161;
    } while (iVar20 < (int)*param_2);
  }
  uVar9 = htonl(param_2[0x16122]);
  *puVar18 = uVar9;
  if (param_2[0x16122] == 1) {
    uVar9 = param_2[0x16124];
    uVar10 = htonl(uVar9);
    cVar8 = FUN_18001dbc0(2);
    if (cVar8 != '\0') {
      puVar16 = param_5;
      if (0xf < (ulonglong)param_5[3]) {
        puVar16 = (undefined8 *)*param_5;
      }
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        DAT_1802b2238 = 0;
        _DAT_1802b2270 = 0;
        _DAT_1802b2230 = 1;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        atexit(thunk_FUN_18001da80);
      }
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s User custom data, block number=%d",
                    "CControlDelegate::ExportModuleDataToMem",0x167a,puVar16,uVar9);
    }
    puVar18[1] = uVar10;
    iVar20 = 0;
    lVar14 = 0;
    if (0 < (int)uVar9) {
      param_2 = param_2 + 0x1616a;
      puVar18 = puVar18 + 2;
      do {
        puVar17 = param_2 + -0x44;
        lVar15 = 2;
        puVar19 = puVar17;
        puVar12 = puVar18;
        do {
          uVar11 = *(undefined8 *)(puVar19 + 2);
          puVar13 = puVar12 + 0x20;
          puVar3 = puVar19 + 0x20;
          *(undefined8 *)puVar12 = *(undefined8 *)puVar19;
          *(undefined8 *)(puVar12 + 2) = uVar11;
          uVar11 = *(undefined8 *)(puVar19 + 6);
          *(undefined8 *)(puVar12 + 4) = *(undefined8 *)(puVar19 + 4);
          *(undefined8 *)(puVar12 + 6) = uVar11;
          uVar11 = *(undefined8 *)(puVar19 + 10);
          *(undefined8 *)(puVar12 + 8) = *(undefined8 *)(puVar19 + 8);
          *(undefined8 *)(puVar12 + 10) = uVar11;
          uVar11 = *(undefined8 *)(puVar19 + 0xe);
          *(undefined8 *)(puVar12 + 0xc) = *(undefined8 *)(puVar19 + 0xc);
          *(undefined8 *)(puVar12 + 0xe) = uVar11;
          uVar11 = *(undefined8 *)(puVar19 + 0x12);
          *(undefined8 *)(puVar12 + 0x10) = *(undefined8 *)(puVar19 + 0x10);
          *(undefined8 *)(puVar12 + 0x12) = uVar11;
          uVar11 = *(undefined8 *)(puVar19 + 0x16);
          *(undefined8 *)(puVar12 + 0x14) = *(undefined8 *)(puVar19 + 0x14);
          *(undefined8 *)(puVar12 + 0x16) = uVar11;
          uVar10 = puVar19[0x19];
          uVar5 = puVar19[0x1a];
          uVar6 = puVar19[0x1b];
          puVar12[0x18] = puVar19[0x18];
          puVar12[0x19] = uVar10;
          puVar12[0x1a] = uVar5;
          puVar12[0x1b] = uVar6;
          uVar10 = puVar19[0x1d];
          uVar5 = puVar19[0x1e];
          uVar6 = puVar19[0x1f];
          puVar12[0x1c] = puVar19[0x1c];
          puVar12[0x1d] = uVar10;
          puVar12[0x1e] = uVar5;
          puVar12[0x1f] = uVar6;
          lVar15 = lVar15 + -1;
          puVar19 = puVar3;
          puVar12 = puVar13;
        } while (lVar15 != 0);
        *puVar13 = *puVar3;
        uVar10 = htonl(*param_2);
        uVar21 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
        puVar19 = puVar18 + 0x42;
        puVar18[0x41] = uVar10;
        _Src = *(void **)(param_2 + -2);
        if (_Src == (void *)0x0) {
LAB_18005eaa5:
          if (*param_2 != 0) {
            cVar8 = FUN_18001dbc0(4);
            if (cVar8 != '\0') {
              if (0xf < (ulonglong)param_5[3]) {
                param_5 = (undefined8 *)*param_5;
              }
              uVar11 = FUN_18001db50();
              FUN_180015b40(uVar11,4,
                            "[%s@%d] %s User custom data error, length != 0 but data is null, index=%d, name=%s, length=%d"
                            ,"CControlDelegate::ExportModuleDataToMem",0x1698,param_5,iVar20,puVar17
                            ,CONCAT44(uVar21,*param_2));
            }
            return 0xe0000018;
          }
        }
        else if ((int)*param_2 < 1) {
          if (_Src == (void *)0x0) goto LAB_18005eaa5;
        }
        else {
          memcpy(puVar19,_Src,(longlong)(int)*param_2);
          puVar19 = (u_long *)((longlong)puVar19 + (longlong)(int)*param_2);
        }
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        plVar7 = DAT_1802b2240;
        lVar15 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar15 == 0) {
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
        }
        else {
          iVar4 = *(int *)(lVar15 + 0x40);
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar7 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
          uVar21 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
          if (iVar4 < 3) {
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = (longlong *)0x0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            uVar11 = FUN_180006450(param_5);
            in_stack_ffffffffffffffc8 = (u_long *)CONCAT44(uVar21,*param_2);
            FUN_180015b40(&DAT_1802b2230,2,
                          "[%s@%d] %s User custom data, index=%d, name=%s, length=%d",
                          "CControlDelegate::ExportModuleDataToMem",0x169f,uVar11,iVar20,puVar17,
                          in_stack_ffffffffffffffc8);
          }
        }
        lVar14 = lVar14 + 1;
        iVar20 = iVar20 + 1;
        param_2 = param_2 + 0x46;
        puVar18 = puVar19;
      } while (lVar14 < (int)uVar9);
    }
  }
  else {
    cVar8 = FUN_18001dbc0(2);
    if (cVar8 != '\0') {
      if (0xf < (ulonglong)param_5[3]) {
        param_5 = (undefined8 *)*param_5;
      }
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s No user custom data",
                    "CControlDelegate::ExportModuleDataToMem",0x16a4,param_5);
    }
  }
  return 0;
}

