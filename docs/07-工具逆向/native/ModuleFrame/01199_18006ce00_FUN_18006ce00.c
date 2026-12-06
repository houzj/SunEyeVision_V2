
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18006ce00(undefined8 param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  int iVar2;
  char cVar3;
  longlong *plVar4;
  undefined1 auVar5 [16];
  longlong lVar6;
  longlong *plVar7;
  u_long hostlong;
  u_long uVar8;
  u_long uVar9;
  undefined8 uVar10;
  longlong lVar11;
  longlong *plVar12;
  longlong *plVar13;
  int iVar14;
  longlong lVar15;
  
  hostlong = FUN_180061600();
  uVar8 = htonl(hostlong);
  *(u_long *)(param_3 + 4) = uVar8;
  uVar8 = *(u_long *)(param_2 + 0x10);
  uVar9 = htonl(uVar8);
  lVar15 = 8;
  *(u_long *)(param_3 + 8) = uVar9;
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
  plVar4 = DAT_1802b2240;
  lVar11 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar11 == 0) {
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar13 = plVar4 + 1;
      *(int *)plVar13 = (int)*plVar13 + -1;
      UNLOCK();
      if ((int)*plVar13 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
  }
  else {
    iVar14 = *(int *)(lVar11 + 0x40);
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar13 = plVar4 + 1;
      *(int *)plVar13 = (int)*plVar13 + -1;
      UNLOCK();
      if ((int)*plVar13 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    if (iVar14 < 2) {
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
      FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Solution file version=%d, module number=%d",
                    "CControlDelegate::ExportCacheToStruct",0x1f74,hostlong,uVar8);
    }
  }
  iVar14 = 0;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = (longlong)(int)uVar8;
  uVar10 = SUB168(ZEXT816(0x210) * auVar5,0);
  if (SUB168(ZEXT816(0x210) * auVar5,8) != 0) {
    uVar10 = 0xffffffffffffffff;
  }
  lVar11 = thunk_FUN_1801e90b0(uVar10);
  *(longlong *)(param_3 + 0x10) = lVar11;
  if (lVar11 == 0) {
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
    plVar4 = DAT_1802b2240;
    lVar15 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar15 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar13 = plVar4 + 1;
        *(int *)plVar13 = (int)*plVar13 + -1;
        UNLOCK();
        if ((int)*plVar13 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            return 0xe0000003;
          }
        }
      }
    }
    else {
      iVar14 = *(int *)(lVar15 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar13 = plVar4 + 1;
        *(int *)plVar13 = (int)*plVar13 + -1;
        UNLOCK();
        if ((int)*plVar13 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      if (iVar14 < 5) {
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
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] NULL == stFinishParam.pstData",
                      "CControlDelegate::ExportCacheToStruct",0x1f78);
      }
    }
    uVar10 = 0xe0000003;
  }
  else {
    *(u_long *)(param_3 + 0xc) = uVar8;
    plVar4 = *(longlong **)(param_2 + 8);
    plVar13 = (longlong *)*plVar4;
    if (plVar13 != plVar4) {
      lVar15 = 8;
      lVar11 = 0;
      do {
        memset((void *)(*(longlong *)(param_3 + 0x10) + (longlong)iVar14 * 0x210),0,0x200);
        if ((ulonglong)plVar13[7] < 0x10) {
          plVar12 = plVar13 + 4;
        }
        else {
          plVar12 = (longlong *)plVar13[4];
        }
        memcpy((void *)(*(longlong *)(param_3 + 0x10) + (longlong)iVar14 * 0x210),plVar12,plVar13[6]
              );
        lVar6 = plVar13[10];
        *(longlong *)(lVar11 + 0x200 + *(longlong *)(param_3 + 0x10)) = plVar13[8];
        iVar14 = iVar14 + 1;
        *(int *)(lVar11 + 0x208 + *(longlong *)(param_3 + 0x10)) = (int)lVar6;
        lVar15 = lVar15 + 0x200 + (longlong)(int)lVar6;
        if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
          plVar12 = (longlong *)plVar13[2];
          if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
            cVar3 = *(char *)(*plVar12 + 0x19);
            plVar13 = plVar12;
            plVar12 = (longlong *)*plVar12;
            while (cVar3 == '\0') {
              cVar3 = *(char *)(*plVar12 + 0x19);
              plVar13 = plVar12;
              plVar12 = (longlong *)*plVar12;
            }
          }
          else {
            cVar3 = *(char *)(plVar13[1] + 0x19);
            plVar7 = (longlong *)plVar13[1];
            plVar12 = plVar13;
            while ((plVar13 = plVar7, cVar3 == '\0' && (plVar12 == (longlong *)plVar13[2]))) {
              cVar3 = *(char *)(plVar13[1] + 0x19);
              plVar7 = (longlong *)plVar13[1];
              plVar12 = plVar13;
            }
          }
        }
        lVar11 = lVar11 + 0x210;
      } while (plVar13 != plVar4);
    }
    uVar10 = 0;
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
    plVar4 = DAT_1802b2240;
    lVar11 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar11 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar13 = plVar4 + 1;
        lVar15 = *plVar13;
        *(int *)plVar13 = (int)*plVar13 + -1;
        UNLOCK();
        if ((int)lVar15 == 1) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          iVar14 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar14 == 1) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
    }
    else {
      iVar14 = *(int *)(lVar11 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar13 = plVar4 + 1;
        lVar11 = *plVar13;
        *(int *)plVar13 = (int)*plVar13 + -1;
        UNLOCK();
        if ((int)lVar11 == 1) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          iVar2 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar2 == 1) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      if (iVar14 < 3) {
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
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Cache total length [%llu] bytes",
                      "CControlDelegate::ExportCacheToStruct",0x1f93,lVar15);
      }
    }
  }
  return uVar10;
}

